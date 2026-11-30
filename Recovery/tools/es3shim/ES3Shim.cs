// [recovered:inferred] Minimal stand-in for Easy Save 3 (a paid asset, not redistributable), compiled to
// Assets/Plugins/EasySave3.dll so the game assembly and Resources/es3/ES3Defaults.asset keep resolving.
// Only the API the game uses is implemented: one JSON object per file, key -> {"value": ...} as written by
// UnityEngine.JsonUtility (the save data are [Serializable] classes with [field: SerializeField]).
// AES follows ES3's scheme (AES-128-CBC, PBKDF2 over the password, random IV stored in front of the data),
// so it is not meant to read real ES3 saves, only its own.
//
// Build: Recovery/tools/es3shim/build.sh
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class ES3
{
    public enum Location { File, PlayerPrefs, InternalMS, Resources, Cache }
    public enum Directory { PersistentDataPath, DataPath }
    public enum EncryptionType { None, AES }
    public enum CompressionType { None, Gzip }
    public enum Format { JSON }
    public enum ReferenceMode { ByRef, ByValue, ByRefAndValue }

    // ---- keys ----

    public static void Save(string key, object value, string filePath) => Save(key, value, new ES3Settings(filePath));
    public static void Save<T>(string key, T value, string filePath) => Save(key, (object)value, new ES3Settings(filePath));
    public static void Save(string key, object value) => Save(key, value, new ES3Settings());
    public static void Save(string key, object value, ES3Settings settings)
    {
        var entries = ReadEntries(settings, false);
        entries[key] = value == null ? "null" : JsonUtility.ToJson(Wrap(value), settings.prettyPrint);
        WriteEntries(entries, settings);
    }

    public static T Load<T>(string key, string filePath, T defaultValue) => Load(key, defaultValue, new ES3Settings(filePath));
    public static T Load<T>(string key, T defaultValue) => Load(key, defaultValue, new ES3Settings());
    public static T Load<T>(string key, T defaultValue, ES3Settings settings)
    {
        if (!FileExists(settings)) return defaultValue;
        var entries = ReadEntries(settings, true);
        if (!entries.TryGetValue(key, out var json) || json == "null") return defaultValue;
        var box = (IBox)JsonUtility.FromJson(json, typeof(Box<>).MakeGenericType(typeof(T)));
        return box.Value is T t ? t : defaultValue;
    }

    public static T Load<T>(string key, string filePath) => Load<T>(key, filePath, default);

    public static bool KeyExists(string key, string filePath) => KeyExists(key, new ES3Settings(filePath));
    public static bool KeyExists(string key, ES3Settings settings) => FileExists(settings) && ReadEntries(settings, true).ContainsKey(key);

    public static void DeleteKey(string key, string filePath) => DeleteKey(key, new ES3Settings(filePath));
    public static void DeleteKey(string key, ES3Settings settings)
    {
        if (!FileExists(settings)) return;
        var entries = ReadEntries(settings, true);
        if (entries.Remove(key)) WriteEntries(entries, settings);
    }

    // Throws when the file can't be decrypted/parsed with these settings (SaveEncryption relies on that).
    public static string[] GetKeys(string filePath) => GetKeys(new ES3Settings(filePath));
    public static string[] GetKeys(ES3Settings settings) => FileExists(settings) ? ReadEntries(settings, true).Keys.ToArray() : new string[0];

    // ---- files ----

    public static bool FileExists(string filePath) => FileExists(new ES3Settings(filePath));
    public static bool FileExists(ES3Settings settings) => File.Exists(settings.FullPath);

    public static void DeleteFile(string filePath) => DeleteFile(new ES3Settings(filePath));
    public static void DeleteFile(ES3Settings settings)
    {
        if (File.Exists(settings.FullPath)) File.Delete(settings.FullPath);
    }

    public static void CopyFile(string oldFilePath, string newFilePath) => CopyFile(new ES3Settings(oldFilePath), new ES3Settings(newFilePath));
    public static void CopyFile(ES3Settings oldSettings, ES3Settings newSettings)
    {
        System.IO.Directory.CreateDirectory(Path.GetDirectoryName(newSettings.FullPath));
        File.Copy(oldSettings.FullPath, newSettings.FullPath, true);
    }

    // ---- raw (decrypted, decompressed) bytes ----

    public static byte[] LoadRawBytes(string filePath) => LoadRawBytes(new ES3Settings(filePath));
    public static byte[] LoadRawBytes(ES3Settings settings) => Decode(File.ReadAllBytes(settings.FullPath), settings);

    public static void SaveRaw(byte[] bytes, string filePath) => SaveRaw(bytes, new ES3Settings(filePath));
    public static void SaveRaw(byte[] bytes, ES3Settings settings)
    {
        var path = settings.FullPath;
        System.IO.Directory.CreateDirectory(Path.GetDirectoryName(path));
        var tmp = path + ".tmp";
        File.WriteAllBytes(tmp, Encode(bytes, settings));
        if (File.Exists(path)) File.Delete(path);
        File.Move(tmp, path);
    }

    public static byte[] CompressBytes(byte[] bytes)
    {
        using var ms = new MemoryStream();
        using (var gz = new GZipStream(ms, System.IO.Compression.CompressionLevel.Optimal)) gz.Write(bytes, 0, bytes.Length);
        return ms.ToArray();
    }

    public static byte[] DecompressBytes(byte[] bytes)
    {
        using var gz = new GZipStream(new MemoryStream(bytes), CompressionMode.Decompress);
        using var ms = new MemoryStream();
        gz.CopyTo(ms);
        return ms.ToArray();
    }

    // ---- internals ----

    interface IBox { object Value { get; } }
    [Serializable] class Box<T> : IBox { public T value; public object Value => value; }

    static object Wrap(object value)
    {
        var box = Activator.CreateInstance(typeof(Box<>).MakeGenericType(value.GetType()));
        box.GetType().GetField("value").SetValue(box, value);
        return box;
    }

    static Dictionary<string, string> ReadEntries(ES3Settings settings, bool mustExist)
    {
        if (!File.Exists(settings.FullPath))
        {
            if (mustExist) throw new FileNotFoundException("ES3 file not found", settings.FullPath);
            return new Dictionary<string, string>();
        }
        return ParseTopLevel(Encoding.UTF8.GetString(LoadRawBytes(settings)));
    }

    static void WriteEntries(Dictionary<string, string> entries, ES3Settings settings)
    {
        var sb = new StringBuilder("{\n");
        int i = 0;
        foreach (var kv in entries)
        {
            sb.Append("\"").Append(Escape(kv.Key)).Append("\": ").Append(kv.Value);
            sb.Append(++i < entries.Count ? ",\n" : "\n");
        }
        sb.Append("}\n");
        SaveRaw(Encoding.UTF8.GetBytes(sb.ToString()), settings);
    }

    static string Escape(string s) => s.Replace("\\", "\\\\").Replace("\"", "\\\"");

    // {"key": <any json>, ...} -> key -> raw json text. Throws FormatException on anything else.
    static Dictionary<string, string> ParseTopLevel(string text)
    {
        var result = new Dictionary<string, string>();
        int p = 0;
        Skip(text, ref p);
        Expect(text, ref p, '{');
        Skip(text, ref p);
        if (Peek(text, p) == '}') return result;
        while (true)
        {
            Skip(text, ref p);
            string key = ReadString(text, ref p);
            Skip(text, ref p);
            Expect(text, ref p, ':');
            Skip(text, ref p);
            int start = p;
            SkipValue(text, ref p);
            result[key] = text.Substring(start, p - start).Trim();
            Skip(text, ref p);
            char c = Peek(text, p++);
            if (c == '}') break;
            if (c != ',') throw new FormatException("ES3: bad file (expected , or })");
        }
        return result;
    }

    static char Peek(string t, int p) => p < t.Length ? t[p] : throw new FormatException("ES3: unexpected end of file");
    static void Skip(string t, ref int p) { while (p < t.Length && char.IsWhiteSpace(t[p])) p++; }
    static void Expect(string t, ref int p, char c) { if (Peek(t, p) != c) throw new FormatException($"ES3: bad file (expected {c})"); p++; }

    static string ReadString(string t, ref int p)
    {
        Expect(t, ref p, '"');
        var sb = new StringBuilder();
        while (true)
        {
            char c = Peek(t, p++);
            if (c == '"') return sb.ToString();
            if (c == '\\') c = Peek(t, p++);
            sb.Append(c);
        }
    }

    static void SkipValue(string t, ref int p)
    {
        int depth = 0;
        while (true)
        {
            char c = Peek(t, p);
            if (c == '"') { ReadString(t, ref p); if (depth == 0) return; continue; }
            if (c == '{' || c == '[') depth++;
            else if (c == '}' || c == ']') { if (depth == 0) return; depth--; if (depth == 0) { p++; return; } }
            else if (c == ',' && depth == 0) return;
            p++;
        }
    }

    static byte[] Encode(byte[] plain, ES3Settings s)
    {
        var data = s.compressionType == CompressionType.Gzip ? CompressBytes(plain) : plain;
        return s.encryptionType == EncryptionType.AES ? Aes(data, s.encryptionPassword, true) : data;
    }

    static byte[] Decode(byte[] stored, ES3Settings s)
    {
        var data = s.encryptionType == EncryptionType.AES ? Aes(stored, s.encryptionPassword, false) : stored;
        return s.compressionType == CompressionType.Gzip ? DecompressBytes(data) : data;
    }

    const int IvSize = 16, PasswordIterations = 100;

    static byte[] Aes(byte[] data, string password, bool encrypt)
    {
        using var aes = System.Security.Cryptography.Aes.Create();
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        byte[] iv = new byte[IvSize];
        if (encrypt) { using var rng = RandomNumberGenerator.Create(); rng.GetBytes(iv); }
        else
        {
            if (data.Length < IvSize) throw new CryptographicException("ES3: data too short");
            Buffer.BlockCopy(data, 0, iv, 0, IvSize);
        }
        using var kdf = new Rfc2898DeriveBytes(password ?? "", iv, PasswordIterations);
        aes.Key = kdf.GetBytes(16);
        aes.IV = iv;
        if (encrypt)
        {
            using var enc = aes.CreateEncryptor();
            var body = enc.TransformFinalBlock(data, 0, data.Length);
            var outp = new byte[IvSize + body.Length];
            Buffer.BlockCopy(iv, 0, outp, 0, IvSize);
            Buffer.BlockCopy(body, 0, outp, IvSize, body.Length);
            return outp;
        }
        using var dec = aes.CreateDecryptor();
        return dec.TransformFinalBlock(data, IvSize, data.Length - IvSize);
    }
}

