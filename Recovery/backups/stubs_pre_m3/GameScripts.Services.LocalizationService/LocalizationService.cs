using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using TMPro;

namespace GameScripts.Services.LocalizationService
{
	public class LocalizationService : ILocalizationService, IService, IInjectable, ISaveable
	{
		private ISettingsService settingsService;

		private LocalizationConfig config;

		public int LanguageCount => 0;

		public int CurrentLanguage => 0;

		[Inject]
		private void Construct(ISettingsService settingsService, IConfigsProvider configsProvider)
		{
		}

		public void Load()
		{
		}

		public void Initialize()
		{
		}

		public void Save()
		{
		}

		public string GetLanguageName(int language)
		{
			return null;
		}

		private void FollowSetting(SettingId id)
		{
		}

		private void ShowCurrentLanguage()
		{
		}

		private void UseFontsOf(LocalizationConfig.LanguageConfig language)
		{
		}

		private static void UseFallbacks(TMP_FontAsset font, List<TMP_FontAsset> fallbacks)
		{
		}

		private void PutFontsBack()
		{
		}

		private int FindComputerLanguage()
		{
			return 0;
		}
	}
}
