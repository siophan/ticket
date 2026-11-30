using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

// Dynamic TMP font assets write glyphs into their atlas texture at runtime as Alpha8 bytes. AssetRipper
// exported those atlases as 1x1 PNGs whose importer uses automatic format + compression, so TMP grew a
// compressed texture and the glyphs came out as garbage (tiny, scrambled CJK text). This switches every
// dynamic font's atlas to an uncompressed, readable, single-channel Alpha8 texture.
//
//   Unity -batchmode -projectPath ExportedProject -executeMethod RecoveryFonts.FixDynamicAtlases -logFile ...
public static class RecoveryFonts
{
    public static void FixDynamicAtlases()
    {
        int exit = 0;
        try
        {
            int changed = 0, fonts = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:TMP_FontAsset"))
            {
                var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
                if (font == null || font.atlasPopulationMode != AtlasPopulationMode.Dynamic) continue;
                fonts++;
                foreach (var tex in font.atlasTextures ?? new Texture2D[0])
                {
                    if (tex == null) continue;
                    var path = AssetDatabase.GetAssetPath(tex);
                    // atlases embedded in the font asset itself are already fine
                    if (string.IsNullOrEmpty(path) || path == AssetDatabase.GetAssetPath(font)) continue;
                    if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
                    ti.textureType = TextureImporterType.SingleChannel;
                    var s = new TextureImporterSettings();
                    ti.ReadTextureSettings(s);
                    s.singleChannelComponent = TextureImporterSingleChannelComponent.Alpha;
                    s.alphaSource = TextureImporterAlphaSource.FromInput;
                    s.readable = true;
                    s.mipmapEnabled = false;
                    s.sRGBTexture = false;
                    s.filterMode = FilterMode.Bilinear;
                    s.wrapMode = TextureWrapMode.Clamp;
                    ti.SetTextureSettings(s);
                    ti.textureCompression = TextureImporterCompression.Uncompressed;
                    var def = ti.GetDefaultPlatformTextureSettings();
                    def.format = TextureImporterFormat.Alpha8;
                    def.textureCompression = TextureImporterCompression.Uncompressed;
                    def.maxTextureSize = Mathf.Max(def.maxTextureSize, Mathf.Max(font.atlasWidth, font.atlasHeight));
                    ti.SetPlatformTextureSettings(def);
                    foreach (var platform in new[] { "Standalone", "OSX", "Windows" })
                    {
                        var p = ti.GetPlatformTextureSettings(platform);
                        if (!p.overridden) continue;
                        p.format = TextureImporterFormat.Alpha8;
                        p.textureCompression = TextureImporterCompression.Uncompressed;
                        ti.SetPlatformTextureSettings(p);
                    }
                    ti.SaveAndReimport();
                    changed++;
                    Debug.Log($"[RecoveryFonts] {font.name}: {path} -> Alpha8 uncompressed readable");
                }
            }
            Debug.Log($"[RecoveryFonts] {fonts} dynamic fonts, {changed} atlas textures changed");
        }
        catch (System.Exception e) { Debug.LogException(e); exit = 1; }
        EditorApplication.Exit(exit);
    }
}
