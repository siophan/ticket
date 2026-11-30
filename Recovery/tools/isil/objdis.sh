#!/bin/zsh
# usage: objdis.sh "Namespace.Type::Method" [out]
T=/Users/ezreal/Documents/game/gogotown_project/Recovery/tools
G="/Users/ezreal/Documents/ai/100,000 Tickets Demo"
GA="$G/GameAssembly.dll"; MD="$G/100,000 Tickets_Data/il2cpp_data/Metadata/global-metadata.dat"; UV=6000.6.8f1
V=($T/dotnet/dotnet $T/VTableDump/bin/out/VTableDump.dll)
tmp=$(mktemp); out=${2:-/dev/stdout}
$V range "$GA" "$MD" $UV "$1" 2>/dev/null | grep "^0x" | while read s e n; do
  echo "=== $n @ $s" >> $tmp
  objdump -d --no-show-raw-insn --start-address=$s --stop-address=$e "$GA" | tail -n +7 >> $tmp
done
$V objdump "$GA" "$MD" $UV $tmp $out 2>/dev/null
rm -f $tmp
