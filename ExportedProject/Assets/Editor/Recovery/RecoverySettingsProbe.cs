using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GameScripts.Core.Services;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LocalizationService;
using GameScripts.Services.SettingsService;
using GameScripts.UI.Windows.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// M4 check, driven by RecoveryPlaySmoke when RECOVERY_SMOKE_SETTINGS=1: in the main menu, report what audio plays,
// open the settings popup through its button, step the language, master volume and a toggle row the way the
// keyboard / gamepad does (SettingRow.StepLeft/StepRight/Press), check the mixer, the locale and the shown texts
// follow, put every value back, close the popup and check ComputerSettings.es3 was written.
static class RecoverySettingsProbe
{
    public static bool Done { get; private set; }
    static Action<string> log;
    static Action<string> shot, texts;
    static double start = -1;
    static int step;
    static double nextAt;
    static int langBefore = -1;
    static float masterBefore, effectsBefore;
    static bool toggleBefore;
    static SettingId toggleId = SettingId.HeadBob;
    static DateTime settingsWriteBefore;

    static T Service<T>() where T : class, IService
    {
        try { return ServicesProvider.Instance.GetService<T>(); } catch { return null; }
    }

    static string SettingsFile => System.IO.Path.Combine(Application.persistentDataPath, "ComputerSettings.es3");

    public static void Tick(double t, Action<string> logLine, Action<string> takeShot, Action<string> dumpTexts)
    {
        if (Done) return;
        log = logLine; shot = takeShot; texts = dumpTexts;
        if (start < 0) { start = t; nextAt = t + 3; }
        if (t < nextAt) return;
        try { Step(t); }
        catch (Exception e) { log($"[settings] step {step} threw {e.GetType().Name}: {e.Message}"); Done = true; }
    }

    static void Wait(double t, double seconds) { nextAt = t + seconds; step++; }

    static void Step(double t)
    {
        var settings = Service<ISettingsService>();
        var loc = Service<ILocalizationService>();
        switch (step)
        {
            case 0:
                AudioReport("menu");
                settingsWriteBefore = File.Exists(SettingsFile) ? File.GetLastWriteTimeUtc(SettingsFile) : DateTime.MinValue;
                log($"[settings] before: language {loc.CurrentLanguage} ({loc.GetLanguageName(loc.CurrentLanguage)}) of {loc.LanguageCount}, " +
                    $"master {settings.GetValue(SettingId.MasterVolume):0.00}, effects {settings.GetValue(SettingId.EffectsVolume):0.00}, {toggleId} {settings.IsOn(toggleId)}");
                var opener = UnityEngine.Object.FindObjectsByType<SettingsOpenButtonClickHandler>(FindObjectsSortMode.None).FirstOrDefault(h => h.isActiveAndEnabled);
                if (opener == null) { log("[settings] no active settings button"); Done = true; return; }
                var button = Field(opener, "button") as Component;
                ClickUi(button ? button.gameObject : opener.gameObject);
                log($"[settings] clicked {Path(button ? button.transform : opener.transform)}");
                Wait(t, 2);
                break;
            case 1:
            {
                var popup = UnityEngine.Object.FindFirstObjectByType<SettingsPopup>();
                log($"[settings] popup {(popup ? (popup.isActiveAndEnabled ? "shown" : "inactive") : "missing")}");
                shot("play-settings-open.png");
                texts("play-texts-settings.txt");
                var rows = UnityEngine.Object.FindObjectsByType<SettingRow>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                log($"[settings] {rows.Length} rows: " + string.Join(", ", rows.OrderBy(r => r.Id).Select(r => $"{r.Id}:{r.GetType().Name.Replace("Setting", "").Replace("Row", "")}{(r.gameObject.activeInHierarchy ? "" : "(hidden)")}")));
                if (popup) log("[settings] buttons: " + string.Join(", ", popup.GetComponentsInChildren<UnityEngine.UI.Selectable>(true).Select(b => b.name).Distinct().Take(40)));
                Wait(t, 1);
                break;
            }
            case 2:
            {
                langBefore = loc.CurrentLanguage;
                var row = Row<SettingLanguageRow>();
                if (row == null) { log("[settings] no language row"); Wait(t, 0); break; }
                row.StepRight();
                log($"[settings] language row StepRight: {langBefore} -> {loc.CurrentLanguage} ({loc.GetLanguageName(loc.CurrentLanguage)}), locale {UnityEngine.Localization.Settings.LocalizationSettings.SelectedLocale?.Identifier.Code}");
                Wait(t, 2);
                break;
            }
            case 3:
                shot("play-settings-language.png");
                texts("play-texts-settings-language.txt");
                log($"[settings] after switch, sample texts: {SampleTexts()}");
                Wait(t, 0.5);
                break;
            case 4:
            {
                var row = Row<SettingLanguageRow>();
                int guard = 0;
                while (row != null && loc.CurrentLanguage != langBefore && guard++ < 40) row.StepRight();
                log($"[settings] language back to {loc.CurrentLanguage} ({loc.GetLanguageName(loc.CurrentLanguage)}), locale {UnityEngine.Localization.Settings.LocalizationSettings.SelectedLocale?.Identifier.Code}");
                Wait(t, 1);
                break;
            }
            case 5:
            {
                masterBefore = settings.GetValue(SettingId.MasterVolume);
                effectsBefore = settings.GetValue(SettingId.EffectsVolume);
                string mixerBefore = MixerReport();
                var row = RowFor(SettingId.MasterVolume);
                if (row == null) { log("[settings] no master volume row"); Wait(t, 0); break; }
                for (int i = 0; i < 3; i++) row.StepLeft();
                log($"[settings] master volume StepLeft x3: {masterBefore:0.00} -> {settings.GetValue(SettingId.MasterVolume):0.00}; mixer {mixerBefore} -> {MixerReport()}");
                Wait(t, 1);
                break;
            }
            case 6:
            {
                var row = RowFor(SettingId.MasterVolume);
                int guard = 0;
                while (row != null && settings.GetValue(SettingId.MasterVolume) < masterBefore - 0.001f && guard++ < 40) row.StepRight();
                if (Mathf.Abs(settings.GetValue(SettingId.MasterVolume) - masterBefore) > 0.001f) settings.SetValue(SettingId.MasterVolume, masterBefore);
                log($"[settings] master volume back to {settings.GetValue(SettingId.MasterVolume):0.00}; mixer {MixerReport()}");
                toggleBefore = settings.IsOn(toggleId);
                var toggle = RowFor(toggleId);
                if (toggle == null) { log($"[settings] no {toggleId} row"); Wait(t, 0); break; }
                toggle.Press();
                log($"[settings] {toggleId} Press: {toggleBefore} -> {settings.IsOn(toggleId)}");
                toggle.Press();
                log($"[settings] {toggleId} Press again: {settings.IsOn(toggleId)}");
                Wait(t, 1);
                break;
            }
            case 7:
            {
                // close the way a player does: the popup's close/back button, else Escape through the UI service
                var popup = UnityEngine.Object.FindFirstObjectByType<SettingsPopup>();
                var close = popup ? popup.GetComponentsInChildren<UnityEngine.UI.Selectable>(true)
                    .FirstOrDefault(b => b.gameObject.activeInHierarchy && (b.name.IndexOf("Close", StringComparison.OrdinalIgnoreCase) >= 0 || b.name.IndexOf("Back", StringComparison.OrdinalIgnoreCase) >= 0)) : null;
                if (close) { ClickUi(close.gameObject); log($"[settings] clicked {Path(close.transform)}"); }
                else
                {
                    log("[settings] no close button found, hiding the popup through UIPopup.Hide");
                    popup?.GetType().GetMethod("Hide", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null)?.Invoke(popup, null);
                }
                Wait(t, 2);
                break;
            }
            case 8:
            {
                var popup = UnityEngine.Object.FindFirstObjectByType<SettingsPopup>();
                var written = File.Exists(SettingsFile) ? File.GetLastWriteTimeUtc(SettingsFile) : DateTime.MinValue;
                log($"[settings] popup after close: {(popup && popup.isActiveAndEnabled ? "still shown" : "hidden")}; ComputerSettings.es3 {(written > settingsWriteBefore ? "written" : "not written")} ({(File.Exists(SettingsFile) ? new FileInfo(SettingsFile).Length : 0)} bytes)");
                log($"[settings] after: language {loc.CurrentLanguage}, master {settings.GetValue(SettingId.MasterVolume):0.00}, effects {settings.GetValue(SettingId.EffectsVolume):0.00}, {toggleId} {settings.IsOn(toggleId)}");
                shot("play-settings-closed.png");
                Done = true;
                break;
            }
        }
    }

