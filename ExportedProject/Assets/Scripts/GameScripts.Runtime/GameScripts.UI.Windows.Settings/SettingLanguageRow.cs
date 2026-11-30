using GameScripts.Core.Common;
using GameScripts.Services.LocalizationService;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingLanguageRow : SettingStepperRow
	{
		private ILocalizationService localizationService;

		// [recovered]
		protected override int ChoiceCount => localizationService.LanguageCount;

		// [recovered]
		protected override int CurrentChoice => localizationService.CurrentLanguage;

		// [recovered]
		[Inject]
		private void Construct(ILocalizationService localizationService)
		{
			this.localizationService = localizationService;
		}

		// [recovered]
		protected override string GetChoiceLabel(int choice)
		{
			return localizationService.GetLanguageName(choice);
		}

		// [recovered]
		protected override void Select(int choice)
		{
			SettingsService.SetValue(Id, choice);
		}
	}
}
