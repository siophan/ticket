// ScriptRemap: point script references in exported YAML assets away from AssetRipper stub DLLs and at
// real C# sources (game source stubs and Unity package sources).
//
// A MonoBehaviour that lives in a DLL is referenced as {fileID: H, guid: <dll guid>, type: 3} where
// H = first 4 bytes (LE) of MD4("s\0\0\0" + namespace + name). A script in a .cs file is referenced as
// {fileID: 11500000, guid: <.cs guid>, type: 3}.
//
// Usage: dotnet run ScriptRemap.cs -- <project dir> <stub dll dir> [--apply] -- <source dir>...
//   <stub dll dir>  folder with the removed stub DLLs and their .meta files
//   <source dir>    folders searched for <ClassName>.cs + .meta (Unity requires file name == class name)
// Without --apply it only reports.
using System.Buffers.Binary;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;

SelfTestMd4();

int sep = Array.IndexOf(args, "--");
if (args.Length < 4 || sep < 2)
{
    Console.Error.WriteLine("usage: ScriptRemap.cs -- <project> <stub dll dir> [--apply] -- <source dir>...");
    return 2;
}
string project = args[0], stubDir = args[1];
bool apply = args[..sep].Contains("--apply");
string[] sourceDirs = args[(sep + 1)..];

// 1. stub DLL types: (guid, fileID) -> full name
var stubTypes = new Dictionary<(string guid, long fid), (string dll, string full)>();
var stubGuids = new Dictionary<string, string>();
foreach (var dll in Directory.EnumerateFiles(stubDir, "*.dll"))
{
    string? guid = ReadGuid(dll + ".meta");
    if (guid == null) continue;
    stubGuids[guid] = Path.GetFileName(dll);
    using var pe = new PEReader(File.OpenRead(dll));
    var md = pe.GetMetadataReader();
    foreach (var h in md.TypeDefinitions)
    {
        var t = md.GetTypeDefinition(h);
        if (!t.GetDeclaringType().IsNil) continue;
        string ns = md.GetString(t.Namespace), name = md.GetString(t.Name);
        stubTypes[(guid, UnityFileId(ns, name))] = (Path.GetFileName(dll), ns.Length > 0 ? $"{ns}.{name}" : name);
    }
}
Console.WriteLine($"stub DLLs: {stubGuids.Count}, top-level types hashed: {stubTypes.Count}");

