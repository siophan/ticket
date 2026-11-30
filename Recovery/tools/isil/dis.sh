#!/bin/zsh
mkdir -p /private/tmp/claude-501/qc-core-boot/d
/private/tmp/claude-501/qc-core-boot/objdis.sh "$1" /private/tmp/claude-501/qc-core-boot/d/$2.raw >/dev/null
python3 /private/tmp/claude-501/qc-core-boot/filt.py /private/tmp/claude-501/qc-core-boot/d/$2.raw > /private/tmp/claude-501/qc-core-boot/d/$2.txt
wc -l /private/tmp/claude-501/qc-core-boot/d/$2.txt