public class ES3Settings
{
    static ES3Settings _defaultSettings;

    public static ES3Settings defaultSettings
    {
        get
        {
            if (_defaultSettings == null)
            {
                _defaultSettings = new ES3Settings(false);
                var asset = Resources.Load<ES3Defaults>("es3/ES3Defaults");
                if (asset != null && asset.settings != null) asset.settings.CopyInto(_defaultSettings);
            }
            return _defaultSettings;
        }
    }

    public ES3.Location location = ES3.Location.File;
    public string path = "SaveFile.es3";
    public ES3.EncryptionType encryptionType = ES3.EncryptionType.None;
    public ES3.CompressionType compressionType = ES3.CompressionType.None;
    public string encryptionPassword = "password";
    public ES3.Directory directory = ES3.Directory.PersistentDataPath;
    public ES3.Format format = ES3.Format.JSON;
    public bool prettyPrint = true;
    public int bufferSize = 2048;

    ES3Settings(bool _) { }

    public ES3Settings() : this((string)null) { }

    public ES3Settings(string path = null, ES3Settings settings = null)
    {
        (settings ?? defaultSettings).CopyInto(this);
        if (path != null) this.path = path;
    }

    public ES3Settings(string path, ES3.EncryptionType encryptionType, string encryptionPassword, ES3Settings settings = null) : this(path, settings)
    {
        this.encryptionType = encryptionType;
        this.encryptionPassword = encryptionPassword;
    }

