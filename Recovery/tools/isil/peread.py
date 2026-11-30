import struct, sys
P='/Users/ezreal/Documents/game/tickets_project/work/game_v22/GameAssembly.dll'
d=open(P,'rb').read()
pe=struct.unpack_from('<I',d,0x3c)[0]
nsec=struct.unpack_from('<H',d,pe+6)[0]
optsz=struct.unpack_from('<H',d,pe+20)[0]
base=struct.unpack_from('<Q',d,pe+24+24)[0]
secs=[]
o=pe+24+optsz
for i in range(nsec):
    name=d[o:o+8].rstrip(b'\0'); vs,va,rs,ra=struct.unpack_from('<IIII',d,o+8); secs.append((name,va,vs,ra,rs)); o+=40
def off(v):
    r=v-base
    for n,va,vs,ra,rs in secs:
        if va<=r<va+max(vs,rs): return ra+r-va
    raise Exception('nomap')
def rd(v,n): o=off(v); return d[o:o+n]
if __name__=='__main__':
    mode=sys.argv[1]
    for a in sys.argv[2:]:
        v=int(a,16)
        if mode=='f': print(a, struct.unpack('<4f',rd(v,16)))
        elif mode=='d': print(a, struct.unpack('<2d',rd(v,16)))
        elif mode=='x': print(a, rd(v,32).hex())
