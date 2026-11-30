using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// M4: player builds in batch mode.
//   Unity -batchmode -quit -projectPath ExportedProject -buildTarget OSXUniversal -executeMethod RecoveryBuild.BuildMac -logFile ...
//   Unity -batchmode -quit -projectPath ExportedProject -buildTarget Win64 -executeMethod RecoveryBuild.BuildWindows -logFile ...
// Builds Addressables content first (the game loads configs, prefabs and audio through Addressables; the
// content is per platform, so it must match the active build target), then the player (Mono) and writes
// Recovery/probe/build.json (Mac) or build-windows.json (Windows).
//   Mac:     Apple silicon, ../Build/Mac/100000Tickets.app
//   Windows: x86_64, ../Build/Windows/100000Tickets.exe. Mono, not IL2CPP like the original: IL2CPP for
//            Windows can only be built on a Windows host. Cannot be run on this Mac.
// Pass -buildTarget so the editor opens on that platform; otherwise BuildPlayer switches mid-run.
// Product / company names stay as they are, so the player shares its saves with the editor runs.
static class RecoveryBuild
{
    static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));

    public static void BuildMac() => Build(BuildTarget.StandaloneOSX, "Build/Mac/100000Tickets.app", "build.json");

    public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "Build/Windows/100000Tickets.exe", "build-windows.json");

    static void Build(BuildTarget buildTarget, string relOut, string reportName)
    {
        var sb = new StringBuilder("{\n");
        int exitCode = 1;
        var started = DateTime.Now;
        try
        {
            sb.Append($"  \"target\": {Q(buildTarget.ToString())},\n");
            if (EditorUserBuildSettings.activeBuildTarget != buildTarget)
            {
                Debug.Log($"[build] switching active target {EditorUserBuildSettings.activeBuildTarget} -> {buildTarget}");
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, buildTarget))
                    throw new Exception($"could not switch to {buildTarget} (platform module installed?)");
            }

            // RECOVERY_BUILD_SKIP_AA=1: reuse the last Addressables content build (script-only changes)
            if (Environment.GetEnvironmentVariable("RECOVERY_BUILD_SKIP_AA") == "1")
            {
                sb.Append("  \"addressables\": \"skipped (reused last content build)\",\n");
                Debug.Log("[build] addressables: skipped");
            }
            else
            {
                AddressableAssetSettings.BuildPlayerContent(out var aaResult);
                bool aaOk = string.IsNullOrEmpty(aaResult.Error);
                sb.Append($"  \"addressables\": {Q(aaOk ? "ok" : aaResult.Error)},\n  \"addressablesSeconds\": {aaResult.Duration:0.0},\n");
                Debug.Log($"[build] addressables: {(aaOk ? "ok" : aaResult.Error)} in {aaResult.Duration:0.0}s, output {aaResult.OutputPath}");
                if (!aaOk) return;
            }

            var target = NamedBuildTarget.Standalone;
            if (PlayerSettings.GetScriptingBackend(target) != ScriptingImplementation.Mono2x)
            {
                Debug.Log($"[build] scripting backend {PlayerSettings.GetScriptingBackend(target)} -> Mono (no Mac IL2CPP module installed)");
                PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.Mono2x);
            }
            // same key UnityEditor.OSXStandalone.UserBuildSettings.architecture writes (that assembly is not referenced here)
            if (buildTarget == BuildTarget.StandaloneOSX)
                EditorUserBuildSettings.SetPlatformSettings("Standalone", "OSXUniversal", "Architecture", "ARM64");

            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var outPath = Path.Combine(Root, relOut);
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outPath,
                target = buildTarget,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            });
            var s = report.summary;
            sb.Append($"  \"result\": {Q(s.result.ToString())},\n  \"scenes\": [{string.Join(", ", scenes.Select(Q))}],\n");
            sb.Append($"  \"output\": {Q(outPath)},\n  \"sizeMB\": {s.totalSize / 1048576.0:0.0},\n  \"errors\": {s.totalErrors},\n  \"warnings\": {s.totalWarnings},\n");
            sb.Append($"  \"buildSeconds\": {s.totalTime.TotalSeconds:0},\n");
            var errors = report.steps.SelectMany(st => st.messages).Where(m => m.type == LogType.Error || m.type == LogType.Exception).Select(m => m.content).Distinct().Take(20);
            sb.Append($"  \"errorMessages\": [{string.Join(", ", errors.Select(Q))}],\n");
            Debug.Log($"[build] player: {s.result}, {s.totalSize / 1048576.0:0.0} MB, {s.totalErrors} errors, {s.totalWarnings} warnings, {s.totalTime.TotalSeconds:0}s -> {outPath}");
            if (s.result == BuildResult.Succeeded) exitCode = 0;
        }
        catch (Exception e)
        {
            sb.Append($"  \"exception\": {Q(e.ToString())},\n");
            Debug.LogException(e);
        }
        finally
        {
            sb.Append($"  \"totalSeconds\": {(DateTime.Now - started).TotalSeconds:0}\n}}\n");
            File.WriteAllText(Path.Combine(Root, "Recovery/probe", reportName), sb.ToString());
            EditorApplication.Exit(exitCode);
        }
    }

    static string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "") + "\"";
}
