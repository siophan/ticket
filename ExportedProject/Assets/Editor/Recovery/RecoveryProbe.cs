using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Headless checks for the rebuild. Lives in its own editor-only assembly (Recovery.Editor) that does not
// reference GameScripts.Runtime, so it still runs while game code is broken.
//
//   Unity -batchmode -projectPath ExportedProject -executeMethod RecoveryProbe.BatchAudit -logFile ...
//
// Writes ../Recovery/probe/audit.json (+ casino.png when a graphics device is available).
public static class RecoveryProbe
{
    static readonly string[] Scenes =
    {
        "Assets/GameAssets/Levels/Casino/Casino.unity",
        "Assets/GameAssets/Scenes/Main.unity",
        "Assets/GameAssets/Scenes/Initial.unity",
    };

    static string OutDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Recovery/probe"));

    public static void BatchAudit()
    {
        int exitCode = 0;
        var json = new StringBuilder("{\n");
        try
        {
            Directory.CreateDirectory(OutDir);
            Field(json, "timestampUtc", DateTime.UtcNow.ToString("o"));
            Field(json, "unity", Application.unityVersion);
            Field(json, "graphicsDevice", SystemInfo.graphicsDeviceType.ToString());
            Field(json, "scriptCompilationFailed", EditorUtility.scriptCompilationFailed);
            Field(json, "gameScriptsAssemblyCompiled", File.Exists(Path.Combine(Application.dataPath, "../Library/ScriptAssemblies/GameScripts.Runtime.dll")));
            Field(json, "renderPipeline", GraphicsSettings.defaultRenderPipeline ? GraphicsSettings.defaultRenderPipeline.name : "null");

            json.Append("  \"scenes\": [\n");
            for (int i = 0; i < Scenes.Length; i++)
            {
                AuditScene(json, Scenes[i], capture: false);
                json.Append(i < Scenes.Length - 1 ? ",\n" : "\n");
            }
            json.Append("  ],\n");
            json.Append($"  \"shaderErrors\": [{string.Join(", ", ShaderErrors().Select(Q))}],\n");
            Field(json, "screenshots", CaptureCasino(), last: true);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            json.Append($"  \"exception\": {Q(e.ToString())}\n");
            exitCode = 1;
        }
        json.Append("}\n");
        File.WriteAllText(Path.Combine(OutDir, "audit.json"), json.ToString());
        Debug.Log("[RecoveryProbe] wrote " + Path.Combine(OutDir, "audit.json"));
        EditorApplication.Exit(exitCode);
    }

    static void AuditScene(StringBuilder json, string path, bool capture)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToList();
        int components = 0, missing = 0;
        var missingPaths = new List<string>();
        var typeCounts = new Dictionary<string, int>();
        foreach (var go in all)
        {
            foreach (var c in go.GetComponents<Component>())
            {
                components++;
                if (c == null) continue;
                var n = c.GetType().FullName;
                if (n != null && n.StartsWith("GameScripts.")) typeCounts[n] = typeCounts.TryGetValue(n, out var v) ? v + 1 : 1;
            }
            int m = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
            if (m > 0)
            {
                missing += m;
                if (missingPaths.Count < 30) missingPaths.Add(PathOf(go.transform));
            }
        }
        var cameras = all.Select(g => g.GetComponent<Camera>()).Where(c => c != null).ToList();
        string shot = "see top-level screenshots";

