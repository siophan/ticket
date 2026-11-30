# usage: dis.py <relpath under Recovery/isil/IsilDump/GameScripts.Runtime/GameScripts, e.g. Utilities/Extensions/DOTweenExtensions> <method-name-substring> [nth]
import sys, re, os, struct
sys.path.insert(0, os.path.dirname(__file__))
import peread
root = os.path.join(os.path.dirname(__file__), '../../isil/IsilDump/GameScripts.Runtime/GameScripts')
f = os.path.join(root, sys.argv[1] + '.txt')
txt = open(f).read()
blocks = re.split(r'\n(?=Method: )', txt)
sel = [b for b in blocks if b.startswith('Method: ') and sys.argv[2] in b.split('\n')[0]]
for b in sel:
    head = b.split('\n')[0]
    print(head)
    dis = b.split('Disassembly:')[1].split('\n\n')[0] if 'Disassembly:' in b else ''
    for line in dis.split('\n'):
        m = re.findall(r'\[(18[0-9A-F]{7})h\]', line)
        extra = ''
        for a in m:
            v = int(a, 16)
            try:
                raw = peread.rd(v, 8)
                fl = struct.unpack('<f', raw[:4])[0]; dd = struct.unpack('<d', raw)[0]
                if 'sd ' in line or 'pd ' in line: extra += f'  ;[{a}]=d{dd:.9g}'
                elif 'ss ' in line or 'ps ' in line: extra += f'  ;[{a}]=f{fl:.9g}'
            except Exception: pass
        print(line + extra)
    print()
