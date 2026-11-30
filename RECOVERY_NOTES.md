# 100,000 Tickets — local study recovery

Source game: `/Users/ezreal/Documents/ai/100,000 Tickets Demo` (Cubequad, Unity 6000.6.8f1, IL2CPP, metadata v108, Windows x64)
Method: same as `../gogotown_project` (AssetRipper export + Cpp2IL IL recovery + ILSpy, then rebuild in Unity on macOS).
Tooling reused from `../gogotown_project/Recovery/tools` (bundled dotnet 10.0.404, Cpp2IL source build, ilspycmd).

## Step 2 — Cpp2IL + ILSpy (code)

```bash
GG=/Users/ezreal/Documents/game/gogotown_project/Recovery/tools
export DOTNET_ROOT=$GG/dotnet DOTNET_CLI_TELEMETRY_OPTOUT=1 NO_COLOR=1 PATH="$GG/dotnet:$PATH"

"$GG/dotnet/dotnet" "$GG/Cpp2IL-source/Cpp2IL/bin/Release/net10.0/Cpp2IL.dll" \
  --game-path "/Users/ezreal/Documents/ai/100,000 Tickets Demo" --exe-name "100,000 Tickets" \
  --output-as dll_il_recovery --output-to Recovery/recovered-assemblies

"$GG/ilspy/ilspycmd" -p -o Recovery/decompiled/GameScripts.Runtime \
  -r Recovery/recovered-assemblies Recovery/recovered-assemblies/GameScripts.Runtime.dll
```

Result: 110 assemblies, 33957/33960 methods recovered. Game code = `GameScripts.Runtime.dll`
→ 664 .cs files, ~257k lines.

Not recovered (must be hand-rewritten during rebuild):
- Cpp2IL: `TicketScanner::PayOut`, `ControlHintView::ShowBoundGlyph`, `Sirenix...TypeExtensions::AreGenericConstraintsSatisfiedBy`
- ILSpy: 3 methods in `GameScripts.Common.ReactiveList`, 2 in `GameScripts.Utilities.Common.ListRandomUnique`

## Step 1 — AssetRipper (assets → Unity project)

### Blocker: SerializedFile format 23

Unity 6000.6 writes SerializedFile **format 23**; AssetRipper 2.0.0 (latest release, and master as of
2026-11-28) only accepts up to 22 and silently skips every file ("could not find any valid assets").
What format 23 changed (verified byte-exact on all 9 loose + 22 bundle-internal files with
`Recovery/tools/sf_probe.py`):

- header, object table, script table, externals, user info: identical to 22
- every type entry that carries a type tree (bundles keep them, loose player files strip them) has
  **28 extra bytes** between `oldTypeHash` and the tree:
  `16-byte hash | u32 blobSize | "mhtt" | u32 treeVersion (=23)`;
  `blobSize` covers magic + version + nodeCount + stringBufferSize + nodes (32 B each) + strings.
  Nodes and strings are unchanged.

Fix (`Recovery/tools/V23Shim/V23Shim.cs`, runs on a COPY in `work/game_v22`, original untouched):
set version 23→22 and strip the 28-byte prefix from each type tree (444 trees in this game).
Data offset and file size stay the same (gap zero-filled), so object offsets and bundle directory
entries stay valid. Bundles are LZ4HC-decompressed and rewritten uncompressed (~850 MB).
`Recovery/tools/bundle_extract.py` dumps inner files of a converted bundle for inspection.

```bash
cp -R "/Users/ezreal/Documents/ai/100,000 Tickets Demo" work/game_v22
(cd Recovery/tools/V23Shim && dotnet run V23Shim.cs -- "$PWD/../../../work/game_v22")
```

95% of content is in two Addressables bundles (scenes 221 MB, assets 128 MB compressed).
Known class-layout drift on 6000.6: PlayerSettings (type 129) reads 972/976 bytes.

### Export

AssetRipper 2.0.0 GUI.Free copied to `tools/AssetRipper` (do not run it from `../fishing`, it rewrites its own `temp/`).
Load `work/game_v22` (not the original folder). Export writes `<path>/ExportedProject` + `<path>/AuxiliaryFiles`.

```bash
cd tools/AssetRipper && ./AssetRipper.GUI.Free --headless --port 18731 --log-path ../../Recovery/assetripper.log &
curl -X POST --data-urlencode "path=/Users/ezreal/Documents/ai/100,000 Tickets Demo" http://127.0.0.1:18731/LoadFolder
curl -X POST --data-urlencode "path=$PWD/ExportedProject" http://127.0.0.1:18731/Export/UnityProject
```

Note: the API wants urlencoded forms (multipart → HTTP 415). Default settings; StreamingAssets
(Addressables: scenes bundle + localization tables) are included. `LoadFolder` returns before
processing ends — wait for `Finished processing assets` in the log before exporting.

### Result (2026-11-29)

`ExportedProject/` (Unity 6000.6.8f1, 1.8 GB; local editor is 6000.6.9f1):

- scenes: `GameAssets/Levels/Casino/Casino.unity` (main level, 211 MB, 93,755 GameObjects, ~46k
  ticket piles in 5 colours, 60 lights), `GameAssets/Scenes/Main.unity`, `Initial.unity`
- 608 textures, 373 sprites, 168 materials, 85 meshes, 58 prefabs, 85 shaders (dummy), 92 audio
  clips, 21 fonts, 779 .asset (configs, localization tables for 16 languages)
- game code is referenced as `Assets/Plugins/GameScripts.Runtime.dll` (Cpp2IL stub DLL);
  readable source is in `Recovery/decompiled/GameScripts.Runtime`

Known export errors (to handle in the rebuild step):

- MonoBehaviour layout mismatch (4–8 bytes short, Unity 6000.6 drift): `UniversalAdditionalLightData` ×4,
  `GameScripts.Cameras.CameraOutline` ×4, `CameraForeground` ×2, `GameScripts.Rendering.InFocusFeature` ×1
- PlayerSettings (type 129) 972/976 bytes
- `LiberationSans SDF Atlas` texture not converted
- `Assets/StreamingAssets` holds an 851 MB copy of the converted bundles — not needed by the
  extracted project, remove before opening in Unity

`work/_failed_export_v23` and `work/_partial_export_v1` are outputs of the failed first two
attempts and can be deleted. `work/game_v22` is needed only to re-run the export.
