#!/usr/bin/env python3
"""Prepare the Addressables rebuild from the shipped catalog dump.

Input: Recovery/addressables/catalog-dump.json (RecoveryAddressables.DumpCatalog: one record per
addressable asset; internalId = original project path, primaryKey = address, keys = address +
original asset GUID + labels).

1. Resolve each internalId to the exported file (same path, or same stem with the extension
   AssetRipper chose, e.g. .mp3 -> .ogg, .inputactions -> .asset).
2. Give each such asset its ORIGINAL guid (the catalog's GUID key) in its .meta, and rewrite every
   `guid: <exported>` reference in the project's text assets to it. AssetReference fields
   (m_AssetGUID) and Localization's SharedTableData keys in scenes/prefabs/configs hold the original
   guids, so only this makes them resolve.
3. Write Recovery/addressables/entries.tsv (exportedPath, address, labels) for
   RecoveryAddressables.RebuildGroups.

usage: addressables_rebuild.py <ExportedProject> [--apply]
"""
import glob, json, os, re, sys

proj = os.path.abspath(sys.argv[1])
apply = "--apply" in sys.argv
rec_dir = os.path.normpath(os.path.join(proj, "..", "Recovery", "addressables"))
dump = json.load(open(os.path.join(rec_dir, "catalog-dump.json"), encoding="utf-8"))
HEX = re.compile(r"^[0-9a-f]{32}$")
GUID = re.compile(r"(guid: )([0-9a-f]{32})")


def resolve(internal_id):
    p = os.path.join(proj, internal_id)
    if os.path.exists(p):
        return internal_id
    c = [x for x in glob.glob(glob.escape(os.path.splitext(p)[0]) + ".*") if not x.endswith(".meta")]
    return os.path.relpath(c[0], proj) if len(c) == 1 else None


remap, rows, problems = {}, [], []
for r in dump:
    path = resolve(r["internalId"])
    origs = [k for k in r["keys"] if HEX.match(k)]
    if not path or len(origs) != 1:
        problems.append((r["internalId"], path, origs))
        continue
    orig = origs[0]
    meta = os.path.join(proj, path + ".meta")
    exp = GUID.search(open(meta, encoding="utf-8").read()).group(2)
    if exp != orig:
        if exp in remap and remap[exp] != orig:
            problems.append((r["internalId"], "exported guid shared by two catalog entries", exp))
            continue
        remap[exp] = orig
    labels = [k for k in r["keys"] if k != r["primaryKey"] and not HEX.match(k)]
    rows.append((path, r["primaryKey"], ";".join(labels)))

# guid collisions: an original guid already used by some other exported asset
used = {}
for m in glob.glob(os.path.join(proj, "Assets", "**", "*.meta"), recursive=True):
    g = GUID.search(open(m, encoding="utf-8", errors="replace").read())
    if g:
        used.setdefault(g.group(2), m)
for exp, orig in remap.items():
    if orig in used and orig not in remap:
        problems.append(("guid collision", orig, used[orig]))

print(f"{len(rows)} entries, {len(remap)} guids to change, {len(problems)} problems")
for p in problems:
    print("  PROBLEM", p)
if problems or not apply:
    sys.exit(1 if problems else 0)

with open(os.path.join(rec_dir, "guid-remap.tsv"), "w", encoding="utf-8") as f:
    for exp, orig in sorted(remap.items()):
        f.write(f"{exp}\t{orig}\n")

n_meta = n_files = 0
TEXT = (".unity", ".prefab", ".asset", ".mat", ".controller", ".anim", ".overrideController", ".playable",
        ".mask", ".signal", ".lighting", ".physicMaterial", ".physicsMaterial2D", ".guiskin", ".fontsettings",
        ".mixer", ".renderTexture", ".flare", ".cubemap", ".spriteatlas", ".spriteatlasv2", ".brush", ".terrainlayer")
for dp, _, fs in os.walk(os.path.join(proj, "Assets")):
    for fn in fs:
        p = os.path.join(dp, fn)
        if fn.endswith(".meta"):
            t = open(p, encoding="utf-8", errors="surrogateescape").read()
            m = GUID.search(t)
            if m and m.group(2) in remap:
                t = t[:m.start(2)] + remap[m.group(2)] + t[m.end(2):]
                open(p, "w", encoding="utf-8", errors="surrogateescape").write(t)
                n_meta += 1
        elif fn.endswith(TEXT):
            t = open(p, encoding="utf-8", errors="surrogateescape").read()
            if not t.startswith("%YAML"):
                continue
            new = GUID.sub(lambda m: m.group(1) + remap.get(m.group(2), m.group(2)), t)
            if new != t:
                open(p, "w", encoding="utf-8", errors="surrogateescape").write(new)
                n_files += 1

with open(os.path.join(rec_dir, "entries.tsv"), "w", encoding="utf-8") as f:
    for row in rows:
        f.write("\t".join(row) + "\n")
print(f"metas changed: {n_meta}, files with rewritten references: {n_files}, entries.tsv: {len(rows)} rows")
