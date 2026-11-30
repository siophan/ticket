"""Extract + disassemble D3D11 programs of a serialized Unity Shader (no deps; LZ4 + SM4/5 token decoder).
Note: operand names t=texture, s=sampler, cb=constant buffer; dcl_* lines are only roughly decoded.
usage: python3 -I shader_dxbc_dump.py <assets file> <shader name> [outdir]
"""
import re, struct, sys, os, hashlib

def lz4_block(src, usize):
    dst = bytearray(); i = 0; n = len(src)
    while i < n:
        t = src[i]; i += 1
        l = t >> 4
        if l == 15:
            while True:
                b = src[i]; i += 1; l += b
                if b != 255: break
        dst += src[i:i+l]; i += l
        if i >= n: break
        off = src[i] | (src[i+1] << 8); i += 2
        m = t & 15
        if m == 15:
            while True:
                b = src[i]; i += 1; m += b
                if b != 255: break
        m += 4
        s = len(dst) - off
        for k in range(m):
            dst.append(dst[s+k])
    return bytes(dst)

def find_blob(b, name):
    nb = name.encode()
    pat = struct.pack('<I', len(nb)) + nb
    res = []
    for m in re.finditer(re.escape(pat), b):
        o = m.start() + 4 + len(nb); o = (o + 3) // 4 * 4
        # skip customEditor, fallback, deps, customEditorForRP, bool
        o += 20
        np_ = struct.unpack_from('<I', b, o)[0]; o += 4
        if not (0 < np_ < 10): continue
        plats = struct.unpack_from('<%dI' % np_, b, o); o += 4*np_
        def vv():
            nonlocal o
            c = struct.unpack_from('<I', b, o)[0]; o += 4
            out = []
            for _ in range(c):
                k = struct.unpack_from('<I', b, o)[0]; o += 4
                out.append(list(struct.unpack_from('<%dI' % k, b, o))); o += 4*k
            return out
        offs = vv(); cl = vv(); dl = vv()
        bl = struct.unpack_from('<I', b, o)[0]; o += 4
        res.append((plats, offs, cl, dl, b[o:o+bl]))
    return res

def cstr(b, o):
    e = b.index(b'\0', o); return b[o:e].decode('latin1')

def rdef(d):
    out = []
    ncb, cbo, nrb, rbo = struct.unpack_from('<IIII', d, 0)
    for i in range(nrb):
        nm, typ, ret, dim, ns, bp, bc, fl = struct.unpack_from('<IIIIIIII', d, rbo + i*32)
        out.append('  res %s type=%d dim=%d bind=%d' % (cstr(d, nm), typ, dim, bp))
    for i in range(ncb):
        nm, nv, vo, sz, fl, ty = struct.unpack_from('<IIIIII', d, cbo + i*24)
        out.append('  cbuffer %s size=%d' % (cstr(d, nm), sz))
        for j in range(nv):
            vn, so, vs, vf, vt, dv = struct.unpack_from('<IIIIII', d, vo + j*40)
            out.append('    %4d %3d %s%s' % (so, vs, cstr(d, vn), '' if vf & 2 else ' (unused)'))
    return '\n'.join(out)

def sig(d):
    n = struct.unpack_from('<I', d, 0)[0]; out = []
    for i in range(n):
        nm, si, sv, ct, rg, mask = struct.unpack_from('<IIIIIB', d, 8 + i*24)
        out.append('  %s%d r%d mask=%x sv=%d' % (cstr(d, nm), si, rg, mask, sv))
    return '\n'.join(out)

