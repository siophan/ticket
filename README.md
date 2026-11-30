# 100,000 Tickets — rebuilt Unity project (personal study)

Unity 6000.6.9f1 URP project rebuilt from the compiled Windows IL2CPP demo of "100,000 Tickets".

## After cloning

```sh
./large_files.sh unpack
```

`Casino.unity` (211 MB, the only level) is over GitHub's 100 MB file limit, so it is stored as
`LargeFiles/Casino.unity.zip` and git-ignored in its real place. Unpack it before opening the project,
then open `ExportedProject` in Unity Hub with 6000.6.9f1. After editing the scene, run
`./large_files.sh pack` and commit `LargeFiles/`.

## Layout

- `ExportedProject/` — the Unity project (game code in `Assets/Scripts/GameScripts.Runtime/`,
  build / probe tools in `Assets/Editor/Recovery/`, rewritten shaders in `Assets/Shaders/Recovered/`)
- `REBUILD_PLAN.md` — progress log: what was restored, how, and how it was checked
- `RECOVERY_NOTES.md` — decompile / export steps
- `Recovery/` — helper scripts, backups of replaced files, probe reports and screenshots, decompiled reference code
- `AuxiliaryFiles/` — AssetRipper side output

## Builds

```sh
Unity -batchmode -quit -projectPath ExportedProject -buildTarget OSXUniversal -executeMethod RecoveryBuild.BuildMac -logFile build-mac.log
Unity -batchmode -quit -projectPath ExportedProject -buildTarget Win64 -executeMethod RecoveryBuild.BuildWindows -logFile build-win.log
```

Output goes to `Build/` (not in git). The Windows build needs the "Windows Build Support (Mono)" module.
