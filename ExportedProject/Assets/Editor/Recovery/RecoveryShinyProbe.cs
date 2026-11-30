using System;
using System.Linq;
using Coffee.UIExtensions;
using GameScripts.UI.Common;
using UnityEngine;
using UnityEngine.UI;

// RECOVERY_SMOKE_SHINY=1 (M5): checks the hand-written UIShiny on the main menu.
// From 4 s to 9.5 s (editor clock) it logs every 0.25 s the band position of each UIShiny, and once
// each: graphic, material, render material + its _ParamTex, parameter row, packed uv of the first vertex.
// Screenshots: one when a sweeping layer is mid-band (effectFactor 0.45..0.55), one at rest (0).
static class RecoveryShinyProbe
{
    static bool described, midShot, restShot;
    static double nextSample;

    public static void Tick(double t, Action<string> log, Action<string> shoot)
    {
        if (t < 4 || t > 9.5) return;
        var shinies = UnityEngine.Object.FindObjectsByType<UIShiny>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (!described)
        {
            described = true;
            var sweeps = UnityEngine.Object.FindObjectsByType<UIShineSweep>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            log($"[shiny] {t:0.0}s {shinies.Length} UIShiny, {sweeps.Length} UIShineSweep (sweeping: {sweeps.Count(s => s.IsSweeping)})");
            foreach (var s in shinies)
            {
                var g = s.graphic;
                var mfr = g ? g.materialForRendering : null;
                var ptex = mfr && mfr.HasProperty("_ParamTex") ? mfr.GetTexture("_ParamTex") : null;
                log($"[shiny]   {Path(s.transform)} active={s.isActiveAndEnabled} graphic={g?.GetType().Name} " +
                    $"material={g?.material?.name} render={mfr?.name} shader={mfr?.shader?.name} " +
                    $"_ParamTex={(ptex ? $"{ptex.width}x{ptex.height}" : "none")} row={s.parameterIndex} " +
                    $"width={s.width:0.00} soft={s.softness:0.00} bright={s.brightness:0.00} gloss={s.gloss:0.00} rot={s.rotation:0}");
            }
        }
        if (t < nextSample) return;
        nextSample = t + 0.25;
        var active = shinies.Where(s => s.isActiveAndEnabled).ToArray();
        log($"[shiny] {t:0.00}s factors: {string.Join(" ", active.Select(s => s.effectFactor.ToString("0.00")))}");
        float f = active.Length > 0 ? active.Max(s => s.effectFactor) : -1;
        if (!midShot && f >= 0.45f && f <= 0.55f) { midShot = true; shoot("play-shiny-mid.png"); log($"[shiny] mid shot at {t:0.00}s (factor {f:0.00})"); }
        if (!restShot && f == 0 && t > 5) { restShot = true; shoot("play-shiny-rest.png"); log($"[shiny] rest shot at {t:0.00}s"); }
    }

    static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
}
