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
			public SystemLanguage[] SystemLanguages { get; private set; }

			[field: SerializeField]
			public FontFallback[] Fonts { get; private set; }

			public TMP_FontAsset GetFont(TMP_FontAsset gameFont)
			{
				return null;
			}
		}

		[Serializable]
		public class FontConfig
		{
			[field: SerializeField]
			public TMP_FontAsset Font { get; private set; }

			[field: SerializeField]
			public TMP_FontAsset[] Fallbacks { get; private set; }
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
		public LanguageConfig[] Languages { get; private set; }

		[field: SerializeField]
		public FontConfig[] Fonts { get; private set; }

		[field: SerializeField]
		public TMP_FontAsset[] LanguageNameFonts { get; private set; }
	}
}
