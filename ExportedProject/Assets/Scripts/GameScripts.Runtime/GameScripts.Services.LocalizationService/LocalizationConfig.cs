using System;
using GameScripts.Services.ConfigsProvider;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Services.LocalizationService
{
	[CreateAssetMenu(fileName = "LocalizationConfig", menuName = "Configs/LocalizationConfig")]
	public class LocalizationConfig : ScriptableObject, IConfig
	{
		[Serializable]
		public class LanguageConfig
		{
			[field: SerializeField]
			public LocaleIdentifier Locale { get; private set; }

			[field: SerializeField]
			public string NativeName { get; private set; }

			[field: SerializeField]
			public SystemLanguage[] SystemLanguages { get; private set; } = Array.Empty<SystemLanguage>();

			[field: SerializeField]
			public FontFallback[] Fonts { get; private set; } = Array.Empty<FontFallback>();

			// [recovered]
			public TMP_FontAsset GetFont(TMP_FontAsset gameFont)
			{
				foreach (FontFallback fontFallback in Fonts)
				{
					if (fontFallback.Font == gameFont)
					{
						return fontFallback.Fallback;
					}
				}
				return null;
			}
		}

		[Serializable]
		public class FontConfig
		{
			[field: SerializeField]
			public TMP_FontAsset Font { get; private set; }

			[field: SerializeField]
			public TMP_FontAsset[] Fallbacks { get; private set; } = Array.Empty<TMP_FontAsset>();
		}

		[Serializable]
		public class FontFallback
		{
			[field: SerializeField]
			public TMP_FontAsset Font { get; private set; }

			[field: SerializeField]
			public TMP_FontAsset Fallback { get; private set; }
		}

		[field: SerializeField]
		public LanguageConfig[] Languages { get; private set; } = Array.Empty<LanguageConfig>();

		[field: SerializeField]
		public FontConfig[] Fonts { get; private set; } = Array.Empty<FontConfig>();

		[field: SerializeField]
		public TMP_FontAsset[] LanguageNameFonts { get; private set; } = Array.Empty<TMP_FontAsset>();
	}
}
