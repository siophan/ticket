using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Services.LocalizationService
{
	public class LocalizationService : ILocalizationService, IService, IInjectable, ISaveable
	{
		private ISettingsService settingsService;

		private LocalizationConfig config;

		// [recovered]
		public int LanguageCount => config.Languages.Length;

		// [recovered]
		public int CurrentLanguage
		{
			get
			{
				double language = Math.Round((double)settingsService.GetValue(SettingId.Language));
				if (language < 0.0)
				{
					return 0;
				}
				return (int)Math.Min(language, config.Languages.Length - 1.0);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(ISettingsService settingsService, IConfigsProvider configsProvider)
		{
			this.settingsService = settingsService;
			config = configsProvider.GetConfig<LocalizationConfig>();
		}

		// [recovered] first-run: pick the language matching the OS language
		public void Load()
		{
			if (settingsService.IsSet(SettingId.Language))
			{
				return;
			}
			settingsService.SetValue(SettingId.Language, FindComputerLanguage());
		}

		// [recovered]
		public void Initialize()
		{
			ShowCurrentLanguage();
			settingsService.OnSettingChanged += FollowSetting;
			Application.quitting += PutFontsBack;
		}

		// [recovered]
		public void Save()
		{
		}

		// [recovered]
		public string GetLanguageName(int language)
		{
			return config.Languages[language].NativeName;
		}

		// [recovered]
		private void FollowSetting(SettingId id)
		{
			if (id == SettingId.Language)
			{
				ShowCurrentLanguage();
			}
		}

		// [recovered]
		private void ShowCurrentLanguage()
		{
			LocalizationConfig.LanguageConfig languageConfig = config.Languages[CurrentLanguage];
			Locale locale = LocalizationSettings.AvailableLocales.GetLocale(languageConfig.Locale);
			if (locale != null)
			{
				UseFontsOf(languageConfig);
				LocalizationSettings.SelectedLocale = locale;
				return;
			}
			Debug.LogError("The Localization settings have no locale " + languageConfig.Locale.Code + " for " + languageConfig.NativeName + ".");
		}

		// [recovered]
		private void UseFontsOf(LocalizationConfig.LanguageConfig language)
		{
			TMP_FontAsset[] allFonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
			foreach (LocalizationConfig.FontConfig fontConfig in config.Fonts)
			{
				List<TMP_FontAsset> fallbacks = new List<TMP_FontAsset>(fontConfig.Fallbacks);
				TMP_FontAsset languageFont = language != null ? language.GetFont(fontConfig.Font) : null;
				if (languageFont != null)
				{
					fallbacks.Add(languageFont);
				}
				fallbacks.AddRange(config.LanguageNameFonts);
				foreach (TMP_FontAsset font in allFonts)
				{
					if (font.name == fontConfig.Font.name)
					{
						UseFallbacks(font, fallbacks);
					}
				}
			}
		}

		// [recovered]
		private static void UseFallbacks(TMP_FontAsset font, List<TMP_FontAsset> fallbacks)
		{
			font.fallbackFontAssetTable = new List<TMP_FontAsset>(fallbacks);
			font.ReadFontAssetDefinition();
			TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, font);
		}

		// [recovered]
		private void PutFontsBack()
		{
			UseFontsOf(null);
		}

		// [recovered]
		private int FindComputerLanguage()
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			for (int i = 0; i < config.Languages.Length; i++)
			{
				if (Array.IndexOf(config.Languages[i].SystemLanguages, systemLanguage) >= 0)
				{
					return i;
				}
			}
			return 0;
		}
	}
}
