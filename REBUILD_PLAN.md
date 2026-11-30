# Step 3 — rebuild plan

Goal: a readable Unity 6000.6 project on macOS that plays like the original, for local study.

## Findings that shape the route

- `Recovery/decompiled` (Cpp2IL IL recovery → ILSpy) is NOT compilable C#: it inlines `List<T>`
  internals, uses raw pointers, has `NoteDecompilerIssue("Method not found @...")` placeholders.
  It is reference material only; real method bodies are rewritten by hand (same as gogotown).
- `ExportedProject/Assets/Plugins/*.dll` are AssetRipper Level2 stubs: valid IL, empty bodies.
  Safe to compile against; no behaviour.
- AssetRipper also stubbed the Unity packages (URP, uGUI/TMP, Localization, InputSystem,
  Cinemachine, ...) and engine modules into `Plugins`, and `manifest.json` lists no packages.
- Script references in scenes/prefabs/assets (840 YAML files):
  48,023 → `GameScripts.Runtime.dll`; 3,628 → Unity package stubs; 22 → third-party stubs.

## Route

Game code moves from stub DLL to source, so it can be read and filled in:

1. `GameScripts.Runtime` source stubs: ILSpy on the *stub* DLL (clean signatures + fields, empty
   bodies) into `Assets/Scripts/GameScripts.Runtime`, asmdef named `GameScripts.Runtime`
   (assembly name must match: SerializeReference data stores it).
2. Real Unity packages in `manifest.json`; Unity stub DLLs and engine-module stubs removed.
3. Third-party stubs (UniTask, DOTween, Odin, EasySave3, MoreMountains, Dreamteck, Steamworks,
   NiceVibrations, Coffee.UIEffect, Beardy) kept as DLLs for now.
4. Offline script-reference remap in all YAML: `(stubGuid, fileID=MD4("s\0\0\0"+ns+name))` →
   `(.cs guid, 11500000)` for game code and Unity packages.
5. Hand-implement method bodies, using `Recovery/decompiled` + Cpp2IL ISIL as reference.

## Milestones

- **M1 opens and compiles**: packages resolved, 0 compile errors, Casino scene opens in the
  Editor with 0 missing scripts. (no behaviour yet)
- **M2 looks right**: shaders/materials (AssetRipper exported dummy shaders), URP asset and
  renderer features, lighting; screenshot comparable to the original game.
- **M3 core loop plays**: real UniTask / DOTween / Steamworks.NET / UIEffect (open source,
  needs download approval); minimal re-implementations of the used parts of paid libraries
  (Odin, EasySave3, MoreMountains, Dreamteck); services + boot flow (Initial → Main → Casino);
  buying, scratching and scanning tickets, payouts (`TicketScanner.PayOut` was not decompiled
  at all), currency, upgrades.
- **M4 everything else**: endings, UI flows, save/load, audio, localization switching.

## Progress log

### 2026-11-29 — M1 setup

- `Assets/StreamingAssets` (851 MB copy of converted bundles) removed; originals in `work/game_v22`.
- 33 Unity-package / engine-module / BCL stub DLLs and the `GameScripts.Runtime.dll` stub moved to
  `Recovery/backups/Plugins` (with .meta — the remap needs their guids). 21 third-party stubs stay.
- `Packages/manifest.json`: URP 17.6.0, ugui 2.6.0 (includes TMP), cinemachine 6.6.0,
  timeline 6.6.0, localization 1.5.14, addressables 2.11.2, inputsystem 1.20.1, collections 6.6.0,
  splines 2.9.2, mathematics 1.4.0, burst 2.0.0, nuget.newtonsoft-json 3.2.2.
- `Assets/Scripts/GameScripts.Runtime`: ILSpy of the stub DLL, 661 .cs / 43k lines, asmdef
  `GameScripts.Runtime`; .meta guids = md5("tickets-rebuild:" + project-relative path).
  Compiler-generated async state-machine structs are kept for now: they list each async method's
  locals and are useful when rewriting bodies.
- `Recovery/tools/ScriptRemap/ScriptRemap.cs`: 51,651 / 51,651 script references in 363 YAML files
  remapped (0 hash misses, 0 unresolved). Package sources for Localization / InputSystem read from
  `work/pkg_src` (registry tarballs); others from the editor's BuiltInPackages.
- `Assets/Editor/Recovery` (asmdef `Recovery.Editor`, independent of game code): `RecoveryProbe`
  (`BatchAudit` → `Recovery/probe/audit.json` + `casino.png`), `FixURPGlobalSettings` (from gogotown).

- First Unity run: UPM timed out on download.packages.unity.com for Localization (curl to the
  same host worked) → manifest points at the downloaded tarball
  `file:../../work/pkg_src/com.unity.localization-1.5.14.tgz`.
