// V23Shim: make a Unity 6000.6 (SerializedFile format 23) build readable by AssetRipper 2.0,
// which only accepts formats up to 22.
//
// Format 23 vs 22 (verified byte-exact on every file with sf_probe.py):
//   - header/object/script/external tables: unchanged
//   - each type entry that carries a type tree gets 28 extra bytes before the tree:
//       16-byte hash, u32 blob size, "mhtt" magic, u32 tree version (23)
// The shim rewrites the version to 22 and strips those 28 bytes. Data offset and file size stay
// the same (gap is zero-filled), so object offsets and bundle directory entries remain valid.
//
// Works IN PLACE on a COPY of the game folder:
//   - loose serialized files are converted
//   - UnityFS bundles: LZ4/LZ4HC-decompress, convert every inner serialized file,
//     write back as an uncompressed UnityFS bundle.
//
// Usage: dotnet run V23Shim.cs -- <copied game folder>
using System.Buffers.Binary;
using System.Text;

if (args.Length != 1 || !Directory.Exists(args[0]))
{
    Console.Error.WriteLine("usage: dotnet run V23Shim.cs -- <copied game folder>");
    return 2;
}

int looseFixed = 0, bundlesFixed = 0, innerFixed = 0;
foreach (var path in Directory.EnumerateFiles(args[0], "*", SearchOption.AllDirectories))
{
    if (path.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase))
    {
        int n = PatchBundle(path);
        if (n > 0) { bundlesFixed++; innerFixed += n; }
    }
    else if (PatchLoose(path))
    {
        looseFixed++;
    }
}
Console.WriteLine($"loose files patched: {looseFixed}; bundles rewritten: {bundlesFixed} (inner serialized files patched: {innerFixed})");
return 0;

// SerializedFile header (big endian): u32 0, u32 0, u32 version, u32 0, u8 endian ... ; version at offset 8.
static bool IsV23Header(ReadOnlySpan<byte> b) =>
    b.Length >= 48 && BinaryPrimitives.ReadUInt64BigEndian(b) == 0 && BinaryPrimitives.ReadUInt32BigEndian(b[8..]) == 23;

static bool PatchLoose(string path)
{
    using (var fs = File.OpenRead(path))
    {
        Span<byte> head = stackalloc byte[48];
        if (fs.Read(head) < 48 || !IsV23Header(head)) return false;
    }
    byte[] buf = File.ReadAllBytes(path);
    int stripped = ConvertV23(buf, 0, buf.Length);
    File.WriteAllBytes(path, buf);
    Console.WriteLine($"  loose  {Path.GetFileName(path)} (type trees stripped: {stripped})");
    return true;
}

