using System.Collections.Generic;
using System.Text;
using TMPro;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public static class FontSafeText
	{
		private static readonly Dictionary<TMP_FontAsset, HashSet<uint>> charactersByFont = new Dictionary<TMP_FontAsset, HashSet<uint>>();

		private static readonly StringBuilder text = new StringBuilder();

		// [recovered] drops '\r', keeps '\t'/'\n', replaces glyphs missing from the font (and fallbacks) with '?'
		public static string Make(string source, TMP_FontAsset font)
		{
			HashSet<uint> characters = GetCharacters(font);
			text.Clear();
			foreach (char c in source)
			{
				if (c == '\r')
				{
					continue;
				}
				if (c == '\t' || c == '\n')
				{
					text.Append(c);
				}
				else
				{
					text.Append(characters.Contains(c) ? c : '?');
				}
			}
			return text.ToString();
		}

		// [recovered]
		private static HashSet<uint> GetCharacters(TMP_FontAsset font)
		{
			if (charactersByFont.TryGetValue(font, out HashSet<uint> characters))
			{
				return characters;
			}
			characters = new HashSet<uint>(font.characterLookupTable.Keys);
			if (font.fallbackFontAssetTable != null)
			{
				for (int i = 0; i < font.fallbackFontAssetTable.Count; i++)
				{
					if ((bool)font.fallbackFontAssetTable[i])
					{
						characters.UnionWith(font.fallbackFontAssetTable[i].characterLookupTable.Keys);
					}
				}
			}
			charactersByFont[font] = characters;
			return characters;
		}
	}
}
