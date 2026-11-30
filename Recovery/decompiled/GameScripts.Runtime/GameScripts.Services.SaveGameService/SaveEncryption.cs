using System;
using System.IO;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Services.SaveGameService;

public static class SaveEncryption
{
	private const string Password = "IBLtrm07MURvBlPB6BIZhkhrLDpramfE";

	private const string SaveFilePattern = "*.es3";

	private static void ApplyBeforeAnySaveLoads()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj = default;
		if (obj == null)
		{
			ES3Settings defaultSettings = ES3Settings.defaultSettings;
			defaultSettings.encryptionType = ES3.EncryptionType.AES;
			defaultSettings.encryptionPassword = "IBLtrm07MURvBlPB6BIZhkhrLDpramfE";
			Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 84 Invalid \"Jump target not found in method: 0x1806B35B0\"");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 88 Invalid \"Jump target not found in method: 0x1806B35B0\"");
		throw new NullReferenceException();
	}

	public static void DecryptAllSaves()
	{
		RewriteAllSaves(ES3.EncryptionType.None);
	}

	private static void RewriteAllSaves(ES3.EncryptionType wanted)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_006c: Expected Obj, but got I4
		//IL_0075: Expected Obj, but got I4
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		//IL_00b5: Expected Obj, but got I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		string persistentDataPath = Application.persistentDataPath;
		if (!Directory.Exists(persistentDataPath))
		{
			return;
		}
		string[] files = Directory.GetFiles(persistentDataPath, "*.es3", SearchOption.TopDirectoryOnly);
		object obj = files + 32;
		object obj2 = 0;
		object obj3 = 0;
		ES3Settings settings2 = default;
		bool encryptionType = default;
		while ((nint)obj3 < files.Length)
		{
			ES3Settings settings = new ES3Settings((string)obj, wanted, "IBLtrm07MURvBlPB6BIZhkhrLDpramfE", settings2);
			if (!CanRead(settings))
			{
				ES3Settings settings3 = new ES3Settings((string)obj, encryptionType ? ES3.EncryptionType.AES : ES3.EncryptionType.None, "IBLtrm07MURvBlPB6BIZhkhrLDpramfE", settings2);
				object obj4 = wanted - 1;
				bool flag = obj4 == null;
				encryptionType = !flag;
				if (CanRead(settings3))
				{
					byte[] bytes = ES3.LoadRawBytes(settings3);
					ES3.SaveRaw(bytes, settings);
					obj2++;
					obj += 8;
					obj3 = obj2;
					continue;
				}
				string fileName = Path.GetFileName((string)obj);
				string message = "Save " + fileName + " reads neither encrypted nor plain, so it's left as it is.";
				Debug.LogWarning(message);
			}
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}

	private static void Rewrite(string path, ES3.EncryptionType wanted)
	{
		//IL_003b: Expected Obj, but got I4
		ES3Settings settings2 = default;
		ES3Settings settings = new ES3Settings(path, wanted, "IBLtrm07MURvBlPB6BIZhkhrLDpramfE", settings2);
		if (!CanRead(settings))
		{
			bool encryptionType = default;
			ES3Settings settings3 = new ES3Settings(path, encryptionType ? ES3.EncryptionType.AES : ES3.EncryptionType.None, "IBLtrm07MURvBlPB6BIZhkhrLDpramfE", settings2);
			object obj = wanted - 1;
			bool flag = obj == null;
			encryptionType = !flag;
			if (CanRead(settings3))
			{
				byte[] bytes = ES3.LoadRawBytes(settings3);
				ES3.SaveRaw(bytes, settings);
			}
			else
			{
				string fileName = Path.GetFileName(path);
				string message = "Save " + fileName + " reads neither encrypted nor plain, so it's left as it is.";
				Debug.LogWarning(message);
			}
		}
	}

	private static bool CanRead(ES3Settings settings)
	{
		string[] keys = ES3.GetKeys(settings);
		return true;
	}
}
