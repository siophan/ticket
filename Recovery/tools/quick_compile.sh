#!/bin/zsh
# Fast compile check of GameScripts.Runtime without Unity (seconds instead of minutes).
# Reuses the .rsp Unity wrote on its last compile and regenerates the source list, so new/removed
# files are picked up. Needs one Unity compile first (to create the rsp and package assemblies).
#
# usage: Recovery/tools/quick_compile.sh [-v] [path-substring ...]
#        prints unique errors (and the count); exit 0 = whole assembly clean
#        -v  also print warnings count
#        path-substring: only show errors in files whose path contains one of them (parallel agents
#        filter to their own namespaces); the total over the whole assembly is still printed
#        QC_OUT=<dir> env: private output dir, so several runs can go at once
cd "$(dirname $0)/../../ExportedProject" || exit 2
RSP=$(ls -t Library/Bee/artifacts/*/GameScripts.Runtime.rsp 2>/dev/null | head -1)
[[ -z $RSP ]] && { echo "no GameScripts.Runtime.rsp yet: run one Unity batch compile first"; exit 2; }
VERBOSE=0; [[ $1 == -v ]] && { VERBOSE=1; shift; }
OUT=${QC_OUT:-${TMPDIR:-/tmp}/tickets-quick}; mkdir -p $OUT
DN=/Applications/Unity/Hub/Editor/6000.6.9f1/Unity.app/Contents/Resources/Scripting/DotNetSdk
{ grep -vE '^"Assets/|^-out:|^-refout:|^-generatedfilesout|^-errorlog' $RSP
  echo "-out:\"$OUT/GameScripts.Runtime.dll\""
  find Assets/Scripts/GameScripts.Runtime -name '*.cs' | sed 's/.*/"&"/'; } > $OUT/q.rsp
$DN/dotnet $DN/sdk/8.0.318/Roslyn/bincore/csc.dll /noconfig @$OUT/q.rsp > $OUT/out.txt 2>&1
rc=$?
grep -E 'error CS' $OUT/out.txt | sed -E 's|^.*/ExportedProject/||' | sort -u > $OUT/errors.txt
if (( $# )); then
  grep -F "${@/#/-e}" $OUT/errors.txt
  echo "errors in filter: $(grep -cF "${@/#/-e}" $OUT/errors.txt)  (whole assembly: $(wc -l < $OUT/errors.txt | tr -d ' '))"
else
  cat $OUT/errors.txt
  echo "errors: $(wc -l < $OUT/errors.txt | tr -d ' ')"
fi
(( VERBOSE )) && echo "warnings: $(grep -c 'warning CS' $OUT/out.txt)"
exit $rc
