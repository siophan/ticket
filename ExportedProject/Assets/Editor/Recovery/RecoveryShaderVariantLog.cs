using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

// Build diagnostic (RECOVERY_LOG_VARIANTS=1): logs, per shader pass, how many variants carry DOTS_INSTANCING_ON
// before any stripping (First) and after all other stripping callbacks (Last). Strips nothing.
static class RecoveryShaderVariantLog
{
    internal static bool On => Environment.GetEnvironmentVariable("RECOVERY_LOG_VARIANTS") == "1";
    static readonly string[] Watch = { "Universal Render Pipeline/Lit", "Shader Graphs/PaperCard", "Shader Graphs/StudioMetal" };

    // Unity -batchmode -quit -executeMethod RecoveryShaderVariantLog.Report
    public static void Report()
    {
        var t = typeof(UnityEditor.Rendering.EditorGraphicsSettings);
        var p = t.GetProperty("batchRendererGroupShaderStrippingMode");
        var e = p.PropertyType;
        Debug.Log($"[variants] brg stripping = {p.GetValue(null)} ({Convert.ToInt32(p.GetValue(null))}); enum {string.Join(", ", Enum.GetValues(e).Cast<object>().Select(v => $"{v}={Convert.ToInt32(v)}"))}");
    }

    internal static void Log(string stage, Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
    {
        if (!On || !Watch.Contains(shader.name)) return;
        int withDots = data.Count(d => d.shaderKeywordSet.GetShaderKeywords().Any(k => k.name == "DOTS_INSTANCING_ON"));
        var all = data.SelectMany(d => d.shaderKeywordSet.GetShaderKeywords()).Select(k => k.name).Distinct().OrderBy(n => n);
        var platforms = string.Join(",", data.Select(d => d.shaderCompilerPlatform).Distinct());
        Debug.Log($"[variants] {stage} {shader.name} / {snippet.passName} ({snippet.shaderType}): {data.Count} variants, {withDots} with DOTS_INSTANCING_ON, platforms {platforms}; keywords {string.Join(" ", all)}");
    }
}

class RecoveryShaderVariantLogFirst : IPreprocessShaders
{
    public int callbackOrder => int.MinValue;
    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data) => RecoveryShaderVariantLog.Log("first", shader, snippet, data);
}

class RecoveryShaderVariantLogLast : IPreprocessShaders
{
    public int callbackOrder => int.MaxValue;
    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data) => RecoveryShaderVariantLog.Log("last", shader, snippet, data);
}
