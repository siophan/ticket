import sys,re
L=open(sys.argv[1]).read().split('\n')
out=[]
i=0
while i<len(L):
    l=L[i]
    if 'callq\t0x1803200a0' in l or 'callq 0x1803200a0' in l:
        if out and 'leaq' in out[-1]: out.pop()
        i+=1; continue
    if re.search(r'(cmpb|movb)\s+\$0x[01], 0x[0-9a-f]+\(%rip\)\s+# 0x1839',l): i+=1; continue
    if re.search(r'int3|^\s*$|nop',l): i+=1; continue
    l=re.sub(r'^1[0-9a-f]+:\s+','',l)
    l=re.sub(r'<(mono|il2cpp)[^>]*>\s*','',l)
    l=re.sub(r'0x[0-9a-f]+\(%rip\)\s+# ','',l)
    out.append(l)
    i+=1
print('\n'.join(out))