    public static void AudioReport(string where)
    {
        var listeners = UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
        var sources = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        var playing = sources.Where(s => s.isPlaying).ToList();
        log?.Invoke($"[audio] {where}: listeners {listeners.Count(l => l.isActiveAndEnabled)}, sources {sources.Length}, playing {playing.Count}, " +
            $"AudioListener.volume {AudioListener.volume:0.00} pause={AudioListener.pause}, output {AudioSettings.outputSampleRate} Hz {AudioSettings.driverCapabilities}; mixer {MixerReport()}");
        foreach (var s in playing.Take(12))
            log?.Invoke($"[audio]   {s.name}: clip {(s.clip ? s.clip.name + $" {s.clip.length:0.0}s loaded={s.clip.loadState}" : "-")} vol {s.volume:0.00} t={s.time:0.0} group {(s.outputAudioMixerGroup ? s.outputAudioMixerGroup.name : "-")} spatial {s.spatialBlend:0.0}");
    }

    static string MixerReport()
    {
        try
        {
            var config = Service<IConfigsProvider>()?.GetConfig<SoundsConfig>();
            if (config == null || config.Mixer == null) return "no mixer";
            return string.Join(" ", config.MixerVolumes.Select(v => config.Mixer.GetFloat(v.ExposedParameter, out var db) ? $"{v.ExposedParameter}={db:0.0}dB" : $"{v.ExposedParameter}=?"));
        }
        catch (Exception e) { return "mixer error " + e.GetType().Name; }
    }

    static string SampleTexts() => string.Join(" | ", UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None)
        .Where(x => x.isActiveAndEnabled && !string.IsNullOrWhiteSpace(x.text) && x.text.Length > 3 && !x.text.Any(char.IsDigit)).Select(x => x.text.Replace("\n", " ")).Distinct().Take(6));

    static T Row<T>() where T : SettingRow => UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();

    static SettingRow RowFor(SettingId id) => UnityEngine.Object.FindObjectsByType<SettingRow>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(r => r.Id == id);

    static object Field(object o, string name)
    {
        for (var ty = o.GetType(); ty != null; ty = ty.BaseType)
        {
            var f = ty.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (f != null) return f.GetValue(o);
        }
        return null;
    }

    static string Path(Transform tr) => tr.parent ? Path(tr.parent) + "/" + tr.name : tr.name;

    static void ClickUi(GameObject go)
    {
        var e = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, clickCount = 1 };
        ExecuteEvents.Execute(go, e, ExecuteEvents.pointerEnterHandler);
        ExecuteEvents.Execute(go, e, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute(go, e, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(go, e, ExecuteEvents.pointerClickHandler);
    }
}