// Converts the serialized file at buf[off..off+len) from format 23 to 22 in place.
// Returns the number of type-tree headers removed.
static int ConvertV23(byte[] buf, int off, int len)
{
    if (buf[off + 16] != 0) throw new NotSupportedException("big-endian metadata");
    uint metaSize = BinaryPrimitives.ReadUInt32BigEndian(buf.AsSpan(off + 20));
    long dataOffset = BinaryPrimitives.ReadInt64BigEndian(buf.AsSpan(off + 32));
    int metaEnd = 48 + (int)metaSize;

    var outMeta = new MemoryStream();
    int p = 48, copyFrom = 48, removed = 0;  // p and copyFrom are relative to off
    void Flush(int upTo) { outMeta.Write(buf, off + copyFrom, upTo - copyFrom); copyFrom = upTo; }
    int I32() { int v = BinaryPrimitives.ReadInt32LittleEndian(buf.AsSpan(off + p)); p += 4; return v; }
    short I16() { short v = BinaryPrimitives.ReadInt16LittleEndian(buf.AsSpan(off + p)); p += 2; return v; }
    void CStr() { p = Array.IndexOf(buf, (byte)0, off + p) - off + 1; }
    void Align4() { p = (p + 3) & ~3; }

    CStr();        // unity version
    I32();         // target platform
    bool typeTree = buf[off + p++] != 0;

    void ReadType(bool isRef)
    {
        int cid = I32(); p++; short sidx = I16();
        if (cid == 114 || cid < 0 || (isRef && sidx >= 0)) p += 16; // script id
        p += 16;                                                     // old type hash
        if (!typeTree) return;
        Flush(p);
        int blobSize = BinaryPrimitives.ReadInt32LittleEndian(buf.AsSpan(off + p + 16));
        if (!buf.AsSpan(off + p + 20, 4).SequenceEqual("mhtt"u8)) throw new InvalidDataException($"missing mhtt magic @ {p + 20}");
        p += 28;
        copyFrom = p;                 // drop hash + size + magic + version
        removed++;
        int treeStart = p - 8;        // blob size counts magic + version too
        int nodes = I32(), sbuf = I32();
        p += nodes * 32 + sbuf;
        if (p - treeStart != blobSize) throw new InvalidDataException($"type tree blob size mismatch @ {treeStart}");
        if (isRef) { CStr(); CStr(); CStr(); }
        else { int deps = I32(); p += 4 * deps; } // type dependencies (not `p += 4 * I32()`: p is read before I32 advances it)
    }

    int typeCount = I32();
    for (int i = 0; i < typeCount; i++) ReadType(false);
    int objCount = I32();
    for (int i = 0; i < objCount; i++) { Align4(); p += 8 + 8 + 4 + 4; }
    int scriptCount = I32();
    for (int i = 0; i < scriptCount; i++) { p += 4; Align4(); p += 8; }
    int extCount = I32();
    for (int i = 0; i < extCount; i++) { CStr(); p += 16 + 4; CStr(); }
    int refCount = I32();
    for (int i = 0; i < refCount; i++) ReadType(true);
    CStr();        // user information
    if (p != metaEnd) throw new InvalidDataException($"metadata walk ended at {p}, expected {metaEnd}");
    Flush(metaEnd);

    byte[] newMeta = outMeta.ToArray();
    if (48 + newMeta.Length > dataOffset) throw new InvalidDataException("converted metadata overlaps data");
    newMeta.CopyTo(buf, off + 48);
    Array.Clear(buf, off + 48 + newMeta.Length, (int)dataOffset - 48 - newMeta.Length);
    BinaryPrimitives.WriteUInt32BigEndian(buf.AsSpan(off + 20), (uint)newMeta.Length);
    buf[off + 11] = 22;
    return removed;
}

static int PatchBundle(string path)
{
    byte[] file = File.ReadAllBytes(path);
    var r = new BeReader(file);
    if (r.CString() != "UnityFS") return 0;
    uint format = r.U32();
    string engVer = r.CString(), engRev = r.CString();
    long totalSize = r.I64();
    uint cInfo = r.U32(), uInfo = r.U32(), flags = r.U32();
    const uint Combined = 0x40, InfoAtEnd = 0x80, PadAtStart = 0x200;
    if (format >= 7) r.Align(16);

    int infoPos = (flags & InfoAtEnd) != 0 ? (int)(file.Length - cInfo) : r.Pos;
    byte[] info = Decompress(file.AsSpan(infoPos, (int)cInfo), (int)uInfo, flags & 0x3F);
    if ((flags & InfoAtEnd) == 0) r.Pos = infoPos + (int)cInfo;
    if ((flags & PadAtStart) != 0) r.Align(16);

    var ir = new BeReader(info);
    ir.Pos = 16; // uncompressed data hash
    int blockCount = ir.I32();
    var blocks = new (uint u, uint c, ushort f)[blockCount];
    long dataLen = 0;
    for (int i = 0; i < blockCount; i++) { blocks[i] = (ir.U32(), ir.U32(), ir.U16()); dataLen += blocks[i].u; }
    int dirStart = ir.Pos;
    int nodeCount = ir.I32();
    var nodes = new (long off, long size, uint flags, string name)[nodeCount];
    for (int i = 0; i < nodeCount; i++) nodes[i] = (ir.I64(), ir.I64(), ir.U32(), ir.CString());
    byte[] directory = info[dirStart..ir.Pos];

    // Decompress the data stream.
    byte[] data = new byte[dataLen];
    int dp = 0;
    foreach (var b in blocks)
    {
        var src = file.AsSpan(r.Pos, (int)b.c);
        if ((b.f & 0x3F) == 0) src.CopyTo(data.AsSpan(dp));
        else Decompress(src, (int)b.u, (uint)(b.f & 0x3F)).CopyTo(data, dp);
        r.Pos += (int)b.c;
        dp += (int)b.u;
    }

    int patched = 0, trees = 0;
    foreach (var n in nodes)
    {
        if (IsV23Header(data.AsSpan((int)n.off, (int)Math.Min(n.size, 48))))
        {
            try { trees += ConvertV23(data, (int)n.off, (int)n.size); }
            catch (Exception e) { throw new InvalidDataException($"{Path.GetFileName(path)} :: {n.name}: {e.Message}", e); }
            patched++;
        }
    }
    if (patched == 0) return 0;

    // Rewrite as uncompressed UnityFS: 128 KiB stored blocks, directory unchanged.
    const int Chunk = 128 * 1024;
    int outBlocks = (int)((dataLen + Chunk - 1) / Chunk);
    var infoOut = new MemoryStream();
    var iw = new BeWriter(infoOut);
    iw.Bytes(new byte[16]);
    iw.I32(outBlocks);
    for (long left = dataLen; left > 0; left -= Chunk)
    {
        uint sz = (uint)Math.Min(Chunk, left);
        iw.U32(sz); iw.U32(sz); iw.U16(0);
    }
    iw.Bytes(directory);
    byte[] infoBytes = infoOut.ToArray();

    var outMs = new MemoryStream();
    var w = new BeWriter(outMs);
    w.CString("UnityFS"); w.U32(format); w.CString(engVer); w.CString(engRev);
    long sizePos = outMs.Position; w.I64(0);
    w.U32((uint)infoBytes.Length); w.U32((uint)infoBytes.Length);
    w.U32(Combined | PadAtStart); // compression none, info right after header
    if (format >= 7) w.Align(16);
    w.Bytes(infoBytes);
    w.Align(16);
    w.Bytes(data);
    byte[] result = outMs.ToArray();
    BinaryPrimitives.WriteInt64BigEndian(result.AsSpan((int)sizePos), result.LongLength);
    File.WriteAllBytes(path, result);
    Console.WriteLine($"  bundle {Path.GetFileName(path)}: {patched}/{nodeCount} inner files converted ({trees} type trees), {file.Length / 1048576.0:F1} MB -> {result.Length / 1048576.0:F1} MB");
    return patched;
}

