#!/usr/bin/env python3
"""Generate hand-rebuilt versions of the game's Shader Graph shaders on top of URP's Lit.shader.

For each game shader that AssetRipper exported as a dummy (Assets/Shader/<file>.shader):
  * its Properties block (real: AssetRipper keeps it) becomes the new shader's Properties, plus the
    hidden render-state properties Lit's passes need (_SrcBlend, _ZWrite, _Cull, ...);
  * Assets/Shaders/Recovered/Generated/<Key>Input.hlsl = URP LitInput.hlsl with the shader's extra
    properties added to the UnityPerMaterial CBUFFER (keeps SRP Batcher compatibility) and its extra
    textures declared;
  * the shader text = URP Lit.shader with every LitInput include pointed at that file, and the
    ForwardLit pass's fragment swapped for RecoveredFragment (RecoveredForward.hlsl), which calls the
    hand-written RecoveredSurface() in Assets/Shaders/Recovered/<Key>Surface.hlsl;
  * the result overwrites the dummy file in place, so the dummy's guid (and every material using it)
    stays valid. The original dummy is kept in Recovery/backups/Shader/dummy/.

Duplicate exports of one shader (`X_0.shader`) are merged into the first: references are rewritten to
the first's guid and the duplicate is moved to the backup folder.

usage: gen_recovered_shaders.py <ExportedProject>
"""
import os, re, sys, shutil, glob

proj = os.path.abspath(sys.argv[1])
assets = os.path.join(proj, "Assets")
shader_dir = os.path.join(assets, "Shader")
out_dir = os.path.join(assets, "Shaders", "Recovered")
gen_dir = os.path.join(out_dir, "Generated")
backup = os.path.normpath(os.path.join(proj, "..", "Recovery", "backups", "Shader", "dummy"))
urp = glob.glob(os.path.join(proj, "Library", "PackageCache", "com.unity.render-pipelines.universal@*", "Shaders"))[0]

# key, dummy file, duplicates, options
SHADERS = [
    ("PaperCard", "Shader Graphs_PaperCard", ["Shader Graphs_PaperCard_0"], {}),
    ("ScratchCoating", "Shader Graphs_ScratchCoating", ["Shader Graphs_ScratchCoating_0"], {"offset": True}),
    ("FoilFlake", "Shader Graphs_FoilFlake", [], {}),
    ("ShineSweep", "Shader Graphs_ShineSweep", [], {"offset": True}),
    ("StudioMetal", "Shader Graphs_StudioMetal", [], {"normalmap": True}),
]

HIDDEN = [  # name, declaration (only added when the game's shader does not declare it)
    ("_Surface", '[HideInInspector] _Surface("__surface", Float) = 0.0'),
    ("_Blend", '[HideInInspector] _Blend("__blend", Float) = 0.0'),
    ("_Cull", '[HideInInspector] _Cull("__cull", Float) = 2.0'),
    ("_AlphaClip", '[HideInInspector] _AlphaClip("__clip", Float) = 0.0'),
    ("_SrcBlend", '[HideInInspector] _SrcBlend("__src", Float) = 1.0'),
    ("_DstBlend", '[HideInInspector] _DstBlend("__dst", Float) = 0.0'),
    ("_SrcBlendAlpha", '[HideInInspector] _SrcBlendAlpha("__srcA", Float) = 1.0'),
    ("_DstBlendAlpha", '[HideInInspector] _DstBlendAlpha("__dstA", Float) = 0.0'),
    ("_ZWrite", '[HideInInspector] _ZWrite("__zw", Float) = 1.0'),
    ("_AlphaToMask", '[HideInInspector] _AlphaToMask("__alphaToMask", Float) = 0.0'),
    ("_ReceiveShadows", '[HideInInspector] _ReceiveShadows("Receive Shadows", Float) = 1.0'),
    ("_QueueOffset", '[HideInInspector] _QueueOffset("Queue offset", Float) = 0.0'),
    ("_Cutoff", '[HideInInspector] _Cutoff("Alpha Cutoff", Range(0.0, 1.0)) = 0.5'),
    ("_BaseMap", '[HideInInspector] _BaseMap("Base Map", 2D) = "white" {}'),
    ("_BaseColor", '[HideInInspector] _BaseColor("Color", Color) = (1,1,1,1)'),
    ("_BumpMap", '[HideInInspector] [Normal] _BumpMap("Normal Map", 2D) = "bump" {}'),
    ("_EmissionColor", '[HideInInspector] _EmissionColor("Color", Color) = (0,0,0)'),
    ("_EmissionMap", '[HideInInspector] _EmissionMap("Emission", 2D) = "white" {}'),
]

PROP = re.compile(r'^\s*((?:\[[^\]]*\]\s*)*)(\w+)\s*\(\s*"[^"]*"\s*,\s*([A-Za-z0-9]+)')


def read(p):
    with open(p, encoding="utf-8") as f:
        return f.read()


def write(p, s):
    os.makedirs(os.path.dirname(p), exist_ok=True)
    with open(p, "w", encoding="utf-8") as f:
        f.write(s)


def props_block(text):
    i = text.index("Properties")
    j = text.index("{", i)
    depth, k = 0, j
    while True:
        if text[k] == "{":
            depth += 1
        elif text[k] == "}":
            depth -= 1
            if depth == 0:
                return text[j + 1:k]
        k += 1


lit_shader = read(os.path.join(urp, "Lit.shader"))
lit_input = read(os.path.join(urp, "LitInput.hlsl"))
cb = lit_input[lit_input.index("CBUFFER_START(UnityPerMaterial)"):lit_input.index("CBUFFER_END")]
lit_cb_names = set(re.findall(r"\b(_\w+)\s*;", cb))
lit_tex_names = set(re.findall(r"TEXTURE2D\((_\w+)\)", lit_input)) | {"_BaseMap", "_BumpMap", "_EmissionMap"}