// 2. source scripts: full name -> .cs guid
var nsRegex = new Regex(@"^\s*namespace\s+([\w.]+)", RegexOptions.Multiline);
var sources = new Dictionary<string, (string guid, string path)>();
var duplicates = new HashSet<string>();
foreach (var dir in sourceDirs)
{
    foreach (var cs in Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
    {
        string? guid = ReadGuid(cs + ".meta");
        if (guid == null) continue;
        string name = Path.GetFileNameWithoutExtension(cs);
        string text = File.ReadAllText(cs);
        if (!Regex.IsMatch(text, $@"\b(class|struct|interface|enum)\s+{Regex.Escape(name)}\b")) continue;
        var m = nsRegex.Match(text);
        string full = m.Success ? $"{m.Groups[1].Value}.{name}" : name;
        bool isEditorish = cs.Contains("/Editor/") || cs.Contains("/Tests/");
        if (sources.TryGetValue(full, out var prev))
        {
            bool prevEditorish = prev.path.Contains("/Editor/") || prev.path.Contains("/Tests/");
            if (prevEditorish && !isEditorish) sources[full] = (guid, cs);
            else if (prevEditorish == isEditorish) duplicates.Add(full);
            continue;
        }
        sources[full] = (guid, cs);
    }
}
Console.WriteLine($"source scripts indexed: {sources.Count} (ambiguous full names: {duplicates.Count})");

// 3. rewrite YAML
var refRegex = new Regex(@"m_Script: \{fileID: (-?\d+), guid: ([0-9a-f]{32}), type: 3\}", RegexOptions.Compiled);
int files = 0, filesChanged = 0;
var resolved = new Dictionary<string, int>();
var unresolved = new Dictionary<string, int>();
long unknownHash = 0;
foreach (var path in Directory.EnumerateFiles(Path.Combine(project, "Assets"), "*", SearchOption.AllDirectories))
{
    if (path.EndsWith(".meta") || path.EndsWith(".cs") || path.EndsWith(".dll")) continue;
    using (var fs = File.OpenRead(path))
    {
        var head = new byte[5];
        if (fs.Read(head) < 5 || Encoding.ASCII.GetString(head) != "%YAML") continue;
    }
    files++;
    string text = File.ReadAllText(path);
    bool changed = false;
    string result = refRegex.Replace(text, m =>
    {
        string guid = m.Groups[2].Value;
        if (!stubGuids.TryGetValue(guid, out var dllName)) return m.Value;
        long fid = long.Parse(m.Groups[1].Value);
        if (!stubTypes.TryGetValue((guid, fid), out var type)) { unknownHash++; Count(unresolved, $"{dllName} :: <no type with fileID {fid}>"); return m.Value; }
        if (!sources.TryGetValue(type.full, out var src) || duplicates.Contains(type.full)) { Count(unresolved, $"{dllName} :: {type.full}"); return m.Value; }
        Count(resolved, dllName);
        changed = true;
        return $"m_Script: {{fileID: 11500000, guid: {src.guid}, type: 3}}";
    });
    if (changed)
    {
        filesChanged++;
        if (apply) File.WriteAllText(path, result);
    }
}

Console.WriteLine($"YAML files scanned: {files}, files with remapped refs: {filesChanged} ({(apply ? "WRITTEN" : "dry run")})");
Console.WriteLine($"refs whose fileID matched no stub type: {unknownHash}");
Console.WriteLine("resolved refs per stub DLL:");
foreach (var (k, v) in resolved.OrderByDescending(x => x.Value)) Console.WriteLine($"  {v,7}  {k}");
Console.WriteLine($"unresolved ({unresolved.Values.Sum()} refs, {unresolved.Count} types):");
foreach (var (k, v) in unresolved.OrderByDescending(x => x.Value)) Console.WriteLine($"  {v,7}  {k}");
return 0;

static void Count(Dictionary<string, int> d, string k) => d[k] = d.TryGetValue(k, out var v) ? v + 1 : 1;

static string? ReadGuid(string meta)
{
    if (!File.Exists(meta)) return null;
    var m = Regex.Match(File.ReadAllText(meta), @"^guid: ([0-9a-f]{32})", RegexOptions.Multiline);
    return m.Success ? m.Groups[1].Value : null;
}

static long UnityFileId(string ns, string name)
{
    byte[] h = Md4(Encoding.UTF8.GetBytes("s\0\0\0" + ns + name));
    return BinaryPrimitives.ReadInt32LittleEndian(h);
}

static void SelfTestMd4()
{
    static string Hex(string s) => Convert.ToHexString(Md4(Encoding.ASCII.GetBytes(s))).ToLowerInvariant();
    if (Hex("") != "31d6cfe0d16ae931b73c59d7e0c089c0" || Hex("abc") != "a448017aaf21d8525fc10ae87aa6729d"
        || Hex("12345678901234567890123456789012345678901234567890123456789012345678901234567890") != "e33b4ddc9c38f2199c3e7b164fcc0536")
        throw new Exception("MD4 self-test failed");
}

static byte[] Md4(byte[] input)
{
    uint a = 0x67452301, b = 0xefcdab89, c = 0x98badcfe, d = 0x10325476;
    int padLen = ((input.Length + 8) / 64 + 1) * 64;
    var msg = new byte[padLen];
    input.CopyTo(msg, 0);
    msg[input.Length] = 0x80;
    BinaryPrimitives.WriteInt64LittleEndian(msg.AsSpan(padLen - 8), (long)input.Length * 8);
    var x = new uint[16];
    int[] r2 = { 0, 4, 8, 12, 1, 5, 9, 13, 2, 6, 10, 14, 3, 7, 11, 15 };
    int[] r3 = { 0, 8, 4, 12, 2, 10, 6, 14, 1, 9, 5, 13, 3, 11, 7, 15 };
    int[] s1 = { 3, 7, 11, 19 }, s2 = { 3, 5, 9, 13 }, s3 = { 3, 9, 11, 15 };
    for (int off = 0; off < padLen; off += 64)
    {
        for (int i = 0; i < 16; i++) x[i] = BinaryPrimitives.ReadUInt32LittleEndian(msg.AsSpan(off + i * 4));
        uint aa = a, bb = b, cc = c, dd = d;
        for (int i = 0; i < 16; i++) Step(((b & c) | (~b & d)) + x[i], s1[i % 4]);
        for (int i = 0; i < 16; i++) Step(((b & c) | (b & d) | (c & d)) + x[r2[i]] + 0x5A827999, s2[i % 4]);
        for (int i = 0; i < 16; i++) Step((b ^ c ^ d) + x[r3[i]] + 0x6ED9EBA1, s3[i % 4]);
        a += aa; b += bb; c += cc; d += dd;
    }
    var outp = new byte[16];
    BinaryPrimitives.WriteUInt32LittleEndian(outp, a);
    BinaryPrimitives.WriteUInt32LittleEndian(outp.AsSpan(4), b);
    BinaryPrimitives.WriteUInt32LittleEndian(outp.AsSpan(8), c);
    BinaryPrimitives.WriteUInt32LittleEndian(outp.AsSpan(12), d);
    return outp;

    // [abcd k s]: a = (a + f + X[k]) <<< s, then rotate registers (a,b,c,d) <- (d,a',b,c)
    void Step(uint fx, int s)
    {
        uint t = a + fx;
        t = (t << s) | (t >> (32 - s));
        a = d; d = c; c = b; b = t;
    }
}
