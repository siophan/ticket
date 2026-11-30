using System;
using System.IO;
using UnityEngine;

namespace GameScripts.Services.SaveGameService
{
	public static class SaveEncryption
	{
		private const string Password = "IBLtrm07MURvBlPB6BIZhkhrLDpramfE";

		private const string SaveFilePattern = "*.es3";

		// [recovered] player builds: AES-encrypt every save (and ES3 default settings); editor: keep/convert saves to plain text.
		// The editor check is [recovered:inferred]: the binary calls a getter folded to "return false" in the player, most likely Application.isEditor.
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void ApplyBeforeAnySaveLoads()
		{
			if (Application.isEditor)
			{
				RewriteAllSaves(ES3.EncryptionType.None);
				return;
			}
			ES3Settings defaultSettings = ES3Settings.defaultSettings;
			defaultSettings.encryptionType = ES3.EncryptionType.AES;
			defaultSettings.encryptionPassword = Password;
			RewriteAllSaves(ES3.EncryptionType.AES);
		}

		// [recovered]
		public static void DecryptAllSaves()
		{
			RewriteAllSaves(ES3.EncryptionType.None);
		}

		// [recovered]
		private static void RewriteAllSaves(ES3.EncryptionType wanted)
		{
			string persistentDataPath = Application.persistentDataPath;
			if (Directory.Exists(persistentDataPath))
			{
				string[] files = Directory.GetFiles(persistentDataPath, SaveFilePattern, SearchOption.TopDirectoryOnly);
				for (int i = 0; i < files.Length; i++)
				{
					Rewrite(files[i], wanted);
				}
			}
		}

		// [recovered] a file already readable with the wanted encryption is left alone; otherwise it is converted from the other mode.
		private static void Rewrite(string path, ES3.EncryptionType wanted)
		{
			ES3Settings settings = new ES3Settings(path, wanted, Password, null);
			if (CanRead(settings))
			{
				return;
			}
			ES3Settings settings2 = new ES3Settings(path, (wanted != ES3.EncryptionType.AES) ? ES3.EncryptionType.AES : ES3.EncryptionType.None, Password, null);
			if (CanRead(settings2))
			{
				ES3.SaveRaw(ES3.LoadRawBytes(settings2), settings);
			}
			else
			{
				Debug.LogWarning("Save " + Path.GetFileName(path) + " reads neither encrypted nor plain, so it's left as it is.");
			}
		}

		// [recovered]
		private static bool CanRead(ES3Settings settings)
		{
			try
			{
				ES3.GetKeys(settings);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}
}