os.makedirs(backup, exist_ok=True)
remap = {}
for key, dummy, dups, opt in SHADERS:
    src = os.path.join(shader_dir, dummy + ".shader")
    kept = os.path.join(backup, dummy + ".shader")
    if not os.path.exists(kept):
        shutil.copy(src, kept)
    dummy_text = read(kept)
    name = re.search(r'Shader\s+"([^"]+)"', dummy_text).group(1)

    lines, declared, cbuf, texs = [], set(), [], []
    for line in props_block(dummy_text).splitlines():
        m = PROP.match(line)
        if not m or m.group(2).startswith("unity_"):
            continue
        n, kind = m.group(2), m.group(3)
        declared.add(n)
        lines.append("        " + line.strip())
        if kind == "2D":
            if n not in lit_tex_names:
                texs.append(f"TEXTURE2D({n}); SAMPLER(sampler{n});")
        elif n not in lit_cb_names:
            cbuf.append(f"    {'float4' if kind in ('Vector', 'Color') else 'float'} {n};")
    for n, decl in HIDDEN:
        if n not in declared:
            lines.append("        " + decl)
    if "_ScratchMask" in declared:
        cbuf.append("    float4 _ScratchMask_TexelSize;")

    # Input file: LitInput.hlsl + extra CBUFFER fields + extra textures (same include guard, so URP's
    # own `#include "LitInput.hlsl"` inside the pass files is skipped).
    inp = lit_input.replace("CBUFFER_END", "    // [recovered] " + name + "\n" + "\n".join(cbuf) + "\nCBUFFER_END", 1)
    anchor = "TEXTURE2D(_ClearCoatMap);"
    at = inp.index(anchor)
    at = inp.index("\n", at) + 1
    inp = inp[:at] + "// [recovered] " + name + "\n" + "\n".join(texs) + "\n" + inp[at:]
    inp = "// GENERATED by Recovery/tools/gen_recovered_shaders.py from URP LitInput.hlsl - do not edit\n" + inp
    inc = f"Assets/Shaders/Recovered/Generated/{key}Input.hlsl"
    write(os.path.join(assets, inc[len("Assets/"):]), inp)

    sh = lit_shader
    sh = re.sub(r'Shader\s+"Universal Render Pipeline/Lit"', f'Shader "{name}"', sh, count=1)
    pb = props_block(sh)
    sh = sh.replace(pb, "\n" + "\n".join(lines) + "\n    ", 1)
    sh = sh.replace('"Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"', f'"{inc}"')
    sh = re.sub(r'^\s*CustomEditor .*\n', "", sh, flags=re.M)
    sh = re.sub(r'^\s*CustomEditorForRenderPipeline .*\n', "", sh, flags=re.M)
    if opt.get("normalmap"):
        sh = sh.replace("#pragma shader_feature_local _NORMALMAP", "#define _NORMALMAP 1")
    fwd_start = sh.index('Name "ForwardLit"')
    fwd_end = sh.index("ENDHLSL", fwd_start)
    fwd = sh[fwd_start:fwd_end]
    fwd = fwd.replace("#pragma fragment LitPassFragment", "#pragma fragment RecoveredFragment")
    if opt.get("offset"):
        fwd = fwd.replace("#pragma vertex LitPassVertex", "#pragma vertex RecoveredVertex")
    fwd = fwd.replace(
        '#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"',
        "#ifndef REQUIRES_WORLD_SPACE_POS_INTERPOLATOR\n"
        "            #define REQUIRES_WORLD_SPACE_POS_INTERPOLATOR\n"
        "            #endif\n"
        '            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"\n'
        + ("            #define RECOVERED_SURFACE_OFFSET\n" if opt.get("offset") else "")
        + f'            #include "Assets/Shaders/Recovered/{key}Surface.hlsl"\n'
        '            #include "Assets/Shaders/Recovered/RecoveredForward.hlsl"')
    sh = sh[:fwd_start] + fwd + sh[fwd_end:]
    sh = ("// [recovered] " + name + ": rebuilt from URP Lit.shader by Recovery/tools/gen_recovered_shaders.py.\n"
          f"// Effect code: Assets/Shaders/Recovered/{key}Surface.hlsl. Properties are the original graph's.\n" + sh)
    write(src, sh)

    g = re.search(r"guid: ([0-9a-f]{32})", read(src + ".meta")).group(1)
    for d in dups:
        dp = os.path.join(shader_dir, d + ".shader")
        if os.path.exists(dp):
            dg = re.search(r"guid: ([0-9a-f]{32})", read(dp + ".meta")).group(1)
            remap[dg] = g
            for ext in ("", ".meta"):
                shutil.move(dp + ext, os.path.join(backup, d + ".shader" + ext))
    print(f"{name}: {len(cbuf)} extra cbuffer fields, {len(texs)} extra textures, dups merged: {len(dups)}")

pat = re.compile(r"(guid: )([0-9a-f]{32})")
n_files = 0
if remap:
    for dp, _, fs in os.walk(assets):
        for fn in fs:
            if fn.endswith((".mat", ".asset", ".prefab", ".unity")):
                p = os.path.join(dp, fn)
                t = read(p) if fn.endswith(".mat") else open(p, encoding="utf-8", errors="surrogateescape").read()
                new = pat.sub(lambda m: m.group(1) + remap.get(m.group(2), m.group(2)), t)
                if new != t:
                    n_files += 1
                    with open(p, "w", encoding="utf-8", errors="surrogateescape") as f:
                        f.write(new)
print(f"duplicate references rewritten in {n_files} files")
