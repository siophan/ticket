using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Play-mode smoke test of the boot flow (needs the GUI editor, not -batchmode):
//
//   Unity -projectPath ExportedProject -executeMethod RecoveryPlaySmoke.Run -logFile ...
//
// Opens Initial.unity, enters play mode, records every warning/error/exception, the loaded scenes and
// the game state machine's current state, captures Camera.main at a few moments, then exits.
// Output: ../Recovery/probe/play.json, play-log.txt, play-<t>s.png
[InitializeOnLoad]
public static class RecoveryPlaySmoke
{
    const string StateKey = "RecoveryPlaySmoke.active";
    const string StartKey = "RecoveryPlaySmoke.start";
    const string FinishingKey = "RecoveryPlaySmoke.finishing";
    // RECOVERY_SMOKE_CONTINUE=1: keep the saves and click Continue instead of New Game
    static bool ContinueMode => Environment.GetEnvironmentVariable("RECOVERY_SMOKE_CONTINUE") == "1";
    static readonly float[] Shots = { 8f, 20f, 40f, 70f };
    static readonly float Duration = float.TryParse(Environment.GetEnvironmentVariable("RECOVERY_SMOKE_DURATION"), out var d) ? d : 300f;
    const float BotDelayInLoop = 4f;
    static double loopSince = -1;
    // LevelCompletedState pauses game time (demo end popup): shoot it on the editor clock a few seconds in
    static double completedSince = -1;
    static bool focusPauseOff;
    // RECOVERY_SMOKE_SETTINGS=1: run RecoverySettingsProbe in the main menu before New Game / Continue (M4)
    static bool SettingsMode => Environment.GetEnvironmentVariable("RECOVERY_SMOKE_SETTINGS") == "1";
    // RECOVERY_SMOKE_SHINY=1: RecoveryShinyProbe on the main menu (M5, hand-written UIShiny)
    static bool ShinyMode => Environment.GetEnvironmentVariable("RECOVERY_SMOKE_SHINY") == "1";
    static bool levelAudioReported;
    static bool completedShot;
    const float ClickNewGameAt = 10f;
    static bool clicked, botStarted;

    static string OutDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Recovery/probe"));
    static string LogFile => Path.Combine(OutDir, "play-log.txt");
    static readonly List<string> States = new();
    static int nextShot, errors, exceptions, warnings;
    static double playStart = -1;
    static string lastState = "";

    static RecoveryPlaySmoke()
    {
        if (SessionState.GetInt(FinishingKey, 0) == 1) { EditorApplication.delayCall += AfterPlayMode; return; }
        if (SessionState.GetInt(StateKey, 0) != 1) return;
        Application.logMessageReceived += OnLog;
        EditorApplication.update += Watch;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static double nextPace;

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var t = playStart < 0 ? 0 : EditorApplication.timeSinceStartup - playStart;
        int roots = scene.GetRootGameObjects().Length;
        File.AppendAllText(LogFile, $"[scene] {t:0.0}s loaded {scene.name} mode={mode} roots={roots}\n");
    }

    public static void Run()
    {
        Directory.CreateDirectory(OutDir);
        File.WriteAllText(LogFile, "");
        foreach (var f in Directory.GetFiles(OutDir, "play-*.png")) File.Delete(f);
        // Fresh run: no leftover "Session.running" marker from killed runs (the game would offer a crash
        // report), no save (New Game would ask to overwrite it). Kept unless RECOVERY_SMOKE_KEEP_SAVE=1.
        var data = Application.persistentDataPath;
        File.Delete(Path.Combine(data, "Session.running"));
        if (Environment.GetEnvironmentVariable("RECOVERY_SMOKE_KEEP_SAVE") != "1" && !ContinueMode)
            foreach (var f in Directory.GetFiles(data, "*.es3")) File.Delete(f);
        EditorSceneManager.OpenScene("Assets/GameAssets/Scenes/Initial.unity", OpenSceneMode.Single);
        SessionState.SetInt(StateKey, 1);
        SessionState.SetString(StartKey, DateTime.UtcNow.ToString("o"));
        // With domain reload the static ctor re-subscribes in play mode; without it these stay.
        Application.logMessageReceived += OnLog;
        EditorApplication.update += Watch;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        EditorApplication.EnterPlaymode();
    }

