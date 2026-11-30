using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;

// M4 test harness, not game code: frame-time measurement and boot check for a built player.
// Does nothing unless the player is started with -recoveryPerf:
//   100000Tickets.app/Contents/MacOS/ExportedProject -recoveryPerf [-recoveryPerfOut file.json] [-recoveryPerfLevelSeconds 60]
// Waits for the main menu, measures it, clicks Continue (New Game when there is no save), waits for the level loop,
// measures the level from the spawn view, writes a JSON report and quits.
public sealed class RecoveryPerfProbe : MonoBehaviour
{
    const float Settle = 5f, MenuSeconds = 15f, LevelSettle = 10f, Timeout = 300f;
    float levelSeconds = 60f;
    string outFile;
    readonly List<float> frames = new List<float>();
    readonly StringBuilder report = new StringBuilder();
    string phase = "boot";
    float phaseSince, menuAt = -1, clickAt = -1, levelAt = -1;
    long gcBefore;
    string lastState;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        var args = Environment.GetCommandLineArgs();
        if (!args.Contains("-recoveryPerf")) return;
        // a player behind other windows stops updating (runInBackground is off) and the game pauses itself
        // on focus loss (PauseOnFocusLoss): neither is under test here
        Application.runInBackground = true;
        var go = new GameObject("[RecoveryPerfProbe]");
        DontDestroyOnLoad(go);
        var p = go.AddComponent<RecoveryPerfProbe>();
        p.outFile = Arg(args, "-recoveryPerfOut") ?? Path.Combine(Application.persistentDataPath, "recovery-perf.json");
        if (float.TryParse(Arg(args, "-recoveryPerfLevelSeconds"), out var s)) p.levelSeconds = s;
        // -recoveryNoGRD: turn the GPU Resident Drawer off on every quality level's URP asset (diagnostic A/B)
        if (args.Contains("-recoveryNoGRD"))
        {
            for (int i = 0; i < QualitySettings.count; i++)
                if (QualitySettings.GetRenderPipelineAssetAt(i) is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset urp)
                    urp.gpuResidentDrawerMode = UnityEngine.Rendering.GPUResidentDrawerMode.Disabled;
            Debug.Log("[perf] GPU Resident Drawer disabled on all quality levels");
        }
        // -recoveryNoGPUOcclusion: keep the GPU Resident Drawer, turn its GPU occlusion culling off (diagnostic A/B)
        if (args.Contains("-recoveryNoGPUOcclusion"))
        {
            for (int i = 0; i < QualitySettings.count; i++)
                if (QualitySettings.GetRenderPipelineAssetAt(i) is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset urp)
                    urp.gpuResidentDrawerEnableOcclusionCullingInCameras = false;
            Debug.Log("[perf] GPU occlusion culling disabled on all quality levels");
        }
    }

    static string Arg(string[] args, string name)
    {
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    void Start()
    {
        report.Append("{\n");
        Field("unity", Application.unityVersion);
        Field("platform", Application.platform.ToString());
        Field("device", $"{SystemInfo.deviceModel}, {SystemInfo.processorType} x{SystemInfo.processorCount}, {SystemInfo.systemMemorySize} MB");
        Field("gpu", $"{SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}, {SystemInfo.graphicsMemorySize} MB)");
        Field("screen", $"{Screen.width}x{Screen.height} {Screen.fullScreenMode} @{Screen.currentResolution.refreshRateRatio.value:0.#}Hz");
        Field("vSyncCount", QualitySettings.vSyncCount.ToString());
        Field("targetFrameRate", Application.targetFrameRate.ToString());
        Field("quality", QualitySettings.names[QualitySettings.GetQualityLevel()]);
        Debug.Log($"[perf] probe installed, report -> {outFile}");
    }

    void Update()
    {
        float t = Time.realtimeSinceStartup;
        DisableFocusPause();
        string state = GameState();
        if (state != lastState) { Debug.Log($"[perf] {t:0.0}s state {lastState} -> {state} (phase {phase})"); Field($"state@{t:0.0}s", state); lastState = state; }
        switch (phase)
        {
            case "boot":
                if (state == "MainMenuState") { menuAt = t; Field("bootToMenuSeconds", t.ToString("0.0")); Next("menuSettle"); }
                break;
            case "menuSettle":
                if (t - phaseSince >= Settle) StartMeasure("menu");
                break;
            case "menu":
                frames.Add(Time.unscaledDeltaTime);
                if (t - phaseSince >= MenuSeconds)
                {
                    EndMeasure("menu");
                    bool clicked = Click("ContinueButton") || Click("NewGameButton");
                    Field("menuClick", clicked ? "ok" : "no button found");
                    clickAt = t;
                    Next("loading");
                }
                break;
            case "loading":
                if (state == "LevelLoopState") { levelAt = t; Field("menuToLevelSeconds", (t - clickAt).ToString("0.0")); Next("levelSettle"); }
                break;
            case "levelSettle":
                if (t - phaseSince >= LevelSettle)
                {
                    // spawn view, to see the player renders the level geometry (GPU Resident Drawer / BRG variants)
                    string shot = Path.ChangeExtension(outFile, null) + "-level.png";
                    ScreenCapture.CaptureScreenshot(shot);
                    Field("levelScreenshot", shot);
                    DumpView();
                    StartMeasure("level");
                }
                break;
            case "level":
                frames.Add(Time.unscaledDeltaTime);
                if (t - phaseSince >= levelSeconds) { EndMeasure("level"); Finish("done"); }
                break;
        }
        if (phase != "finished" && t >= Timeout) Finish($"timeout in {phase} (state {state})");
    }

    void DumpView()
    {
        var cam = Camera.main;
        Field("camera", cam ? $"{cam.name} pos={cam.transform.position} rot={cam.transform.eulerAngles} near={cam.nearClipPlane} far={cam.farClipPlane} mask={cam.cullingMask}" : "none");
        var rs = FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
        Field("meshRenderers", rs.Length.ToString());
        if (cam)
        {
            var planes = GeometryUtility.CalculateFrustumPlanes(cam);
            Field("meshRenderersInFrustum", rs.Count(r => GeometryUtility.TestPlanesAABB(planes, r.bounds)).ToString());
            var near = rs.OrderBy(r => (r.bounds.ClosestPoint(cam.transform.position) - cam.transform.position).sqrMagnitude).Take(5)
                .Select(r => $"{r.name}@{r.bounds.center} [{(r.sharedMaterial && r.sharedMaterial.shader ? r.sharedMaterial.shader.name + (r.sharedMaterial.shader.isSupported ? "" : " UNSUPPORTED") : "no material")}]");
            Field("nearestRenderers", string.Join(" | ", near));
        }
        var shaders = rs.Where(r => r.sharedMaterial && r.sharedMaterial.shader).GroupBy(r => r.sharedMaterial.shader)
            .OrderByDescending(g => g.Count()).Take(12).Select(g => $"{g.Key.name}{(g.Key.isSupported ? "" : " UNSUPPORTED")} x{g.Count()}");
        Field("shaders", string.Join(" | ", shaders));
        var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        Field("gpuResidentDrawer", urp ? $"{urp.gpuResidentDrawerMode}, occlusion {urp.gpuResidentDrawerEnableOcclusionCullingInCameras}, asset {urp.name}" : "n/a");
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit) Field("litDotsKeyword", lit.keywordSpace.FindKeyword("DOTS_INSTANCING_ON").isValid.ToString());
    }

    void Next(string p) { phase = p; phaseSince = Time.realtimeSinceStartup; Debug.Log($"[perf] {p} (state {GameState()})"); }

    void StartMeasure(string p) { frames.Clear(); gcBefore = GC.CollectionCount(0); Next(p); }

    void EndMeasure(string name)
    {
        if (frames.Count == 0) { Field(name, "no frames"); return; }
        var ms = frames.Select(f => f * 1000f).OrderBy(x => x).ToArray();
        float P(float q) => ms[Mathf.Clamp(Mathf.CeilToInt(q * ms.Length) - 1, 0, ms.Length - 1)];
        float total = frames.Sum();
        int hitches = ms.Count(x => x > 50f);
        string s = $"{{\"frames\": {ms.Length}, \"avgFps\": {ms.Length / total:0.0}, \"avgMs\": {ms.Average():0.00}, \"p50Ms\": {P(.5f):0.00}, \"p95Ms\": {P(.95f):0.00}, \"p99Ms\": {P(.99f):0.00}, \"maxMs\": {ms[ms.Length - 1]:0.0}, \"over50Ms\": {hitches}, " +
                   $"\"gen0Gcs\": {GC.CollectionCount(0) - gcBefore}, \"monoUsedMB\": {UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() / 1048576.0:0.0}, \"allocatedMB\": {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576.0:0.0}, \"reservedMB\": {UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / 1048576.0:0.0}}}";
        report.Append($"  \"{name}\": {s},\n");
        Debug.Log($"[perf] {name}: {s}");
    }

    void Finish(string result)
    {
        if (phase == "finished") return;
        phase = "finished";
        Field("screenAtEnd", $"{Screen.width}x{Screen.height}");
        report.Append($"  \"result\": \"{result}\"\n}}\n");
        try { File.WriteAllText(outFile, report.ToString()); } catch (Exception e) { Debug.LogException(e); }
        Debug.Log($"[perf] finished: {result}\n{report}");
        Application.Quit();
    }

    void Field(string k, string v) => report.Append($"  \"{k}\": \"{v.Replace("\\", "\\\\").Replace("\"", "\\\"")}\",\n");

    static Type focusPauseType;
    static bool focusPauseLogged;
    static void DisableFocusPause()
    {
        focusPauseType ??= AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("GameScripts.UI.Windows.Pause.PauseOnFocusLoss")).FirstOrDefault(x => x != null);
        if (focusPauseType == null) return;
        foreach (var o in FindObjectsByType(focusPauseType, FindObjectsSortMode.None))
        {
            if (o is Behaviour b && b.enabled)
            {
                b.enabled = false;
                if (!focusPauseLogged) Debug.Log($"[perf] PauseOnFocusLoss disabled (focused={Application.isFocused})");
                focusPauseLogged = true;
            }
        }
    }

    static Type gsmType;
    static string GameState()
    {
        try
        {
            gsmType ??= AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("GameScripts.Core.States.GameStateMachine")).FirstOrDefault(x => x != null);
            if (gsmType == null) return "no type";
            var gsm = FindFirstObjectByType(gsmType);
            var v = gsm ? gsmType.GetProperty("CurrentState")?.GetValue(gsm) : null;
            return v == null ? "none" : v.GetType().Name;
        }
        catch (Exception e) { return "error " + e.GetType().Name; }
    }

    // Same simulated click as the editor smoke run (enter, down, up, click) on an active UI object by name.
    static bool Click(string name)
    {
        var go = FindObjectsByType<RectTransform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Select(r => r.gameObject).FirstOrDefault(g => g.name == name);
        if (go == null) return false;
        var e = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, clickCount = 1 };
        ExecuteEvents.Execute(go, e, ExecuteEvents.pointerEnterHandler);
        ExecuteEvents.Execute(go, e, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute(go, e, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(go, e, ExecuteEvents.pointerClickHandler);
        Debug.Log($"[perf] clicked {name}");
        return true;
    }
}