- ILSpy must run with `-lv CSharp9_0` (Unity's compiler is C# 9; file-scoped namespaces fail).
- `Recovery/tools/quick_compile.sh`: csc on Unity's last rsp, ~2 s per check.

### M1 reached (2026-11-29)

`Recovery/probe/audit.json`: compile OK; Casino 93,755 GameObjects / 280,984 components /
**0 missing scripts**; Main and Initial 0 missing. `Recovery/probe/casino-overview.png` renders the
rotunda with correct URP Lit textures.

Lesson that applies to the whole rebuild: **stub constructors are empty, so every field
initializer is lost.** Scene/asset objects get values from serialized data, but anything created at
runtime (`new`, `ScriptableObject.CreateInstance`) has null/zero fields. First hit: URP instantiates
every `VolumeComponent` at pipeline creation; `GameScripts.Rendering.SpeedBlur` had null
parameters → NRE → no pipeline → black frames. Restored its initializers and `IsActive()` from the
Cpp2IL output (`// [recovered]` comments mark hand-restored code).

Open issues for M2:

- `casino-maincamera.png` (game's own `Bootstraper/MainCamera` from Main) is still black —
  probably camera stack / runtime camera setup (`CameraAgent`, `CameraForeground`...)
- ticket piles and some props use the game's own shaders → AssetRipper dummies render white;
  background/sky is white
- 5× `There is no active LocalizationSettings` (settings asset not registered in EditorBuildSettings)
- export-time layout mismatches left these components with default data: CameraOutline ×4,
  UniversalAdditionalLightData ×4, CameraForeground ×2, InFocusFeature ×1
- `TMP_FontAsset m_AtlasTextures` MissingReferenceException at editor quit (harmless, also in gogotown)

### M2 part 1 — materials, sky, main camera (2026-11-29)

- **Real shaders for package shaders**: `Recovery/tools/shader_remap.py` indexes real shaders by name
  (URP package + TMP essentials copied from the editor's `TMP Essential Resources.unitypackage` into
  `Assets/TextMesh Pro/Shaders` with their original guids) and rewrites every
  `{fileID: 4800000, guid: <dummy>}` → real shader. 61 dummies (URP Lit, Particles/Unlit, TMP SDF,
  URP hidden post shaders) replaced, 145 references in 128 files; dummies moved to
  `Recovery/backups/Shader` (their duplicate names would shadow the real ones in `Shader.Find`).
- **Game Shader Graphs rebuilt** (`Recovery/tools/gen_recovered_shaders.py`): each is URP `Lit.shader`
  with the original Properties, a generated `<Key>Input.hlsl` (LitInput + extra CBUFFER fields, SRP
  Batcher compatible) and a swapped forward fragment (`Assets/Shaders/Recovered/RecoveredForward.hlsl`)
  that calls hand-written `RecoveredSurface()` in `Assets/Shaders/Recovered/<Key>Surface.hlsl`. Written
  over the dummy file in place so material guids stay valid; `_0` duplicates merged. PaperCard,
  ScratchCoating, FoilFlake, ShineSweep, StudioMetal. Effects are approximations from property
  names/defaults + how the C# sets them (to refine when the gameplay code runs):
  - ScratchCoating: `_FoilRect` = (centre.xy, size.xy) of `FoilArea` **in the ticket mesh's object
    space** (checked: FoilArea centre y × 2.8827 mesh scale = TicketPrint y); `_ScratchMask` R 1 =
    scratched; `_Dissolve` reveal with glowing rim; coating lifted by `_SurfaceOffset` in the vertex.
- **Skybox/Photo Sky** written by hand (polar photo, zenith at centre, sun disk from the main light).
- **"Black main camera" was a probe artefact**: no CinemachineBrain at edit time, so the camera sat at
  the origin. The probe now copies the level's `CinemachineCamera` pose (Player/Head/PlayerCamera) and
  renders a warm-up frame first (the first frame after a scene load misses some objects).
- LocalizationSettings registered in `ProjectSettings/EditorBuildSettings.asset` → 0 localization errors.
- Probe reports `shaderErrors` (project shaders that fail to compile): currently none.
- Screenshots: `Recovery/probe/casino-maincamera.png` (player view: carpet, colourful ticket
  mountain), `casino-overview.png` (rotunda, glass dome now transparent, sky).

Still open for M2:

- the game's renderer features / post effects are stubs and their shaders dummies: CameraOutline,
  InFocus, SpeedBlur, VolumetricGodRays, ContactShadow, Brightness (+ ColorPyramidPS), UI
  BrightnessPreview, UIEffect Shiny (Coffee.UIEffect, open source, comes with M3)
- ~~ProBuilder6/Standard Vertex Color (1 material) still a dummy~~ → rebuilt 2026-11-30 (see below)
- export-time default data on CameraOutline ×4, UniversalAdditionalLightData ×4, CameraForeground ×2,
  InFocusFeature ×1; PlayerSettings
- no reference screenshot of the original yet to compare brightness/colour against

### M3 setup — libraries (2026-11-29)

- Downloaded with approval (into `work/dl_unitask`, `work/dl_dotween`): `UniTask.2.5.11.unitypackage`
  (GitHub Cysharp/UniTask, MIT) and `DOTween_1_3_045.zip` (dotween.demigiant.com, free; the exact
  version the game shipped — `DOTween.Version` = "1.3.045" in the Cpp2IL output).
- UniTask → source in `Assets/Plugins/UniTask` (package guids; asmdefs `UniTask`, `UniTask.Addressables`
  match the original assembly names). DOTween.dll real binary placed over the stub (stub .meta kept);
  modules as source in `Assets/Plugins/DOTween/Modules` + asmdef `DOTween.Modules`.
- DOTween Pro (paid) not used: `Assets/Plugins/DOTweenPro.Scripts` (asmdef `DOTweenPro.Scripts`) is a
  hand-written `ShortcutExtensionsTMPText` with the original signatures (the game calls DOFade/DOColor
  on TMP_Text only; no DOTweenAnimation components in any asset).
- Stubs moved to `Recovery/backups/Plugins`: UniTask, UniTask.Addressables, DOTween.Modules, DOTweenPro,
  DOTweenPro.Scripts, DOTween (as `DOTween.stub.dll`).
- Library usage measured on the Cpp2IL output: Odin = attributes only; ES3 = Save/Load/raw bytes/
  compression/encryption in the save service (→ small hand-written ES3); Steamworks 1 file (→ shim that
  reports "not running"); NiceVibrations 2 files (→ no-op); MoreMountains/Dreamteck/Beardy not called
  by code (MoreMountains only on 2 Resources prefabs); Coffee.UIEffect v4 (UIShiny etc.) 2 files +
  4 assets (later).
- Unity compile: 0 errors, 0 missing scripts.

### M3 — how game code is restored (rules for every session / agent)

Source of truth per method: `Recovery/decompiled/GameScripts.Runtime/<ns>/<Class>.cs` (Cpp2IL → ILSpy,
same folder/file names as `Assets/Scripts/GameScripts.Runtime`). Reading it:

- `Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [... (Il2CppClass<X>)+98]")` = access to a
  static field of X (`+98` = static fields block); `Method not found @...` = an unresolved call (often
  Interlocked.CompareExchange inside event add/remove, or a generic method) — infer from context.
- `.ctor` bodies hold the field initializers the stubs lost; `static X()` holds static initializers.
  Restore both (lesson from SpeedBlur).
- async methods appear as `<Method>d__N` state-machine structs: rewrite as `async UniTask` /
  `async UniTaskVoid` methods and delete the compiler-generated struct from the stub file.
- Lambdas are in `<>c` / `<>c__DisplayClassN_M` nested classes: inline them back as lambdas.
- Unity serialized fields keep names/types exactly (scene data depends on them).

Writing:

- Keep every public/serialized signature; fill bodies; mark `// [recovered]` (straight from Cpp2IL) or
  `// [recovered:inferred]` (Cpp2IL incomplete, reconstructed from names/usage).
- Check with `Recovery/tools/quick_compile.sh` (2 s) after each class; Unity batch compile + probe
  at the end of a batch.

Order (dependency first): Core (Common/Services/States) → small services (Time, Update, Coroutine,
SceneLoader, LoadingCurtain, AssetsProvider, ConfigsProvider, SaveGame + ES3 shim, PlayerProgress,
Currency, Settings, Localization, Audio, Camera, Input) → Levels/LevelsFactory → Players → Tickets,
TicketPiles, TicketScanners (PayOut: no Cpp2IL body, infer), Currency.Common, Upgrades → UI.
Everything else (Endings, StoryNotes, BugReports, Analytics, DebugMenu, ...) is M4.

Scale: ~257k lines of Cpp2IL reference for ~43k lines of stubs; the M3 subset is roughly half.

### M3 wave 1 — 7 parallel restore agents (2026-11-29)

Brief every agent got: `Recovery/M3_AGENT_BRIEF.md`. Pristine stubs: `Recovery/backups/stubs_pre_m3`.
`quick_compile.sh` now takes `QC_OUT=<dir>` and path filters so agents can compile concurrently.

Restored (all classes in scope, none skipped; 2265 `[recovered]` / 189 `[recovered:inferred]` markers):
core-boot (Core.*, Configs, Owners, Time/Update/Coroutine/SceneLoader/LoadingCurtain/AssetsProvider/
ConfigsProvider/SaveGame/PlayerProgress/Currency/Steam/Vibrations/Tutorial services), services
(Settings/Localization/Camera/GraphicsSettings/UI/LevelsFactory/FlyingItems/Effects/PaperDrape/Audio
services, Levels, Cameras), input (InputService + Recognizers), utilities (Utilities.*), players
(Players, Common), tickets (Tickets, TicketTiers, Currency.*, Upgrades), piles (TicketPiles,
TicketScanners.*; `TicketScanner.PayOut` inferred: tier Payout × reel face multiplier per ticket,
IncreaseBalance(total), ShowWin, OnScanPaidOut).

Better reference found by the agents — use it for every inferred spot:
- `Recovery/isil/IsilDump/<Assembly>/<ns path>/<Class>.txt`: Cpp2IL `--output-as isil` (real x86 +
  resolved call names). `Recovery/tools/isil/dis.py <Utilities/Extensions/X> <method>` prints one
  method and annotates float/double constants read from GameAssembly.dll (lost eases, colours,
  defaults come back this way).
- `Recovery/tools/isil/{dis.sh,typeinfo.sh,objdis.sh,rd.py}`: gogotown VTableDump wrappers. ILSpy's
  interface member order is NOT the vtable slot order — map unresolved interface calls through the
  implementing class's vtable, not by position in the ILSpy interface.

Findings: the shipped build is the demo (`GameConfig.IsDemo => true`, DemoSaveFile.es3, demo-end
popup after LevelCompleted). Boot: Bootstrapper.Awake → ServicesProvider.Initialize (30 registrations,
configs first, inject all, ISaveable.Load, gsm.Initialize) → Start: Localization.Initialize, enter
Bootstrap → Initialization (loads Main) → MainMenuLoading/LevelLoading → LevelPreparation → LevelLoop.

Inferred spots most likely to misbehave (check first when playing): PileTicket settle/support tests
and pile refill raycast layers; player click→action dispatch and input bindings; scanner upgrade base
values (Machines 1, Jackpot 0, GoldenReels 1); TicketStack z sign; PriceOperations 0.01 percent;
DOTween eases (mostly lost; ISIL can recover them).

Still stub, needed by wave-1 code: TicketRooms (FallenOutHeight, RiderColliders, Piles), Vaults
(VaultData.IsCodeDealt), TutorialsData, Endings config, CodeTicketDealer, UI.* (UI.GetParent/Initialize,
UIExtensions), Rendering (BrightnessFeature, ContactShadowFeature). ES3 shim not written yet.

### M3 — booting in play mode (2026-11-29)

Play smoke test: `Unity -projectPath ExportedProject -executeMethod RecoveryPlaySmoke.Run` (GUI
editor, not batch). Opens Initial.unity, plays 45 s, writes `Recovery/probe/play.json` (state
transitions via `GameStateMachine.CurrentState`, scenes, camera, counts), `play-log.txt` (every
warning/error/exception with stack) and `play-8s/20s/40s.png`. Run it with a watchdog: a modal dialog
blocks it forever (first run hung 8 h).

- `ProjectSettings.activeInputHandler` 0 → 1 (Input System only; the game never uses legacy
  `UnityEngine.Input`). 0 raised the modal "enable the new input backends?" dialog.
- Addressables rebuilt from the shipped catalog (AssetRipper exports assets, not groups):
  1. `RecoveryAddressables.DumpCatalog` (batch) loads the binary `catalog.bin` through the internal
     `ContentCatalogData.LoadFromFile` / `CreateCustomLocator` → `Recovery/addressables/catalog-dump.json`
     (internalId = original path, address, original GUID, labels).
  2. `Recovery/tools/addressables_rebuild.py ExportedProject --apply` gives the 241 catalog assets
     their ORIGINAL guids (.meta + every `guid:` reference in YAML assets; map in
     `Recovery/addressables/guid-remap.tsv`) so AssetReferences and Localization SharedTableData keys
     resolve, and writes `entries.tsv`. Exported extensions differ (.mp3→.ogg …): matched by stem.
  3. `RecoveryAddressables.RebuildGroups` (batch) → group "Recovered Content" (241 entries, original
     addresses + labels `configs`/`Preload`/`Locale*`), play mode = Use Asset Database.
- `Assets/ComputeShader/PaperDrapeUpload.asset` (export with D3D11/Vulkan bytecode only, so
  `FindKernel` failed on Metal and aborted ServicesProvider.Initialize) replaced by a hand-written
  `PaperDrapeUpload.compute` under the same guid, built from the asset's reflection data
  (CopyStagedSlots, 64×1×1, `_StagedSlots`/`_StagedNodes` → `_Nodes`, `_SlotStride`). Original asset
  kept in `Recovery/backups/compute/`. The other `Assets/ComputeShader/*.asset` are Unity built-ins.
  The reference in `PaperDrapeConfig.asset` had to change `type: 2` → `type: 3` (native asset →
  imported asset), or Unity tries to read the .compute as YAML ("File may be corrupted").
- ES3 shim: `Recovery/tools/es3shim/ES3Shim.cs` + `build.sh` compile a minimal Easy Save 3 into
  `Assets/Plugins/EasySave3.dll` (same name and .meta guid, so the asmdef auto-reference and
  `Resources/es3/ES3Defaults.asset` keep resolving; global class `ES3Defaults` = fileID 1068666334).
  One JSON object per file, key → `{"value": …}` from `JsonUtility` (save data are `[Serializable]`
  with `[field: SerializeField]`, no dictionaries), optional AES (ES3-like: AES-128-CBC, PBKDF2,
  IV in front). Not compatible with real ES3 saves. The stub DLL is in `Recovery/backups/Plugins/`.
  Editor saves: `~/Library/Application Support/<company>/<product>/DemoSaveFile.es3` (plain text).
- `UIElementConfig.Script` = `Type.GetType(script)` (the field holds an assembly-qualified name).
- Result after these (run 6): Initial → InitializationState → Main scene → MainMenuState. MainMenu
  then NREs: `UI.GetParent` is still stub (null), so windows are not parented under the
  DontDestroyOnLoad UI root and die with the Initial scene → wave 2 (UI.* and the rest) started.
- Known: Steamworks is a stub whose `SteamAPI.InitEx` returns 0 = OK, so SteamService thinks Steam
  runs (NRE in Shutdown on quit, achievements call stubs). Real Steamworks.NET (MIT) would fail
  init cleanly without Steam; needs a download approval.
- The smoke screenshots render `Camera.main` only; `play-ui-<t>s.png` (ScreenCapture) has the UI.

Wave 2 (7 agents, same brief): UI.* (Common, Buttons, Popups, Windows.*, ProgressBars, ControlHints,
AttractableParticlesUI, Settings, Upgrades, DebugMenu.*), Vaults, Endings.*, Tutorials, StoryNotes,
Stats, Achievements, PrizeBoards, Croupiers, LuckyGlints, TicketRooms, FloorMaps, Effects, Audio,
Rendering, PaperDrape, Tools, BugReports, CubequadAnalytics(.Client). Interface calls mapped through
vtables, eases/constants from x86; almost no `[recovered:inferred]` left. No file without a
`[recovered` marker still has stub bodies. Coordinator fixes from their cross-checks:
`ScratchSurface.FoilWorldSize` = abs(lossyScale), `PlayerMovement.HorizontalVelocity` = raw field.
Notable original behaviour: achievements are off in the demo; `TicketRoom.PayTicketsFromPiles` can
spin if every open card is awake (not guarded, as original).

- **Post-effect shaders** (were AssetRipper dummies, "invalid pass index"): ContactShadow,
  CameraOutline, InFocus, SpeedBlur, VolumetricGodRays, Brightness, UI/BrightnessPreview,
  UI-Effect-Shiny rewritten from the original D3D11 bytecode (`Recovery/tools/shader_dxbc_dump.py`
  LZ4 + SM4/5 disassembly, `shader_pass_state.py` blend/z/cull/stencil); placeholders in
  `Recovery/backups/Shader/placeholders/`. Shiny needs the real Coffee.UIEffect (DLL still a stub).
- **CJK text tiny/scrambled**: the 23 dynamic TMP font atlases were exported as 1×1 PNGs with
  automatic format + compression; TMP grows them at runtime and writes Alpha8 glyphs into a
  compressed texture. `RecoveryFonts.FixDynamicAtlases` (batch) sets them to SingleChannel Alpha8,
  uncompressed, readable, no mips. Text is correct since.
- Crash-report popup at start = the game's own `Session.running` marker left by killed test runs
  (correct behaviour). The smoke test deletes it and the `*.es3` saves before playing
  (`RECOVERY_SMOKE_KEEP_SAVE=1` keeps saves), clicks NewGameButton at 10 s, runs 75 s, and dumps
  every TMP text (rect, font, first glyph metrics) to `play-texts-20s.txt`.
- **Run 13: core loop reached.** Initialization → MainMenu → (click New Game) → LevelLoading →
  LevelPreparation → LevelLoopState in the Casino, no game exceptions. HUD (0 / 100,000 tickets,
  money, pocket 0/2), first tutorial prompt ("take one from the ticket pile") with its spotlight,
  crosshair and control hints all show. Next: play it by hand (take/scratch/scan/pay out, upgrades,
  save/continue); Steamworks "not running" shim; Coffee.UIEffect.

### M3 — core loop played by a bot (2026-11-29, runs 14–21)

- **Steamworks**: the stub's `SteamAPI.InitEx` returned 0 (= OK), so SteamService "started" Steam and
  threw in Shutdown on quit. `Recovery/tools/steamstub/build.sh` patches the stub DLL in place with
  Mono.Cecil (from the Unity install): `InitEx` → `k_ESteamAPIInitResult_NoSteamClient` + message,
  `Init`/`IsSteamRunning` → false. Log now shows the game's own "Steam is off: …" warning, no quit
  exception. Unpatched stub: `Recovery/backups/Plugins/com.rlabrecque.steamworks.net.stub.dll`.
- **`RecoveryPlayBot`** (Editor, driven from `RecoveryPlaySmoke`, starts 4 s into LevelLoopState):
  plays through the real input path — virtual Input System mouse + keyboard (`QueueStateEvent` in
  `InputSystem.onBeforeUpdate`, settings cloned at runtime so input reaches the Game view without
  focus), aiming with `PlayerLook.TurnToward`. Loop: walk (W) to the nearest pile card, click
  (PickUp), hold the button and scrub the foil, click (Stash), walk to a bought scanner, click
  (Send), wait for `OnTicketPaidOut`. Scrubbing is closed-loop: the target point runs alternating
  row/column rasters in foil space and the mouse delta is the inverse of
  `ScratchTool.MoveCursorByLookInput` (screen move = delta × CursorSensitivity × ToolSpeed ×
  pixelHeight). Logs `[bot]` lines (+ scratch diagnostics) and `play-bot-*.png` shots.
  Smoke test now runs 300 s. Recovery.Editor asmdef references GameScripts.Runtime + Unity.InputSystem.
- Findings on the way: pile cards are frozen (`PileTicket.enabled == false`, GameObject active) — 45 889
  of 46 417 cards; `ScratchSurface` Progress / TexelsPerMeter / ToTexel checked against ISIL (match).
  Foil 0.222 × 0.186 m, mask 512 × 428, coin brush r = 8 mm (18 texels), strength 0.5 → every texel
  needs two passes; stroke ends barely scratch the border, so a rows-only raster stalls at ~83 % (< the
  0.85 threshold); rows + columns reveal in ~36 s at 4 foil widths/s. Whether that matches how long a
  person takes in the original is untested.
- **Run 21: two full loops, no game exceptions.** Take → scratch → reveal (Rare, ×2) → stash → scanner →
  send → payout 50 Bills each; balance 0 → 100, HUD 1 / 100,000, scanner screen shows the tier and ×?
  multiplier. Remaining log noise is the editor's own (QuickSearch index at start, TMP atlas on exit).
- Not covered yet: prize tiers above Rare, code tickets (both covered in runs 32–35 below). The demo
  has one level and one room (LevelsConfig: Casino only), so there are no later rooms to test.

### M3 — upgrade purchase and save / Continue (2026-11-30, runs 22–29)

- **Run 28 (New Game): upgrade bought.** After two Rare payouts (100 Bills) the bot taps Tab, the
  board opens with its guide, 47 nodes, one purchasable: The Key / StrokeWidth rank 1. Holding the
  mouse on its `UpgradeNodePurchaseHold` (> 0.5 s) buys it: 100 → 50 Bills, `GetLevel(2) == 1`,
  tutorial 1 (UpgradeBoard) completed, Tab closes the board, the bot scratches a third ticket.
- **Exit save** (`~/Library/Application Support/DefaultCompany/ExportedProject/DemoSaveFile.es3`,
  plain JSON, ~11 KB): Bills 50, `Upgrades.Levels = [{Id 2, Level 1}]`, PaidTicketCount 2,
  CompletedTutorials [2, 3, 1], pile state. Saves also land from autosave (120 s) and focus loss.
  Copy kept in `Recovery/probe/save-after-run28/`.
- **Run 29 (Continue, `RECOVERY_SMOKE_CONTINUE=1`): state restored.** ContinueButton → LevelLoopState;
  balance 50, upgrade 2 = 1, paid tickets 2, tutorials TakeTicket/SendTicket/UpgradeBoard, player
  position (2.86, 0.08, 8.09) near the scanner, pile 3 cards lighter, third ticket back in hand
  (next click PutAway). The bot only starts from empty hands, so it stopped there (bot limit, not game).
- **Editor play mode under load:** ProjectSettings has `runInBackground: 0` (as the original), so play
  mode froze when the batch editor lost focus (run 25). The smoke test now sets
  `Application.runInBackground = true` at runtime only. With other Unity jobs on the machine the
  editor runs ~2 fps (`maximumDeltaTime` caps a frame at 0.333 s of game time), which broke time-based
  bot logic: the scratch raster now runs on its own clock capped at 0.1 s per frame (reveals in ~39
  s game time again), and key taps (Tab) go on the first frame of a phase. `[pace]` / `[scene]` lines
  in `play-log.txt` show frame rate and scene loads; `RECOVERY_SMOKE_DURATION` overrides the 300 s.
- **Fixed (runs 30–31): run 23 load hang.** Casino objects are injected from a `SceneManager.sceneLoaded`
  handler (`AssetsProvider.InjectAdditiveScene`). `CinemachineBrain.OnSceneLoaded`, subscribed earlier,
  runs the camera pipeline when the scene activates in a frame the brain already updated; the
  not-yet-injected `CameraShakeListener` threw on `config.Gain`, which aborted the delegate chain, so
  injection never ran (→ `TicketRoom.RestoreFromSave` NRE, thousands of follow-ons). Timing-dependent,
  hence once in 30 runs. `CameraShakeListener.PostPipelineStageCallback` now returns while `config` is
  null (`[recovered:fix]`).
- The 0.1 s `ArgumentOutOfRangeException` is Unity's own QuickSearch (`SearchInit.IndexationOnStartup`
  with no `.index` assets), editor-only; the smoke test no longer counts it. Runs 30–31: 0 exceptions.
- Bot: story notes (`HandsClick.PutAway`, movement locked) are put away after 1.5 s with the phase
  clock paused; a held ticket on Continue is carried on with; a full pocket (`CarryCapacity` 2) sends
  it to the scanner. Run 30 (Continue from run 29): note put away, Common ticket scratched. Run 31
  (Continue): 4 tickets sent, Common pays 10 and Rare 50, balance 50 → 120, PaidTicketCount 5; no
  upgrade affordable at 60–110 (the board listed none purchasable). Save backup:
  `Recovery/probe/save-after-run30/`.

### M3 — higher prize tiers, code ticket, demo end (2026-11-30, runs 32–35)

The demo has a single level (Casino) and room; what lies "further on" is the vault code and the demo
end. To reach them without playing 150 tickets by hand:
- `Recovery/tools/patch_save.py --paid N [--bills N] [--show]` edits the play-mode save (backs up every
  `.es3` to `Recovery/probe/save-before-patch-<time>/` first). Jumping the paid count makes the game's
  own `TicketRoom.CheckEveryTicketIsAccountedFor` log "The piles gave out … were paid." on each save —
  expected for a patched save.
- `RECOVERY_BOT_FORCE_TIERS=Epic,Legendary`: the bot calls `PlayerHands.ForceNextTicketTier` (public,
  no callers in the game — a dev hook) before each pickup, in order.
- Bot `ToCodeStand` phase: with a code ticket stacked, walk to the nearest free `CodeStandSlot` and
  click it (`HandsClick.Place`). All walking phases now sidestep (A/D, 1.5 s, side flips every third
  block) when the player stalls for 1.5 s, and log the position every 5 s.
- The smoke test shoots `play-level-completed.png` / `play-ui-level-completed.png` and dumps
  `play-texts-completed.txt` 8 s (editor clock) after `LevelCompletedState`; game time stops there.

Results:
- **Run 32** (paid 100, forced Epic, Legendary): Epic and Legendary revealed (36 s / 38 s scratch).
  The scanner payout of a pocketed Common took paid to 101 = fragment 0's `HandOutScan`, so the next
  take (the Legendary) came out as the code ticket (`code=True`); vault fragment 0 (Goat, "01")
  handed out and found. The bot then stopped 8.9 m short of the stand (no sidestep yet).
- **Run 33** (Continue, paid patched to 149): code ticket placed in CodeStand Slot 4 in 7 s; a Common
  scratched and sent, Common payout 10 → paid 150 → `DemoEndDetector` → `LevelCompletedState`, game
  time frozen; save written (paid 150).
- **Run 34** (Continue on the paid-150 save): main menu shows New Game / Settings / Quit only —
  `ContinueButtonAvailability` hides Continue once the demo is cleared.
- **Run 35** (paid patched to 149): the Epic left in the scanner queue paid **250** (140 → 390),
  paid 150 → `DemoEndPopup` fully rendered: title, "150 cleared, 99,850 to go", full-version list
  (endings, croupier robot, three better scrapers, 33 more upgrades), wishlist / feedback / main menu /
  quit. 0 exceptions; the 5 errors are the patched-save ledger check above.
- Prize table seen on the HUD tally: Common 10, Rare 50, Epic 250, Legendary 2500 (Legendary payout
  itself not sent through a scanner yet — it was the code ticket and went to the stand).
- Save restored afterwards to the unpatched run 31 state (paid 5, Bills 120); the run 32/33/35 saves
  are in `Recovery/probe/save-after-run32/`, `save-after-run33/`, `save-after-run35/`.

### M3 — vault keypad and Legendary payout (2026-11-30, runs 36–38)

- Run 36 wasted: the editor window lost focus, so `PauseOnFocusLoss` (original behaviour) opened the
  pause popup as the level loop started and `Time.time` stood still for 900 s. The smoke now disables
  every `PauseOnFocusLoss` component each editor update (harness only, game code untouched).
- New bot steps (`RECOVERY_BOT_KEYPAD=1`): with a fragment found and the vault shut, walk to the
  `VaultKeypad`, type a wrong code (first digit +1) + Enter, then `vault.Code` + Enter, aiming at each
  `VaultKeypadKey` collider and clicking on `HandsClick.PressKey`.
- Run 37: the keypad sits at the end of the corridor (z ≈ 37.8) behind a ticket pile; the walk stopped
  21 m short. The second forced Legendary also got stuck behind a pile on the way to the scanner.
  Added `TeleportNear` to the bot: after 4 (keypad) / 6 (scanner) blocked sidesteps it drops the player
  on a clear floor spot (capsule check) that has line of sight to the target, and logs it as harness.
- Run 38 (from `save-after-run32`: paid 101, fragment 0 found; forced Legendary, Legendary):
  - Code ticket placed in Slot 4; teleported to 1.6 m from the keypad (`active=True`).
  - Wrong code `64713401` + Enter: display red, state `Waiting`, verdict hold running, vault shut.
  - Right code `54713401` (fragments in CodePosition order: Wolf 54, BlackCat 71, Fox 34, Goat 01) +
    Enter: display green, state `Opened`, `vault open=True`, `VaultDoor.IsOpen=True`.
  - `Ending` stays `None`: the demo's `EndingsConfig.asset` has an empty list (only `Endings/DemoEnd`
    ships), so `EndingsData.Draw` returns `None`. Matches the original data, not a bug.
  - Legendary sent through the scanner: **Bills +2500** (×1 face).
  - The Epic left in the pocket from run 32 paid **750**: the scanner reel landed on a ×3 face
    (`TicketScannerConfig.RollFaceIndex`), so tier values are base prizes before the reel multiplier.
  - 0 exceptions; the 8 errors are the patched-save ledger check.