    static void OnLog(string msg, string stack, LogType type)
    {
        if (type == LogType.Log) return;
        // Unity QuickSearch bug: with no .index assets, SearchDatabase.GetDefaultSearchDatabase() throws at
        // editor startup (SearchInit.IndexationOnStartup). Editor-only, unrelated to the game.
        if (stack != null && stack.Contains("UnityEditor.Search.SearchInit.IndexationOnStartup")) return;
        if (type == LogType.Exception) exceptions++; else if (type == LogType.Warning) warnings++; else errors++;
        var t = playStart < 0 ? 0 : EditorApplication.timeSinceStartup - playStart;
        var s = type == LogType.Warning ? "" : "\n" + string.Join("\n", (stack ?? "").Split('\n').Take(8).Select(l => "    " + l));
        File.AppendAllText(LogFile, $"[{t,6:0.0}s {type}] {msg}{s}\n");
    }

    static void Watch()
    {
        if (!EditorApplication.isPlaying) return;
        if (playStart < 0) playStart = EditorApplication.timeSinceStartup;
        // keep the player loop going when another app takes focus (runtime only, PlayerSettings untouched)
        if (!Application.runInBackground) Application.runInBackground = true;
        double t = EditorApplication.timeSinceStartup - playStart;

        var state = CurrentGameState();
        if (state != lastState) { States.Add($"{t:0.0}s {state}"); lastState = state; }

        if (SettingsMode && state == "MainMenuState" && t >= ClickNewGameAt - 4)
            RecoverySettingsProbe.Tick(t, m => File.AppendAllText(LogFile, m + "\n"),
                f => { Capture(f); ScreenCapture.CaptureScreenshot(Path.Combine(OutDir, f.Replace("play-", "play-ui-"))); }, DumpTexts);
        if (ShinyMode && state == "MainMenuState")
            RecoveryShinyProbe.Tick(t, m => File.AppendAllText(LogFile, m + "\n"),
                f => ScreenCapture.CaptureScreenshot(Path.Combine(OutDir, f)));
        if (!clicked && t >= ClickNewGameAt && (!SettingsMode || RecoverySettingsProbe.Done))
        {
            clicked = true;
            Click(ContinueMode ? "ContinueButton" : "NewGameButton");
        }

        // frame pacing: a stalled player loop (GPU/CPU contention, hidden window) shows up as frames not moving
        if (t >= nextPace)
        {
            nextPace = t + 10;
            File.AppendAllText(LogFile, $"[pace] {t:0}s frame={Time.frameCount} time={Time.time:0.0} state={state}\n");
        }

        // Core-loop bot: starts a few seconds into LevelLoopState, its shots are taken here (outside input updates)
        if (state == "LevelLoopState" && loopSince < 0) loopSince = t;
        if (SettingsMode && loopSince >= 0 && !levelAudioReported && t - loopSince >= 20)
        {
            levelAudioReported = true;
            RecoverySettingsProbe.AudioReport("level");
        }
        if (loopSince >= 0 && !botStarted && t - loopSince >= BotDelayInLoop)
        {
            botStarted = true;
            RecoveryPlayBot.Start(m => File.AppendAllText(LogFile, m + "\n"));
        }
        while (RecoveryPlayBot.ShotRequests.Count > 0)
        {
            var shot = RecoveryPlayBot.ShotRequests.Dequeue();
            Capture(shot);
            ScreenCapture.CaptureScreenshot(Path.Combine(OutDir, shot.Replace("play-", "play-ui-")));
        }

        if (nextShot < Shots.Length && t >= Shots[nextShot])
        {
            Capture($"play-{Shots[nextShot]:0}s.png");
            if (nextShot == 1) DumpTexts("play-texts-20s.txt");
            // Game view incl. Screen Space Overlay UI (written by Unity a frame later)
            ScreenCapture.CaptureScreenshot(Path.Combine(OutDir, $"play-ui-{Shots[nextShot]:0}s.png"));
            nextShot++;
        }
        // The game pauses itself whenever its window lacks focus (PauseOnFocusLoss, Application.isFocused). A batch
        // editor behind other windows is not under test there (run 36 sat in the pause menu for 900 s), so switch it off.
        foreach (var p in UnityEngine.Object.FindObjectsByType<GameScripts.UI.Windows.Pause.PauseOnFocusLoss>(FindObjectsSortMode.None))
        {
            p.enabled = false;
            if (!focusPauseOff) File.AppendAllText(LogFile, $"[smoke] {t:0.0}s PauseOnFocusLoss disabled (window focused={Application.isFocused})\n");
            focusPauseOff = true;
        }
        if (state == "LevelCompletedState" && completedSince < 0) completedSince = t;
        if (completedSince >= 0 && !completedShot && t - completedSince >= 8)
        {
            completedShot = true;
            Capture("play-level-completed.png");
            ScreenCapture.CaptureScreenshot(Path.Combine(OutDir, "play-ui-level-completed.png"));
            DumpTexts("play-texts-completed.txt");
            File.AppendAllText(LogFile, $"[smoke] level completed shot at {t:0.0}s\n");
        }
        if (t >= Duration) Finish(t);
    }

