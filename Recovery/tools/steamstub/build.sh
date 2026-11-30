#!/bin/zsh
# Builds SteamStubPatch (Mono.Cecil from the Unity install) and patches
# ExportedProject/Assets/Plugins/com.rlabrecque.steamworks.net.dll in place (same .meta / guid).
# The unpatched stub is kept in Recovery/backups/Plugins/com.rlabrecque.steamworks.net.stub.dll.
here=$(cd "$(dirname $0)" && pwd)
U=/Applications/Unity/Hub/Editor/6000.6.9f1/Unity.app/Contents
DN=$U/Resources/Scripting/DotNetSdk
REF=$DN/packs/Microsoft.NETCore.App.Ref/8.0.21/ref/net8.0
CECIL=$U/Resources/BuildPipeline/Compilation/ApiUpdater/Mono.Cecil.dll
OUT=${TMPDIR:-/tmp}/steamstub; mkdir -p $OUT
$DN/dotnet $DN/sdk/8.0.318/Roslyn/bincore/csc.dll /noconfig -nologo -target:exe -nostdlib+ -langversion:latest \
  $(for f in $REF/*.dll; do echo -n "-r:$f "; done) -r:$CECIL -out:$OUT/SteamStubPatch.dll $here/SteamStubPatch.cs || exit 1
cp $CECIL $OUT/
cat > $OUT/SteamStubPatch.runtimeconfig.json <<J
{ "runtimeOptions": { "tfm": "net8.0", "rollForward": "Major", "framework": { "name": "Microsoft.NETCore.App", "version": "8.0.0" } } }
J
P=$here/../../../ExportedProject/Assets/Plugins/com.rlabrecque.steamworks.net.dll
B=$here/../../backups/Plugins/com.rlabrecque.steamworks.net.stub.dll
mkdir -p $(dirname $B); [[ -f $B ]] || cp $P $B
$DN/dotnet $OUT/SteamStubPatch.dll $B $OUT/patched.dll && cp $OUT/patched.dll $P