- Still untested: the vault door swing on camera (the shot faced the keypad), what lies behind the
  vault in the demo, and walking to the keypad legitimately (needs the corridor pile cleared).
- Save restored to the unpatched paid-5 state; run 37/38 saves in `Recovery/probe/save-after-run37/`,
  `save-after-run38/`.

### M4 — settings, audio, Mac build, performance (2026-11-30, runs 39–40, player runs 1–4)

- `AttractAnimation` + `AttractAnimationPunchScale` restored (DOTween punch on the ticket / HUD
  counters, `SetLink` and the punch vector `[recovered:inferred]`); the 7 other subclasses are unused.
- `RecoverySettingsProbe` (`RECOVERY_SMOKE_SETTINGS=1`, run 40; run 39 lost to 2 probe compile errors):
  - Menu audio: `Behind_Closed_Doors_loop` on the Music group; level: gameplay music, hall ambience,
    pen and scanner effects (5 playing, 3D effects, mixer groups at 0 dB).
  - Settings popup opens from `SettingsMenuButton` (42 rows). Language row StepRight: 简体中文 →
    繁體中文, locale `zh-Hant`, texts follow (動態模糊, 遊戲設定 …) and back to `zh-Hans`.
  - Master volume StepLeft ×3: 1.00 → 0.85, mixer `MasterVolume` 0 → -1.4 dB, back to 0 dB.
    HeadBob toggles off and on. Closing writes `ComputerSettings.es3`.