    // GameScripts.Core.States.GameStateMachine is not referenced by this editor assembly: find it by reflection.
    static string CurrentGameState()
    {
        try
        {
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("GameScripts.Core.States.GameStateMachine")).FirstOrDefault(x => x != null);
            if (type == null) return "GameStateMachine type not found";
            var gsm = UnityEngine.Object.FindFirstObjectByType(type);
            if (gsm == null) return "no GameStateMachine";
            var prop = type.GetProperty("CurrentState");
            if (prop == null) return "CurrentState not found";
            var v = prop.GetValue(gsm);
            return v == null ? "none" : v.GetType().Name;
        }
        catch (Exception e) { return "error: " + e.GetType().Name; }
    }

    static void Capture(string fileName)
    {
        var cam = Camera.main;
        if (cam == null) { File.AppendAllText(LogFile, $"[capture] {fileName}: no Camera.main\n"); return; }
        var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32);
        rt.Create();
        var old = RenderTexture.active;
        try
        {
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
            if (RenderPipeline.SupportsRenderRequest(cam, request)) RenderPipeline.SubmitRenderRequest(cam, request);
            else { cam.targetTexture = rt; cam.Render(); cam.targetTexture = null; }
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(OutDir, fileName), tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }
        finally
        {
            RenderTexture.active = old;
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
        }
    }

    // Simulated mouse click (enter, down, up, click) on an active UI object by name.
    static void Click(string name)
    {
        var go = UnityEngine.Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .Select(r => r.gameObject).FirstOrDefault(g => g.name == name);
        if (go == null) { File.AppendAllText(LogFile, $"[click] {name}: not found\n"); return; }
        var es = UnityEngine.EventSystems.EventSystem.current;
        var e = new UnityEngine.EventSystems.PointerEventData(es) { button = UnityEngine.EventSystems.PointerEventData.InputButton.Left, clickCount = 1 };
        var EE = typeof(UnityEngine.EventSystems.ExecuteEvents);
        UnityEngine.EventSystems.ExecuteEvents.Execute(go, e, UnityEngine.EventSystems.ExecuteEvents.pointerEnterHandler);
        UnityEngine.EventSystems.ExecuteEvents.Execute(go, e, UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler);
        UnityEngine.EventSystems.ExecuteEvents.Execute(go, e, UnityEngine.EventSystems.ExecuteEvents.pointerUpHandler);
        UnityEngine.EventSystems.ExecuteEvents.Execute(go, e, UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
        File.AppendAllText(LogFile, $"[click] {name}: sent (EventSystem {(es ? "present" : "missing")})\n");
    }

    // Every active TMP text: hierarchy path, screen rect, font (+ fallback used), sizes, text.
    static void DumpTexts(string fileName)
    {
        var sb = new StringBuilder();
        foreach (var t in UnityEngine.Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            var rt = t.rectTransform;
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            var canvas = t.canvas;
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            Vector2 a = RectTransformUtility.WorldToScreenPoint(cam, corners[0]), b = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);
            var path = t.name;
            for (var p = t.transform.parent; p != null; p = p.parent) path = p.name + "/" + path;
            var text = (t.text ?? "").Replace("\n", "\\n");
            if (text.Length > 40) text = text.Substring(0, 40) + "…";
            var ti = t.textInfo;
            if (ti != null && ti.characterCount > 0)
            {
                var ci = ti.characterInfo[0];
                var fa = ci.fontAsset;
                sb.Append($"    char0='{ci.character}' asset={(fa ? fa.name : "null")} mode={(fa ? fa.atlasPopulationMode.ToString() : "")} facePt={(fa ? fa.faceInfo.pointSize : 0)} faceScale={(fa ? fa.faceInfo.scale : 0)} lineH={(fa ? fa.faceInfo.lineHeight : 0)} ci.pointSize={ci.pointSize} ci.scale={ci.scale:0.####} glyphRect={ci.textElement?.glyph?.glyphRect.width}x{ci.textElement?.glyph?.glyphRect.height} metrics={ci.textElement?.glyph?.metrics.width}x{ci.textElement?.glyph?.metrics.height} glyphScale={ci.textElement?.glyph?.scale} elemScale={ci.textElement?.scale} bl={ci.bottomLeft} tr={ci.topRight} atlas={(fa && fa.atlasTexture ? fa.atlasTexture.width + "x" + fa.atlasTexture.height : "none")}\n");
            }
            sb.Append($"{path}\n    screen=({a.x:0},{a.y:0})-({b.x:0},{b.y:0}) rect={rt.rect.size} lossy={rt.lossyScale.x:0.###} font={(t.font ? t.font.name : "null")} size={t.fontSize:0.#} auto={t.enableAutoSizing} [{t.fontSizeMin:0.#}..{t.fontSizeMax:0.#}] overflow={t.overflowMode} canvasScale={(canvas ? canvas.scaleFactor : 0):0.###} text=\"{text}\"\n");
        }
        File.WriteAllText(Path.Combine(OutDir, fileName), sb.ToString());
    }

    static void Finish(double t)
    {
        EditorApplication.update -= Watch;
        RecoveryPlayBot.Stop();
        SessionState.SetInt(StateKey, 0);
        var scenes = Enumerable.Range(0, SceneManager.sceneCount).Select(i => SceneManager.GetSceneAt(i)).Select(s => $"{s.name} (loaded={s.isLoaded})");
        var sb = new StringBuilder("{\n");
        sb.Append($"  \"started\": \"{SessionState.GetString(StartKey, "")}\",\n");
        sb.Append($"  \"playSeconds\": {t:0.0},\n");
        sb.Append($"  \"exceptions\": {exceptions},\n  \"errors\": {errors},\n  \"warnings\": {warnings},\n");
        sb.Append($"  \"scenes\": [{string.Join(", ", scenes.Select(Q))}],\n");
        sb.Append($"  \"camera\": {Q(Camera.main ? $"{Camera.main.name} pos={Camera.main.transform.position} rot={Camera.main.transform.eulerAngles}" : "none")},\n");
        sb.Append($"  \"states\": [{string.Join(", ", States.Select(Q))}]\n}}\n");
        File.WriteAllText(Path.Combine(OutDir, "play.json"), sb.ToString());
        // Leave play mode first (the game saves in OnApplicationQuit), then report the save file and quit.
        SessionState.SetInt(FinishingKey, 1);
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        EditorApplication.ExitPlaymode();
    }

    static void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.EnteredEditMode) return;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        AfterPlayMode();
    }

    static void AfterPlayMode()
    {
        if (SessionState.GetInt(FinishingKey, 0) != 1) return;
        SessionState.SetInt(FinishingKey, 0);
        try
        {
            foreach (var f in Directory.GetFiles(Application.persistentDataPath, "*.es3"))
            {
                var text = File.ReadAllText(f);
                var pick = new[] { "<Currencies>k__BackingField", "<Upgrades>k__BackingField", "<PaidTicketCount>k__BackingField", "<CompletedTutorials>k__BackingField" }
                    .Select(k => { int i = text.IndexOf(k, StringComparison.Ordinal); return i < 0 ? null : System.Text.RegularExpressions.Regex.Replace(text.Substring(i, Math.Min(260, text.Length - i)), "\\s+", " "); })
                    .Where(x => x != null);
                File.AppendAllText(LogFile, $"[save] {Path.GetFileName(f)} written {File.GetLastWriteTime(f):HH:mm:ss} ({new FileInfo(f).Length} bytes)\n" + string.Join("\n", pick.Select(x => "    " + x)) + "\n");
            }
        }
        catch (Exception e) { File.AppendAllText(LogFile, "[save] " + e + "\n"); }
        EditorApplication.Exit(0);
    }

    static string Q(string s) => "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "") + "\"";
}
