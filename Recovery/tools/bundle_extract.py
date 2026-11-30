"""Extract inner files from an UNCOMPRESSED UnityFS bundle (as written by V23Shim).

Usage: python3 -I bundle_extract.py <bundle> <out_dir>
"""
import os
import struct
import sys


def cstr(b, o):
    e = b.index(b'\0', o)
    return b[o:e].decode(), e + 1


b = open(sys.argv[1], 'rb').read()
o = 0
sig, o = cstr(b, o)
fmt = struct.unpack_from('>I', b, o)[0]; o += 4
_, o = cstr(b, o); _, o = cstr(b, o)
size, csz, usz, flags = struct.unpack_from('>qIII', b, o); o += 20
assert flags & 0x3F == 0, 'bundle is compressed; run V23Shim first'
o = (o + 15) // 16 * 16
info = b[o:o + usz]; o += usz
o = (o + 15) // 16 * 16
data_start = o
p = 16
nblocks = struct.unpack_from('>i', info, p)[0]; p += 4 + nblocks * 10
nnodes = struct.unpack_from('>i', info, p)[0]; p += 4
os.makedirs(sys.argv[2], exist_ok=True)
for _ in range(nnodes):
    off, sz, fl = struct.unpack_from('>qqI', info, p); p += 20
    name, p = cstr(info, p)
    out = os.path.join(sys.argv[2], name.replace('/', '_'))
    open(out, 'wb').write(b[data_start + off:data_start + off + sz])
    print(f'{name}  size={sz} flags={fl} -> {out}')
