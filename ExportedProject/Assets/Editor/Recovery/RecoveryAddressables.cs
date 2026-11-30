using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;

// Rebuilds the game's Addressables setup from the shipped catalog (AssetRipper exports the assets but
// not the Addressables groups, so labels/addresses/AssetReferences resolve to nothing).
//
//   Unity -batchmode -projectPath ExportedProject -executeMethod RecoveryAddressables.DumpCatalog -logFile ...
//
// Writes ../Recovery/addressables/catalog-dump.json: one record per addressable asset
// (internalId = original project path, primary key = address, all keys = labels + GUID + address).
public static class RecoveryAddressables
{
    const string Catalog = "/Users/ezreal/Documents/ai/100,000 Tickets Demo/100,000 Tickets_Data/StreamingAssets/aa/catalog.bin";
    static string OutDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Recovery/addressables"));

    public static void DumpCatalog()
    {
        int exit = 0;
        try
        {
            Directory.CreateDirectory(OutDir);
            var load = typeof(ContentCatalogData).GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
                .First(m => m.Name == "LoadFromFile" && m.GetParameters().Length == 2 && m.GetParameters()[1].ParameterType == typeof(bool));
            var data = (ContentCatalogData)load.Invoke(null, new object[] { Catalog, false });
            var locator = (IResourceLocator)typeof(ContentCatalogData).GetMethod("CreateCustomLocator", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(data, new object[] { "", null });

            // location (provider + internalId) -> record
            var records = new Dictionary<string, Rec>();
            foreach (var key in locator.Keys)
            {
                if (!locator.Locate(key, null, out var locs)) continue;
                foreach (var loc in locs)
                {
                    if (loc.ProviderId.EndsWith("AssetBundleProvider")) continue;   // bundles themselves
                    var id = loc.ProviderId + "|" + loc.InternalId;
                    if (!records.TryGetValue(id, out var r))
                        records[id] = r = new Rec
                        {
                            internalId = loc.InternalId, primaryKey = loc.PrimaryKey, provider = loc.ProviderId,
                            type = loc.ResourceType?.FullName ?? "",
                            bundles = (loc.Dependencies ?? new List<IResourceLocation>()).Select(d => d.PrimaryKey).ToList()
                        };
                    var k = key.ToString();
                    if (!r.keys.Contains(k)) r.keys.Add(k);
                }
            }
            var sb = new StringBuilder("[\n");
            var list = records.Values.OrderBy(r => r.internalId).ToList();
            for (int i = 0; i < list.Count; i++)
            {
                var r = list[i];
                sb.Append("  {").Append($"\"internalId\": {Q(r.internalId)}, \"primaryKey\": {Q(r.primaryKey)}, \"provider\": {Q(r.provider)}, \"type\": {Q(r.type)}, ")
                  .Append($"\"keys\": [{string.Join(", ", r.keys.Select(Q))}], \"bundles\": [{string.Join(", ", r.bundles.Select(Q))}]")
                  .Append(i < list.Count - 1 ? "},\n" : "}\n");
            }
            sb.Append("]\n");
            File.WriteAllText(Path.Combine(OutDir, "catalog-dump.json"), sb.ToString());
            Debug.Log($"[RecoveryAddressables] {list.Count} locations, {locator.Keys.Count()} keys");
        }
        catch (Exception e) { Debug.LogException(e); exit = 1; }
        EditorApplication.Exit(exit);
    }

    // Step 2 (after Recovery/tools/addressables_rebuild.py --apply gave the assets their original guids):
    // one group with every catalog asset under its original address and labels; editor play mode reads
    // straight from the AssetDatabase.
    //   Unity -batchmode -projectPath ExportedProject -executeMethod RecoveryAddressables.RebuildGroups -logFile ...
    public static void RebuildGroups()
    {
        int exit = 0;
        try
        {
            var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
            const string GroupName = "Recovered Content";
            var group = settings.FindGroup(GroupName) ?? settings.CreateGroup(GroupName, false, false, true, null,
                typeof(UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema),
                typeof(UnityEditor.AddressableAssets.Settings.GroupSchemas.ContentUpdateGroupSchema));
            int added = 0, missing = 0;
            foreach (var line in File.ReadAllLines(Path.Combine(OutDir, "entries.tsv")))
            {
                var f = line.Split('\t');
                var guid = AssetDatabase.AssetPathToGUID(f[0]);
                if (string.IsNullOrEmpty(guid) || AssetDatabase.LoadMainAssetAtPath(f[0]) == null) { missing++; Debug.LogError("[RecoveryAddressables] missing " + f[0]); continue; }
                var entry = settings.CreateOrMoveEntry(guid, group, false, false);
                entry.address = f[1];
                foreach (var label in (f.Length > 2 ? f[2] : "").Split(';').Where(l => l.Length > 0))
                {
                    settings.AddLabel(label, false);
                    entry.SetLabel(label, true, false, false);
                }
                added++;
            }
            // entries left pointing at assets that no longer exist (their guid changed)
            int removed = 0;
            foreach (var g in settings.groups.Where(g => g != null))
                foreach (var e in g.entries.ToList())
                    if (string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(e.guid))) { g.RemoveAssetEntry(e, false); removed++; }

            var builders = settings.DataBuilders;
            int fast = builders.FindIndex(b => b != null && b.GetType().Name == "BuildScriptFastMode");
            if (fast >= 0) settings.ActivePlayModeDataBuilderIndex = fast;

            settings.SetDirty(UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            AssetDatabase.SaveAssets();
            Debug.Log($"[RecoveryAddressables] group '{GroupName}': {added} entries, {missing} missing, {removed} stale removed, play mode builder {fast}");
            if (missing > 0) exit = 1;
        }
        catch (Exception e) { Debug.LogException(e); exit = 1; }
        EditorApplication.Exit(exit);
    }

    class Rec
    {
        public string internalId, primaryKey, provider, type;
        public List<string> keys = new();
        public List<string> bundles = new();
    }

    static string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "") + "\"";
}