    public ES3Settings(ES3.EncryptionType encryptionType, string encryptionPassword) : this(null, encryptionType, encryptionPassword) { }

    public string FullPath
    {
        get
        {
            if (Path.IsPathRooted(path)) return path;
            var root = directory == ES3.Directory.DataPath ? Application.dataPath : Application.persistentDataPath;
            return Path.Combine(root, path);
        }
    }

    internal void CopyInto(ES3Settings s)
    {
        s.location = location; s.path = path; s.encryptionType = encryptionType; s.compressionType = compressionType;
        s.encryptionPassword = encryptionPassword; s.directory = directory; s.format = format;
        s.prettyPrint = prettyPrint; s.bufferSize = bufferSize;
    }
}

// Serialized form of the settings in Resources/es3/ES3Defaults.asset (field names match the asset).
[Serializable]
public class ES3SerializableSettings
{
    public ES3.Location _location;
    public string path = "SaveFile.es3";
    public ES3.EncryptionType encryptionType;
    public ES3.CompressionType compressionType;
    public string encryptionPassword = "password";
    public ES3.Directory directory;
    public ES3.Format format;
    public bool prettyPrint = true;
    public int bufferSize = 2048;
    public bool saveChildren = true;
    public bool postprocessRawCachedData;
    public bool typeChecking = true;
    public bool safeReflection = true;
    public int memberReferenceMode;
    public ES3.ReferenceMode referenceMode = ES3.ReferenceMode.ByRefAndValue;
    public int serializationDepthLimit = 64;
    public string[] assemblyNames = new string[0];

    internal void CopyInto(ES3Settings s)
    {
        s.location = _location; s.path = path; s.encryptionType = encryptionType; s.compressionType = compressionType;
        s.encryptionPassword = encryptionPassword; s.directory = directory; s.format = format;
        s.prettyPrint = prettyPrint; s.bufferSize = bufferSize;
    }
}

// Global class name kept: the asset's m_Script fileID (1068666334) is the hash of "ES3Defaults".
public class ES3Defaults : ScriptableObject
{
    public ES3SerializableSettings settings = new ES3SerializableSettings();
    public bool addMgrToSceneAutomatically;
    public bool autoUpdateReferences = true;
    public bool addAllPrefabsToManager = true;
    public int collectDependenciesDepth = 4;
    public int collectDependenciesTimeout = 10;
    public bool updateReferencesWhenSceneChanges = true;
    public bool updateReferencesWhenSceneIsSaved = true;
    public bool updateReferencesWhenSceneIsOpened = true;
    public string[] referenceFolders = new string[0];
    public bool logDebugInfo;
    public bool logWarnings = true;
    public bool logErrors = true;
}