static byte[] Decompress(ReadOnlySpan<byte> src, int uSize, uint kind)
{
    if (kind == 0) return src.ToArray();
    if (kind is not (2 or 3)) throw new NotSupportedException($"compression type {kind} (LZMA?) not handled");
    var dst = new byte[uSize];
    int si = 0, di = 0;
    while (si < src.Length)
    {
        int token = src[si++];
        int lit = token >> 4;
        if (lit == 15) { int x; do { x = src[si++]; lit += x; } while (x == 255); }
        src.Slice(si, lit).CopyTo(dst.AsSpan(di));
        si += lit; di += lit;
        if (si >= src.Length) break;
        int off = src[si] | (src[si + 1] << 8);
        si += 2;
        int ml = token & 15;
        if (ml == 15) { int x; do { x = src[si++]; ml += x; } while (x == 255); }
        ml += 4;
        int m = di - off;
        for (int k = 0; k < ml; k++) dst[di++] = dst[m++]; // may overlap
    }
    if (di != uSize) throw new InvalidDataException($"LZ4 size mismatch {di} != {uSize}");
    return dst;
}

class BeReader(byte[] b)
{
    public int Pos;
    public uint U32() { var v = BinaryPrimitives.ReadUInt32BigEndian(b.AsSpan(Pos)); Pos += 4; return v; }
    public int I32() { var v = BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(Pos)); Pos += 4; return v; }
    public ushort U16() { var v = BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(Pos)); Pos += 2; return v; }
    public long I64() { var v = BinaryPrimitives.ReadInt64BigEndian(b.AsSpan(Pos)); Pos += 8; return v; }
    public string CString() { int e = Array.IndexOf(b, (byte)0, Pos); var s = Encoding.UTF8.GetString(b, Pos, e - Pos); Pos = e + 1; return s; }
    public void Align(int n) => Pos = (Pos + n - 1) / n * n;
}

class BeWriter(Stream s)
{
    Span<byte> Tmp(int n) => new byte[n];
    public void U32(uint v) { var t = Tmp(4); BinaryPrimitives.WriteUInt32BigEndian(t, v); s.Write(t); }
    public void I32(int v) { var t = Tmp(4); BinaryPrimitives.WriteInt32BigEndian(t, v); s.Write(t); }
    public void U16(ushort v) { var t = Tmp(2); BinaryPrimitives.WriteUInt16BigEndian(t, v); s.Write(t); }
    public void I64(long v) { var t = Tmp(8); BinaryPrimitives.WriteInt64BigEndian(t, v); s.Write(t); }
    public void Bytes(ReadOnlySpan<byte> b) => s.Write(b);
    public void CString(string v) { s.Write(Encoding.UTF8.GetBytes(v)); s.WriteByte(0); }
    public void Align(int n) { while (s.Position % n != 0) s.WriteByte(0); }
}