        json.Append("    {\n");
        Field(json, "path", path, 6);
        Field(json, "gameObjects", all.Count, 6);
        Field(json, "components", components, 6);
        Field(json, "missingScripts", missing, 6);
        json.Append($"      \"missingScriptObjects\": [{string.Join(", ", missingPaths.Select(Q))}],\n");
        json.Append($"      \"cameras\": [{string.Join(", ", cameras.Select(c => Q($"{PathOf(c.transform)} (enabled={c.enabled && c.gameObject.activeInHierarchy})")))}],\n");
        var top = typeCounts.OrderByDescending(kv => kv.Value).Take(25).Select(kv => $"{Q(kv.Key)}: {kv.Value}");
        json.Append($"      \"topGameScriptsComponents\": {{{string.Join(", ", top)}}},\n");
        Field(json, "screenshot", shot, 6, last: true);
        json.Append("    }");
    }

    // The level scene has no camera: the game keeps its cameras in Main and loads levels additively.
    // Shot 1 uses the game's own main camera as placed in Main; shot 2 an overview camera framed on
    // the level's renderer bounds.
    static string CaptureCasino()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return "no graphics device (-nographics?)";
        EditorSceneManager.OpenScene(Scenes[1], OpenSceneMode.Single);
        var level = EditorSceneManager.OpenScene(Scenes[0], OpenSceneMode.Additive);
        SceneManager.SetActiveScene(level);
        var results = new List<string>();

        var main = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .FirstOrDefault(c => c.name == "MainCamera");
        if (main != null)
        {
            // At edit time no CinemachineBrain runs: put the main camera where the level's virtual camera is.
            var vcam = level.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Component>(true))
                .FirstOrDefault(c => c != null && c.GetType().FullName == "Unity.Cinemachine.CinemachineCamera");
            if (vcam != null)
            {
                main.transform.SetPositionAndRotation(vcam.transform.position, vcam.transform.rotation);
                var lens = vcam.GetType().GetField("Lens")?.GetValue(vcam);
                if (lens?.GetType().GetField("FieldOfView")?.GetValue(lens) is float fov && fov > 1f) main.fieldOfView = fov;
                results.Add($"vcam {PathOf(vcam.transform)} pos={vcam.transform.position} fov={main.fieldOfView}");
            }
            Capture(main, "casino-warmup.png");   // first frame after loading misses some objects (GPU Resident Drawer warm-up)
            results.Add(Capture(main, "casino-maincamera.png"));
            var data = main.GetComponent<UniversalAdditionalCameraData>();
            if (data != null && data.renderPostProcessing)
            {
                data.renderPostProcessing = false;
                results.Add(Capture(main, "casino-maincamera-nopost.png"));
                data.renderPostProcessing = true;
            }
        }
        else results.Add("MainCamera not found");

        var renderers = level.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Renderer>()).ToList();
        if (renderers.Count > 0)
        {
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            var go = new GameObject("RecoveryOverviewCamera");
            SceneManager.MoveGameObjectToScene(go, level);
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.farClipPlane = b.size.magnitude * 4f;
            cam.transform.position = b.center + new Vector3(0.55f, 0.75f, -1f).normalized * b.extents.magnitude * 1.1f;
            cam.transform.LookAt(b.center);
            results.Add(Capture(cam, "casino-overview.png") + $" bounds={b.center}/{b.size}");
            UnityEngine.Object.DestroyImmediate(go);
        }
        return string.Join(" | ", results);
    }

    // Project shaders (Assets/) that fail to compile, with their first messages.
    static IEnumerable<string> ShaderErrors()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Shader", new[] { "Assets" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
            if (shader == null || !ShaderUtil.ShaderHasError(shader)) continue;
            var msgs = ShaderUtil.GetShaderMessages(shader).Where(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error)
                .Take(3).Select(m => $"{m.message} ({Path.GetFileName(m.file)}:{m.line})");
            yield return $"{path}: {string.Join(" / ", msgs)}";
        }
    }

    static string Capture(Camera cam, string fileName)
    {
        // Async compilation draws nothing for shaders that are not compiled yet; a one-off capture
        // needs every variant ready.
        ShaderUtil.allowAsyncCompilation = false;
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
            var file = Path.Combine(OutDir, fileName);
            File.WriteAllBytes(file, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            return $"{file} via {PathOf(cam.transform)}";
        }
        finally
        {
            RenderTexture.active = old;
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
        }
    }

    static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;

    static void Field(StringBuilder sb, string k, object v, int indent = 2, bool last = false)
    {
        string val = v switch { bool b => b ? "true" : "false", int or long => v.ToString(), _ => Q(v?.ToString() ?? "") };
        sb.Append(new string(' ', indent)).Append(Q(k)).Append(": ").Append(val).Append(last ? "\n" : ",\n");
    }

    static string Q(string s) => "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "") + "\"";
}
