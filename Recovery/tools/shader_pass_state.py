"""Dump SerializedShaderState of passes whose names are given (searching after shader-region start)."""
import struct, sys, re
b = open(sys.argv[1], 'rb').read()
BL = ['Zero','One','DstColor','SrcColor','OneMinusDstColor','SrcAlpha','OneMinusSrcColor','DstAlpha','OneMinusDstAlpha','SrcAlphaSaturate','OneMinusSrcAlpha']
CMP = ['Disabled','Never','Less','Equal','LEqual','Greater','NotEqual','GEqual','Always']
def rd_str(o):
    n = struct.unpack_from('<I', b, o)[0]; s = b[o+4:o+4+n].decode('latin1'); o += 4 + n; return s, (o+3)//4*4
def sfv(o):
    v = struct.unpack_from('<f', b, o)[0]; s, o = rd_str(o+4); return (v, s), o
for pn in sys.argv[2:]:
    nb = pn.encode()
    for m in re.finditer(re.escape(struct.pack('<I', len(nb)) + nb), b):
        o = m.start()
        name, o = rd_str(o)
        try:
            rts = []
            for i in range(8):
                vals = []
                for k in range(7):
                    v, o = sfv(o); vals.append(v)
                rts.append(vals)
            sep = struct.unpack_from('<B', b, o)[0]; o += 4
            f = {}
            for k in ['zClip','zTest','zWrite','culling','conservative','offsetFactor','offsetUnits','alphaToMask']:
                f[k], o = sfv(o)
            st = []
            for k in range(12):
                v, o = sfv(o); st.append(v)
            for k in ['stencilReadMask','stencilWriteMask','stencilRef']:
                f[k], o = sfv(o)
        except Exception as e:
            print(pn, 'parse fail', e); continue
        r0 = rts[0]
        print('PASS', name, '@', m.start())
        print('  rt0 src=%s dst=%s srcA=%s dstA=%s op=%s opA=%s colmask=%s' % (
            BL[int(r0[0][0])] if r0[0][0] < 11 else r0[0], BL[int(r0[1][0])] if r0[1][0] < 11 else r0[1],
            BL[int(r0[2][0])] if r0[2][0] < 11 else r0[2], BL[int(r0[3][0])] if r0[3][0] < 11 else r0[3], r0[4], r0[5], r0[6]))
        print('  raw rt0', r0, 'separate', sep)
        print('  zTest', CMP[int(f['zTest'][0])] if f['zTest'][0] < 9 else f['zTest'], 'zWrite', f['zWrite'], 'cull', f['culling'], 'zClip', f['zClip'], 'offset', f['offsetFactor'], f['offsetUnits'])
        print('  stencil', st, f['stencilReadMask'], f['stencilWriteMask'], f['stencilRef'])
