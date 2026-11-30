# M3 restore — brief for every restore agent

Project: `/Users/ezreal/Documents/game/tickets_project` (Unity 6000.6.9f1, URP; Windows IL2CPP game
"100,000 Tickets" being rebuilt for local study). Game code = assembly `GameScripts.Runtime`,
source in `ExportedProject/Assets/Scripts/GameScripts.Runtime/<Namespace>/<Class>.cs`.
These files are **stubs**: correct signatures and serialized fields, empty bodies (return default).
Your job: fill in real behaviour for the namespaces you were given.

## Reference

`Recovery/decompiled/GameScripts.Runtime/<Namespace>/<Class>.cs` (same folder/file names) is
Cpp2IL → ILSpy output of the real game. It is NOT compilable; read it and rewrite by hand:

- `Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [... (Il2CppClass<X>)+98]")` = read of a
  static field of X (`+98` = static fields block). `Method not found @...` = an unresolved call
  (often Interlocked.CompareExchange in event add/remove, a generic method, or a delegate Invoke) —
  infer it from context, names and the surrounding code.
- `.ctor` bodies hold the field initializers the stubs lost; `static X()` holds static initializers.
  Restore both (missing initial values were already a real bug once).
- `<Method>d__N` structs/classes = async state machines: rewrite the method as `async UniTask` /
  `async UniTaskVoid` (or `IEnumerator` coroutine if it was an iterator `<Method>d__N : IEnumerator`),
  reading `MoveNext()` for the logic, and delete the compiler-generated nested type from the stub.
- `<>c` / `<>c__DisplayClassN_M` nested classes hold lambdas: inline them back as lambdas and delete
  the nested type. `__BackingField` fields = auto properties.
- `List<T>` / `Dictionary` internals are often inlined (`_items`, `_size`, `_version`): turn them back
  into normal collection calls. Raw pointer arithmetic on arrays = indexing.
- Generic methods may be missing or shown only for one instantiation; write the generic version.
- If a method body is absent/garbage, reconstruct from names, callers and data, and mark it inferred.

Libraries available (real): UniTask 2.5.11 (`Cysharp.Threading.Tasks`), DOTween 1.3.045 +
Modules (`DG.Tweening`), DOTween Pro TMP shortcuts (`DOFade`/`DOColor` on TMP_Text, hand-written),
Unity packages (InputSystem, Cinemachine 3, Addressables, Localization, TMP, URP). Stub-only
(compile, but do nothing / return default): Odin (attributes only — fine), EasySave3 `ES3`
(save service: write the calls as the original does; a real ES3 shim comes later), Steamworks
(returns false = not running — fine), NiceVibrations (no-op — fine), Coffee.UIEffect, MoreMountains,
Dreamteck. Do not add packages or download anything.

## Rules

1. Edit only files in your assigned namespace folders. You may add new `.cs` files there (Unity
   creates the .meta; do not write .meta files). Never edit other namespaces, asmdefs, Plugins,
   scenes, prefabs or assets. If another namespace needs a change, report it instead.
2. Keep every public/protected signature, type name, namespace, and every serialized field (name,
   type, attributes) exactly — scenes and prefabs depend on them. Private members may change.
   Removing compiler-generated nested types (`<>c`, `<M>d__N`, DisplayClass) is expected.
3. Mark restored code: `// [recovered]` (faithful to Cpp2IL) or `// [recovered:inferred]` (reconstructed;
   add a few words on why) — one marker per method is enough, at the method.
4. Calls into other namespaces: call them exactly as the original does, even if that other code is
   still a stub (another agent is restoring it at the same time). Do not work around missing behaviour.
5. Compile check, often (≈2 s, whole assembly with plain csc, no Unity):
   `QC_OUT=<your private dir> /Users/ezreal/Documents/game/tickets_project/Recovery/tools/quick_compile.sh <YourNamespace> [<More>...]`
   It shows errors only for paths containing your namespace strings, plus the whole-assembly total.
   Other agents edit other namespaces at the same time, so errors outside your filter are not yours —
   ignore them. Your filtered count must be 0 when you finish. Use a QC_OUT dir unique to you, e.g.
   `/private/tmp/claude-501/qc-<agentname>`.
6. Do NOT launch Unity (one project lock; the coordinator runs the Unity compile and probe).
7. Do not edit `Recovery/`, `REBUILD_PLAN.md`, `RECOVERY_NOTES.md` or the original game folder.
   Pristine stubs are in `Recovery/backups/stubs_pre_m3` if you need to compare.
8. Work through every class in your scope. Small classes first is fine; for very large Cpp2IL files,
   read them in parts. Prefer faithful over clever; no new features, no refactors.

## Report (your final message, plain text, English, under ~400 words)

- Classes done / partly done / skipped, per namespace.
- Every `[recovered:inferred]` spot that matters for gameplay (one line each).
- Cross-namespace issues: calls you needed that look wrong or missing in another namespace's stub,
  signatures you think are wrong.
- Final filtered `quick_compile.sh` result line.
