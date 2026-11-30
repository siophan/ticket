#!/bin/sh
# Files over GitHub's 100 MB limit are kept zipped in LargeFiles/ and git-ignored in their real place.
#   ./large_files.sh unpack   after clone / pull: restore them (run before opening the project in Unity)
#   ./large_files.sh pack     after editing one of them: refresh the zip, then commit LargeFiles/
set -e
cd "$(dirname "$0")"

# real path inside the repo
FILES="ExportedProject/Assets/GameAssets/Levels/Casino/Casino.unity"

case "$1" in
  unpack)
    for f in $FILES; do
      unzip -o -q "LargeFiles/$(basename "$f").zip" -d "$(dirname "$f")"
      echo "unpacked $f"
    done ;;
  pack)
    for f in $FILES; do
      z="$PWD/LargeFiles/$(basename "$f").zip"
      rm -f "$z"
      (cd "$(dirname "$f")" && zip -9 -X -q "$z" "$(basename "$f")")
      echo "packed $f -> LargeFiles/$(basename "$f").zip"
    done ;;
  *)
    echo "usage: $0 unpack|pack" >&2; exit 1 ;;
esac
