using System.Collections.Generic;
using System.Text;
using TMPro;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public static class FontSafeText
	{
		private static readonly Dictionary<TMP_FontAsset, HashSet<uint>> charactersByFont;

		private static readonly StringBuilder text;

		public static string Make(string source, TMP_FontAsset font)
		{
			return null;
		}

		private static HashSet<uint> GetCharacters(TMP_FontAsset font)
		{
			return null;
		}
	}
}
