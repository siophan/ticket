import sys,struct
f=open("/Users/ezreal/Documents/ai/100,000 Tickets Demo/GameAssembly.dll",'rb').read()
pe=struct.unpack_from('<I',f,0x3c)[0]; ns=struct.unpack_from('<H',f,pe+6)[0]; osz=struct.unpack_from('<H',f,pe+20)[0]
ib=struct.unpack_from('<Q',f,pe+24+24)[0]
secs=[]
o=pe+24+osz
for i in range(ns):
    va,sz,raw=struct.unpack_from('<III',f,o+12)[0],struct.unpack_from('<I',f,o+16)[0],struct.unpack_from('<I',f,o+20)[0]
    vsz=struct.unpack_from('<I',f,o+8)[0]; va=struct.unpack_from('<I',f,o+12)[0]
    secs.append((va,vsz,raw)); o+=40
def rd(a,n):
    r=a-ib
    for va,vsz,raw in secs:
        if va<=r<va+vsz: return f[raw+r-va:raw+r-va+n]
for a in sys.argv[2:]:
    b=rd(int(a,16),8)
    print(a, struct.unpack('<d',b)[0] if sys.argv[1]=='d' else struct.unpack('<f',b[:4])[0])
