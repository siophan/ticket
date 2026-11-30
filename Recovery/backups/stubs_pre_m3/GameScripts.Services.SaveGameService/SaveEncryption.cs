using UnityEngine;

namespace GameScripts.Services.SaveGameService
{
	public static class SaveEncryption
	{
		private const string Password = "IBLtrm07MURvBlPB6BIZhkhrLDpramfE";

		private const string SaveFilePattern = "*.es3";

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void ApplyBeforeAnySaveLoads()
		{
		}

		public static void DecryptAllSaves()
		{
		}

		private static void RewriteAllSaves(ES3.EncryptionType wanted)
		{
		}

		private static void Rewrite(string path, ES3.EncryptionType wanted)
		{
		}

		private static bool CanRead(ES3Settings settings)
		{
			return false;
		}
	}
}