- Fixed `AnalyticsIdLabel` NRE (`[recovered:fix]`: the IL null-checks the service and the id;
  Analytics is not restored, `PlayerId` is null).
- Mac build: `RecoveryBuild.BuildMac` (batch) → `Build/Mac/100000Tickets.app`, Mono, ARM64, 432 MB.
  Addressables content build 6.4 min, player 1 min; `RECOVERY_BUILD_SKIP_AA=1` reuses the content
  for script-only changes (20 s). The one build "error" is TMP's editor font callback, not the player.
- Fixed in `GraphicsSettingsService` (`[recovered:fix]`): choice settings store the choice index, so
  `FrameRateCap`, `ScreenMode`, `Shadows`, `Textures`, `AntiAliasing` now read `GetChoiceValue`.
  Before, the default FPS cap choice 2 set `targetFrameRate = 2` (player ran at 2 FPS), ScreenMode
  index 0 meant exclusive fullscreen, and Shadows picked pipeline asset 4 instead of 5. Only shows
  in a player (the editor skips `ApplyDisplay`, and the editor frame loop ignores the cap).
- `Assets/Recovery/Runtime/RecoveryPerfProbe.cs` (harness, own asmdef, inactive without
  `-recoveryPerf`): turns on `runInBackground` and disables `PauseOnFocusLoss` (player run 1 sat
  paused behind other windows), measures the menu 15 s, clicks Continue, measures the level 60 s from
  the spawn view, writes JSON and quits.
  `open -n Build/Mac/100000Tickets.app --args -recoveryPerf -recoveryPerfOut <json> -logFile <log> -screen-fullscreen 0 -screen-width 1920 -screen-height 1080`
