#!/bin/zsh
T=/Users/ezreal/Documents/game/gogotown_project/Recovery/tools
G="/Users/ezreal/Documents/ai/100,000 Tickets Demo"
GA="$G/GameAssembly.dll"; MD="$G/100,000 Tickets_Data/il2cpp_data/Metadata/global-metadata.dat"; UV=6000.6.8f1
TMP=$(mktemp -d)
for t in "$@"; do echo "Type: $t"; done > $TMP/q.txt
$T/dotnet/dotnet $T/VTableDump/bin/out/VTableDump.dll annotate "$GA" "$MD" $UV $TMP $TMP/q.txt >/dev/null
grep -v "  FIELD .*\(Object\|MonoBehaviour\|Component\|Behaviour\)\.\(m_CachedPtr\|kInstanceID\|OffsetOf\|objectIsNull\|cloneDestroyed\|m_CancellationTokenSource\)" $TMP/q.txt
rm -rf $TMP
