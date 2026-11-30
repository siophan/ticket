#!/bin/zsh
# Builds the ES3 shim (ES3Shim.cs) into ExportedProject/Assets/Plugins/EasySave3.dll.
# The DLL keeps its .meta (guid 35ff8fbe455db8175e9bdae21c2dab5f), so references stay valid.
# The original stub DLL is kept in Recovery/backups/Plugins/EasySave3.stub.dll.
# References: the engine/BCL ones from the last Unity compile of GameScripts.Runtime.
here=$(cd "$(dirname $0)" && pwd)
cd "$here/../../../ExportedProject" || exit 2
RSP=$(ls -t Library/Bee/artifacts/*/GameScripts.Runtime.rsp 2>/dev/null | head -1)
[[ -z $RSP ]] && { echo "no GameScripts.Runtime.rsp yet: run one Unity compile first"; exit 2; }
OUT=${TMPDIR:-/tmp}/es3shim; mkdir -p $OUT
DN=/Applications/Unity/Hub/Editor/6000.6.9f1/Unity.app/Contents/Resources/Scripting/DotNetSdk
{ echo "-target:library"; echo "-nostdlib+"; echo "-langversion:9.0"; echo "-optimize+"; echo "-nowarn:1701,1702"
  grep -E '^-r:"/Applications/' $RSP
  echo "-out:\"$OUT/EasySave3.dll\""
  echo "\"$here/ES3Shim.cs\""; } > $OUT/es3.rsp
$DN/dotnet $DN/sdk/8.0.318/Roslyn/bincore/csc.dll /noconfig @$OUT/es3.rsp || exit 1
[[ -f ../Recovery/backups/Plugins/EasySave3.stub.dll ]] || cp Assets/Plugins/EasySave3.dll ../Recovery/backups/Plugins/EasySave3.stub.dll
cp $OUT/EasySave3.dll Assets/Plugins/EasySave3.dll
echo "EasySave3.dll shim installed"
