"""Walk a Unity SerializedFile's metadata using the format-22 layout and report where it lands.

Usage: python3 -I sf_probe.py <file> [<file> ...]
Used to find what changed in SerializedFile format 23 (Unity 6000.6).
"""
import struct
import sys


class R:
    def __init__(self, b, off=0):
        self.b, self.o = b, off

    def u8(self):
        v = self.b[self.o]; self.o += 1; return v

    def i16(self):
        v = struct.unpack_from('<h', self.b, self.o)[0]; self.o += 2; return v

    def i32(self):
        v = struct.unpack_from('<i', self.b, self.o)[0]; self.o += 4; return v

    def u32(self):
        v = struct.unpack_from('<I', self.b, self.o)[0]; self.o += 4; return v

    def i64(self):
        v = struct.unpack_from('<q', self.b, self.o)[0]; self.o += 8; return v

    def u64(self):
        v = struct.unpack_from('<Q', self.b, self.o)[0]; self.o += 8; return v

    def raw(self, n):
        v = self.b[self.o:self.o + n]; self.o += n; return v

    def cstr(self):
        e = self.b.index(b'\0', self.o); v = self.b[self.o:e].decode('utf-8', 'replace'); self.o = e + 1; return v

    def align(self, n=4):
        self.o = (self.o + n - 1) // n * n


V23_MAGIC = b'mhtt'
STATS = {'v23_tree_headers': 0}


def read_type(r, is_ref, typetree=False, fmt=22):
    cid = r.i32(); stripped = r.u8(); sidx = r.i16()
    if cid == 114 or (is_ref and sidx >= 0) or cid < 0:
        r.raw(16)  # script id
    r.raw(16)  # old type hash
    if typetree:
        if fmt >= 23:
            # format 23: extra 16-byte hash, u32 blob size, 'mhtt', u32 tree version
            r.raw(16)
            blob = r.u32(); start = r.o
            assert r.raw(4) == V23_MAGIC, f'missing mhtt magic @ {r.o - 4}'
            r.u32()
            STATS['v23_tree_headers'] += 1
        nodes = r.i32(); sbuf = r.i32()
        assert 0 <= nodes < 1_000_000 and 0 <= sbuf < 100_000_000, f'bad tree counts {nodes} {sbuf} @ {r.o}'
        r.raw(nodes * 32 + sbuf)
        if fmt >= 23:
            assert r.o - start == blob, f'blob size mismatch {r.o - start} != {blob}'
        if is_ref:
            r.cstr(); r.cstr(); r.cstr()
        else:
            r.raw(4 * r.i32())  # type dependencies
    return cid, stripped, sidx


def probe(path):
    b = open(path, 'rb').read()
    ver = struct.unpack_from('>I', b, 8)[0]
    meta_size, file_size, data_off = struct.unpack_from('>IQQ', b, 20)
    r = R(b, 48)
    uv = r.cstr(); plat = r.i32(); tt = r.u8()
    print(f"{path}\n  format={ver} unity={uv} platform={plat} typetree={tt} meta_size={meta_size} "
          f"file_size={file_size}/{len(b)} data_off={data_off}")
    fmt = FORCE_FMT or ver
    types = [read_type(r, False, tt, fmt) for _ in range(r.i32())]
    print(f"  types={len(types)} ends@{r.o}")
    n = r.i32(); objs = []
    for _ in range(n):
        r.align(4)
        objs.append((r.i64(), r.u64(), r.u32(), r.i32()))
    bad = [o for o in objs if not (0 <= o[3] < len(types)) or o[1] + o[2] > file_size - data_off]
    print(f"  objects={n} ends@{r.o} bad_entries={len(bad)} sample={objs[:2]}")
    sc = r.i32()
    for _ in range(sc):
        r.i32(); r.align(4); r.i64()
    print(f"  scripts={sc} ends@{r.o}")
    ec = r.i32(); ext = []
    for _ in range(ec):
        r.cstr(); r.raw(16); r.i32(); ext.append(r.cstr())
    print(f"  externals={ec} {ext[:3]} ends@{r.o}")
    rc = r.i32()
    refs = [read_type(r, True, tt, fmt) for _ in range(rc)] if 0 <= rc < 100000 else None
    print(f"  ref_types={rc} ends@{r.o}")
    ui = r.cstr()
    end = 48 + meta_size
    print(f"  user_info={ui!r} cursor={r.o} expected_meta_end={end} delta={end - r.o}")
    if end != r.o:
        print(f"  bytes around cursor: {b[r.o - 16:r.o + 32].hex(' ')}")


FORCE_FMT = 0
argv = sys.argv[1:]
if argv and argv[0].startswith('--fmt='):
    FORCE_FMT = int(argv.pop(0)[6:])  # V23Shim-patched files say 22 in the header but keep v23 trees
ok = 0
for p in argv:
    try:
        probe(p)
        ok += 1
    except Exception as e:  # report and keep going
        print(f"  FAILED: {type(e).__name__}: {e}")
print(f"\nparsed {ok}/{len(argv)} files; v23 type-tree headers seen: {STATS['v23_tree_headers']}")