OPS = {0: 'add', 1: 'and', 2: 'break', 3: 'breakc', 4: 'call', 5: 'callc', 6: 'case', 7: 'continue', 8: 'continuec', 9: 'cut', 10: 'default', 11: 'deriv_rtx', 12: 'deriv_rty', 13: 'discard', 14: 'div', 15: 'dp2', 16: 'dp3', 17: 'dp4', 18: 'else', 19: 'emit', 20: 'emitthencut', 21: 'endif', 22: 'endloop', 23: 'endswitch', 24: 'eq', 25: 'exp', 26: 'frc', 27: 'ftoi', 28: 'ftou', 29: 'ge', 30: 'iadd', 31: 'if', 32: 'ieq', 33: 'ige', 34: 'ilt', 35: 'imad', 36: 'imax', 37: 'imin', 38: 'imul', 39: 'ine', 40: 'ineg', 41: 'ishl', 42: 'ishr', 43: 'itof', 44: 'label', 45: 'ld', 46: 'ld_ms', 47: 'log', 48: 'loop', 49: 'lt', 50: 'mad', 51: 'min', 52: 'max', 53: 'customdata', 54: 'mov', 55: 'movc', 56: 'mul', 57: 'ne', 58: 'nop', 59: 'not', 60: 'or', 61: 'resinfo', 62: 'ret', 63: 'retc', 64: 'round_ne', 65: 'round_ni', 66: 'round_pi', 67: 'round_z', 68: 'rsq', 69: 'sample', 70: 'sample_c', 71: 'sample_c_lz', 72: 'sample_l', 73: 'sample_d', 74: 'sample_b', 75: 'sqrt', 76: 'switch', 77: 'sincos', 78: 'udiv', 79: 'ult', 80: 'uge', 81: 'umul', 82: 'umad', 83: 'umax', 84: 'umin', 85: 'ushr', 86: 'utof', 87: 'xor', 88: 'dcl_resource', 89: 'dcl_constantbuffer', 90: 'dcl_sampler', 91: 'dcl_index_range', 92: 'dcl_gs_out_topo', 93: 'dcl_gs_in_prim', 94: 'dcl_max_out', 95: 'dcl_input', 96: 'dcl_input_sgv', 97: 'dcl_input_siv', 98: 'dcl_input_ps', 99: 'dcl_input_ps_sgv', 100: 'dcl_input_ps_siv', 101: 'dcl_output', 102: 'dcl_output_sgv', 103: 'dcl_output_siv', 104: 'dcl_temps', 105: 'dcl_indexableTemp', 106: 'dcl_globalFlags', 107: 'reserved107', 108: 'lod', 109: 'gather4', 110: 'samplepos', 111: 'sample_info', 112: 'reserved112', 113: 'hs_decls', 114: 'hs_cp', 115: 'hs_fork', 116: 'hs_join', 117: 'emit_stream', 118: 'cut_stream', 119: 'emitthencut_stream', 120: 'interface_call', 121: 'bufinfo', 122: 'deriv_rtx_coarse', 123: 'deriv_rtx_fine', 124: 'deriv_rty_coarse', 125: 'deriv_rty_fine', 126: 'gather4_c', 127: 'gather4_po', 128: 'gather4_po_c', 129: 'rcp', 130: 'f32tof16', 131: 'f16tof32', 132: 'uaddc', 133: 'usubb', 134: 'countbits', 135: 'firstbit_hi', 136: 'firstbit_lo', 137: 'firstbit_shi', 138: 'ubfe', 139: 'ibfe', 140: 'bfi', 141: 'bfrev', 142: 'swapc'}
OT = {0:'r',1:'v',2:'o',3:'x',4:'l',5:'d',6:'s',7:'t',8:'cb',9:'icb',10:'vPrim',11:'oDepth',12:'null',
      13:'rasterizer',14:'oMask',23:'vOutputControlPointID',24:'vForkInstanceID',25:'vJoinInstanceID',
      32:'vThreadID',33:'vThreadGroupID',34:'vThreadIDInGroup',35:'vThreadIDInGroupFlattened',36:'vCoverage',
      38:'oDepthGE',39:'oDepthLE',
      28:'vCycle',}
XY = 'xyzw'

def fmt_imm(v, asint):
    f = struct.unpack('<f', struct.pack('<I', v))[0]
    if asint or (v != 0 and (abs(f) < 1e-30 or abs(f) > 1e12)):
        return '%d' % struct.unpack('<i', struct.pack('<I', v))[0]
    return ('%.9g' % f)

INTOPS = {1,30,32,33,34,35,36,37,38,39,40,41,42,45,46,59,60,78,79,80,81,82,83,84,85,87,138,139,140,141}

def operand(tok, p, opc):
    t = tok[p]; p += 1
    nc = t & 3; sel = (t >> 2) & 3; ty = (t >> 12) & 0xff; idim = (t >> 20) & 3
    irep = [(t >> 22) & 7, (t >> 25) & 7, (t >> 28) & 7]
    ext = t >> 31
    mod = ''
    if ext:
        e = tok[p]; p += 1
        if (e & 0x3f) == 1:
            m = (e >> 6) & 0xff
            mod = {1:'-',2:'|',3:'-|'}.get(m, '')
    comps = ''
    if nc == 2:
        if sel == 0: comps = '.' + ''.join(XY[i] for i in range(4) if (t >> (4+i)) & 1)
        elif sel == 1: comps = '.' + ''.join(XY[(t >> (4+2*i)) & 3] for i in range(4))
        elif sel == 2: comps = '.' + XY[(t >> 4) & 3]
    if ty in (4, 5):  # immediates
        n = 1 if nc == 1 else 4
        vals = tok[p:p+n]; p += n
        s = 'l(' + ', '.join(fmt_imm(v, opc in INTOPS) for v in vals) + ')'
        return mod + s, p
    name = OT.get(ty, 'T%d' % ty)
    idx = []
    for d in range(idim):
        r = irep[d]
        if r == 0: idx.append(str(tok[p])); p += 1
        elif r == 1: idx.append(str(tok[p] | (tok[p+1] << 32))); p += 2
        elif r == 2:
            sub, p = operand(tok, p, opc); idx.append(sub)
        elif r == 3:
            base = tok[p]; p += 1
            sub, p = operand(tok, p, opc); idx.append('%s + %d' % (sub, base))
        else:
            idx.append('?'); p += 1
    if not idx: s = name
    elif ty in (8, 9) or len(idx) > 1: s = name + idx[0] + ''.join('[%s]' % i for i in idx[1:])
    else: s = name + idx[0]
    if mod in ('|', '-|'): return (mod[:-1] + '|' + s + comps + '|'), p
    return mod + s + comps, p

