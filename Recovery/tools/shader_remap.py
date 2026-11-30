#!/usr/bin/env python3
"""Point materials/assets at real shaders instead of AssetRipper's dummy shaders.

AssetRipper exports every shader as a placeholder (//DummyShaderTextExporter) that renders flat white
or unlit-textured. When a real shader with the same name exists in a package (URP, TMP essentials
copied into Assets/TextMesh Pro), every `{fileID: 4800000, guid: <dummy>, type: 3}` reference in the
project's YAML is rewritten to the real shader's guid, and the dummy is moved to
Recovery/backups/Shader (its duplicate name would otherwise shadow the real one in Shader.Find).

Dummies of the game's own shaders (no real counterpart) stay; they are rewritten by hand.

usage: shader_remap.py <ExportedProject> [--apply]
"""
import os, re, sys, shutil

proj = os.path.abspath(sys.argv[1])
apply = "--apply" in sys.argv
assets = os.path.join(proj, "Assets")
backup = os.path.join(proj, "..", "Recovery", "backups", "Shader")

NAME = re.compile(r'^\s*Shader\s+"([^"]+)"', re.M)
GUID = re.compile(r'^guid: ([0-9a-f]{32})', re.M)


def shader_name(path):
    with open(path, encoding="utf-8", errors="replace") as f:
        m = NAME.search(f.read(4096))
    return m.group(1) if m else None


def meta_guid(path):
    try:
        with open(path + ".meta") as f:
            return GUID.search(f.read()).group(1)
    except (OSError, AttributeError):
        return None


real = {}  # name -> guid
roots = [os.path.join(proj, "Library", "PackageCache"), os.path.join(assets, "TextMesh Pro")]
for root in roots:
    for dp, _, fs in os.walk(root):
        if "/Tests" in dp or "/Samples" in dp:
            continue
        for fn in fs:
            if fn.endswith(".shader"):
                p = os.path.join(dp, fn)
                n, g = shader_name(p), meta_guid(p)
                if n and g:
                    real.setdefault(n, g)

remap, kept = {}, []
shader_dir = os.path.join(assets, "Shader")
for fn in sorted(os.listdir(shader_dir)):
    if not fn.endswith(".shader"):
        continue
    p = os.path.join(shader_dir, fn)
    n, g = shader_name(p), meta_guid(p)
    if n in real:
        remap[g] = (real[n], fn, n)
    else:
        kept.append(f"{fn}  ({n})")

pat = re.compile(r"(\{fileID: )(\d+)(, guid: )([0-9a-f]{32})(, type: \d\})")
files_changed = refs = 0
for dp, dns, fs in os.walk(assets):
    if dp.startswith(shader_dir):
        continue
    for fn in fs:
        if not fn.endswith((".mat", ".asset", ".prefab", ".unity", ".fontsettings", ".preset")):
            continue
        p = os.path.join(dp, fn)
        with open(p, encoding="utf-8", errors="surrogateescape") as f:
            txt = f.read()
        if not txt.startswith("%YAML"):
            continue
        hits = [0]

        def sub(m):
            if m.group(4) in remap:
                hits[0] += 1
                return m.group(1) + "4800000" + m.group(3) + remap[m.group(4)][0] + m.group(5)
            return m.group(0)

        new = pat.sub(sub, txt)
        n = hits[0]
        if n:
            files_changed += 1
            refs += n
            if apply:
                with open(p, "w", encoding="utf-8", errors="surrogateescape") as f:
                    f.write(new)

print(f"real shaders indexed: {len(real)}")
print(f"dummies with a real counterpart: {len(remap)}; references rewritten: {refs} in {files_changed} files")
print("dummies kept (game's own shaders, need hand-written versions):")
for k in kept:
    print("  " + k)
if apply:
    os.makedirs(backup, exist_ok=True)
    for g, (_, fn, _) in remap.items():
        for ext in ("", ".meta"):
            shutil.move(os.path.join(shader_dir, fn + ext), os.path.join(backup, fn + ext))
    print(f"moved {len(remap)} dummies to {os.path.normpath(backup)}")
else:
    print("(dry run; pass --apply)")
