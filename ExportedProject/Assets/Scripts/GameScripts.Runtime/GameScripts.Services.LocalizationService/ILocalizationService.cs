using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.LocalizationService
{
	public interface ILocalizationService : IService, IInjectable
	{
		int LanguageCount { get; }

		int CurrentLanguage { get; }

		void Initialize();

		string GetLanguageName(int language);
	}
}