- Player run 4 (Mac mini M4, 1920×1080 windowed, Ultra, cap 120, no vSync), 0 errors in the log:
  boot → menu 5.5 s, Continue → level loop 3.3 s;
  menu 119.9 FPS (p99 8.4 ms); level 59.1 FPS (p50 16.7, p95 17.0, p99 25.5, max 33 ms, no frame
  over 50 ms, no GC during the window); 837 MB allocated, 1.46 GB reserved, Mono heap 51 MB.
  The level p50 sits on 2× the 120 cap interval, so a frame costs 8.3–16.7 ms.
- The player encrypts its saves (`SaveEncryption`: AES in builds, plain in the editor, each rewrites
  the other's), so `patch_save.py` can't read a save the player wrote last. Saves restored after
  every run; one player-written copy kept in `Recovery/probe/player-written-save/`.
- Not done in M4: endings (the demo has none, see run 38), ~~Windows build~~ (→ done 2026-12-01, see
  below), gamepad input, a real play session in the built player.

### After M4 — UIShiny (Coffee.UIEffect) hand-written (2026-11-30, run 41)

- The game uses one component of Coffee.UIEffect: `UIShiny` (16 on MainMenu, PausePopup, DemoQuitPopup,
  DemoEndPopup — the wishlist button layers), swept by `UIShineSweep`. The DLL was still an AssetRipper
  stub, so the sweep tween ran but nothing was drawn.
- `Assets/Plugins/Coffee.UIEffect/` (asmdef `Coffee.UIEffect`, namespace `Coffee.UIExtensions`): UIShiny,
  UIEffectBase, BaseMeshEffect, ParameterTexture, EffectPlayer, EffectArea, Matrix2x3, Packer, written
  from the original ISIL (`Recovery/isil/IsilDump/Coffee.UIEffect`, = UIEffect v3.0.x, MIT, mob-sakai);
  nothing downloaded. Only what UIShiny needs; the library's other effects are unused by the game.
  Parameters go to a shared 2×128 RGBA32 `_ParamTex` (row per instance: location, width, softness,
  brightness, gloss), uv0 packs (uv) and (band position, row) at 12 bits — matches the shader rewritten
  in M3 from the original bytecode.
- Stub moved to `Recovery/backups/Plugins/Coffee.UIEffect.stub.dll`; the 16 references in the 4 prefabs
  remapped `(98a82bd4…, 856272105)` → `(UIShiny.cs 625bef81…, 11500000)` (originals in
  `Recovery/backups/uieffect-pre-m5/`); `GameScripts.Runtime` and `Recovery.Editor` reference the asmdef.
- `RecoveryShinyProbe` (`RECOVERY_SMOKE_SHINY=1`), run 41: 4 active UIShiny on the main menu wishlist
  button with `UI-Effect-Shiny`, `_ParamTex` 2×128, rows 125–128, width 0.22 / softness 0.9 /
  brightness 0.85 / rotation 120 from UIShineSweep; band runs 0 → 1 in 1.4 s every 3 s.
  `play-shiny-rest.png` vs `play-shiny-mid.png`: a diagonal light band crosses the button. 0 exceptions,
  0 errors. Save restored (`save-before-run41`).
- Mac build rebuilt (Addressables incremental 42 s, player 18 s). Player run 5: 0 errors in the log,
  menu 119.7 FPS, level 57.7 FPS, boot → menu 4.5 s. Save restored again (the player had encrypted it).
  (Superseded: that level figure, and M4's, were measured with no level geometry drawn — see below.)

### After M4 — built player drew no level geometry (GPU Resident Drawer / BRG variants) (2026-11-30, runs 6–9)

- Found by looking at the built player in a level: only skybox, fog and HUD; the room and the ticket pile
  were missing. The editor was fine. Every player FPS figure before run 9 measured an empty view.
- Cause: the URP assets use the GPU Resident Drawer (`InstancedDrawing`), which needs the
  `DOTS_INSTANCING_ON` variants. `GraphicsSettings.asset` had `m_BrgStripping: 0`
  (`KeepIfEntitiesGraphics`), so the build stripped them. The editor's warning about
  "BatchRendererGroup Variants" had been filed as known noise.
- Fix: `m_BrgStripping: 2` (`KeepAll`; enum is KeepIfEntitiesGraphics=0, StripAll=1, KeepAll=2 —
  1 also silences the warning but strips everything). Original in `Recovery/backups/brg-fix/`.
  The Addressables build cache does not notice this setting: delete `Library/BuildCache` before
  rebuilding, or the shader bundle is reused unchanged.
- Checks: `RecoveryShaderVariantLog` (`RECOVERY_LOG_VARIANTS=1` at build) logs DOTS variant counts per
  pass — URP/Lit ForwardLit vertex 0 → 18 of 36 after the fix; `RecoveryShaderVariantLog.Report`
  prints the editor's BRG mode. A/B in the player: `-recoveryNoGRD` drew the room (23 FPS),
  `-recoveryNoGPUOcclusion` did not.
- Player run 9 (Mac mini M4, 1600×900 windowed, Ultra, GRD + GPU occlusion on), 0 errors: room and pile
  drawn (`Recovery/probe/perf-player9-level.png`), menu 119.3 FPS, level 57.7 FPS (p50 16.7, p95 25.0,
  p99 26.0 ms). Clean Addressables build 204 s, player 433.6 MB.
- Harness additions: `-recoveryWindowed` (dev-only, in `GraphicsSettingsService.SetResolution`, marked
  `[recovered:dev]`) keeps the player in a 1600×900 window, since the game's own ScreenMode setting
  otherwise puts it in a fullscreen Space; `RecoveryPerfProbe` now saves `<out>-level.png` and logs the
  camera, renderer counts and shaders at the level spawn view.
- Hand-played session (computer-use, synthetic mouse/keyboard, `player4.log` 0 errors): main menu →
  Continue → room and pile drawn; W walks to the pile, mouse look works, the 拿起 prompt shows and a click
  takes a ticket; pause menu, settings (Controls tab, scratch mode Hold → Toggle), upgrade board (Tab) with
  hover tooltip all render. Scratching: in Hold mode the tool did not follow synthetic moves (they arrive
  as mouse-moved, not dragged, while the button is down); in Toggle mode it moved and revealed symbols, so
  the scratch path works — the Hold-mode feel still needs a real mouse. Save and settings restored.

### ProBuilder vertex-colour shader (2026-11-30)

- `ProBuilder6/Standard Vertex Color` was the last dummy game shader. Only user:
  `Assets/Resources/materials/ProBuilderDefault.mat` (GridBox texture). No scene, prefab or bundle uses it
  (no `ProBuilderMesh` in the original's bundles; the player probe's shader list confirms) — it ships
  because the original included the ProBuilder runtime (`Unity.ProBuilder*.dll`) and its Resources.
- Rebuilt in place (same guid, original Properties): `Assets/Shader/ProBuilder6_Standard Vertex Color.shader`
  + `Assets/Shaders/Recovered/ProBuilderVertexColor.hlsl` (adapted copy of URP `LitForwardPass` carrying
  `COLOR`). Base colour = `_MainTex * _Color * vertex colour`, metallic 0, smoothness 0.5 (Shader Graph Lit
  defaults — guessed). ShadowCaster / DepthOnly / DepthNormals reuse URP's pass files (`_BaseMap_ST`
  aliased to `_MainTex_ST`). SRP Batcher + DOTS instancing ready. Dummy backed up in
  `Recovery/backups/probuilder-vc/`.
- Check: `RecoveryProBuilderProbe.Run` (editor, throwaway scene, one colour per cube face) →
  `Recovery/probe/probuilder-vertexcolor.png`: face colours, grid texture, cast and received shadows
  correct; 4 passes, 0 errors. Mac build (`build-mac14.log`, AA reused) compiles all variants without
  errors; player run 10 (`player-run10.log`) 0 errors. Save restored.

### Windows build (2026-12-01)

- Module: Windows Build Support (Mono) for 6000.6.9f1 installed with the Unity CLI
  (`unity install-modules --editor-version 6000.6.9f1 -m windows-mono --no-cm`, 379 MB download, 969 MB in
  `PlaybackEngines/WindowsStandaloneSupport`; log `Recovery/install-windows-mono.log`). The Hub's own
  `--headless` commands are gone in this Hub version.
- `RecoveryBuild` now has `BuildWindows` next to `BuildMac` (shared `Build(target, out, report)`; switches the
  active target if the editor was not opened on it). Run with `-buildTarget Win64` / `-buildTarget OSXUniversal`
  so the editor opens on the right platform. Addressables content is per platform
  (`Library/com.unity.addressables/aa/Windows` vs `.../OSX`), so the first Windows build must not use
  `RECOVERY_BUILD_SKIP_AA`. Old script: `Recovery/backups/RecoveryBuild.cs.before-windows`.
- Output `Build/Windows/100000Tickets.exe` (x86-64, Mono, D3D12 folder included), 458.7 MB; report
  `Recovery/probe/build-windows.json`, log `Recovery/build-win1.log` (AA 413 s, player 108 s, 0 shader
  errors, only the known TMP `m_AtlasTextures` error). Managed DLLs match the Mac build (plus the
  Windows-only AMD/NVIDIA modules). `100000Tickets_BackUpThisFolder_ButDontShipItWithYourGame` is Burst
  debug info — leave it out when copying the game.
- Mono, not IL2CPP like the original: IL2CPP for Windows needs a Windows host. Not run — the .exe cannot be
  started on this Mac; needs a try on a Windows PC.
- Project switched back to Mac: `build-mac15.log` (AA reused, 433.8 MB, same as before), player run 11
  (`player-run11.log`, perf-player11.json): boot 3.4 s, menu→level 3.1 s, GRD on, 0 errors. Save restored.

Headless checks follow gogotown: an Editor `RecoveryProbe` with batch methods that writes a
JSON report (compile errors, missing scripts, scene stats, screenshot).