def disasm(d):
    tok = struct.unpack_from('<%dI' % (len(d) // 4), d)
    ln = tok[1]
    out = []
    p = 2
    ind = 1
    while p < ln:
        t = tok[p]
        opc = t & 0x7ff
        L = (t >> 24) & 0x7f
        if opc == 53:
            L = tok[p + 1]
            out.append('  ' * ind + 'customdata len=%d' % L)
            p += L
            continue
        if L == 0:
            break
        name = OPS.get(opc, 'op%d' % opc)
        if t & (1 << 13) and opc < 88:
            name += '_sat'
        if opc in (31, 3, 8, 13, 63) and t & (1 << 18):
            name += '_nz'
        elif opc in (31, 3, 8, 13, 63):
            name += '_z'
        q = p + 1
        if t >> 31:
            while True:
                e = tok[q]
                q += 1
                if not (e >> 31):
                    break
        if opc in (18, 21, 22, 23, 48, 2, 7, 10, 62):
            if opc in (18, 21, 22, 23):
                ind = max(1, ind - 1)
            out.append('  ' * ind + name)
            if opc in (18, 48):
                ind += 1
            p += L
            continue
        if 88 <= opc <= 107 or opc >= 143:
            if opc == 104:
                out.append('  ' * ind + 'dcl_temps %d' % tok[q])
            elif opc == 106:
                out.append('  ' * ind + 'dcl_globalFlags')
            else:
                ops = []
                try:
                    while q < p + L:
                        s, q = operand(tok, q, opc)
                        ops.append(s)
                except Exception:
                    pass
                out.append('  ' * ind + name + ' ' + ', '.join(ops))
            p += L
            continue
        ops = []
        while q < p + L:
            s, q = operand(tok, q, opc)
            ops.append(s)
        out.append('  ' * ind + name + ' ' + ', '.join(ops))
        if opc == 31:
            ind += 1
        p += L
    return out


def dxbcs(data):
    res = []
    for m in re.finditer(rb'DXBC', data):
        o = m.start()
        if o + 32 > len(data):
            continue
        sz, n = struct.unpack_from('<II', data, o + 24)
        if not (0 < n < 20 and sz < 10000000):
            continue
        c = data[o:o + sz]
        chunks = {}
        for i in range(n):
            co = struct.unpack_from('<I', c, 32 + 4 * i)[0]
            tag = c[co:co + 4].decode('latin1')
            cl = struct.unpack_from('<I', c, co + 4)[0]
            chunks[tag] = c[co + 8:co + 8 + cl]
        res.append((o, chunks))
    return res


def main():
    b = open(sys.argv[1], 'rb').read()
    name = sys.argv[2]
    for plats, offs, cl, dl, blob in find_blob(b, name):
        print('platforms', plats, 'offs', offs, 'clen', cl, 'dlen', dl)
        data = lz4_block(blob[offs[0][0]:offs[0][0] + cl[0][0]], dl[0][0])
        if len(sys.argv) > 3:
            open(sys.argv[3], 'wb').write(data)
        seen = set()
        for o, ch in dxbcs(data):
            shdr = ch.get('SHDR') or ch.get('SHEX')
            h = hashlib.md5(shdr or b'').hexdigest()[:8]
            kind = 'PS' if shdr and (struct.unpack_from('<I', shdr, 0)[0] >> 16) == 0 else 'VS'
            print('==== DXBC @%d %s hash=%s %s' % (o, kind, h, 'DUP' if h in seen else ''))
            if h in seen:
                continue
            seen.add(h)
            # strings just before the container (keywords)
            pre = data[max(0, o - 200):o]
            kws = [x.decode() for x in re.findall(rb'[A-Z_][A-Z0-9_]{3,}', pre)]
            if kws:
                print('  pre-strings:', kws)
            if 'RDEF' in ch:
                print(rdef(ch['RDEF']))
            if 'ISGN' in ch:
                print(' in:\n' + sig(ch['ISGN']))
            if 'OSGN' in ch:
                print(' out:\n' + sig(ch['OSGN']))
            if shdr:
                print('\n'.join(disasm(shdr)))

main()
