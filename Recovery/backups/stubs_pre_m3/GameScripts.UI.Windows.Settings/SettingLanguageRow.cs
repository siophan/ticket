using GameScripts.Core.Common;
using GameScripts.Services.LocalizationService;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingLanguageRow : SettingStepperRow
	{
		private ILocalizationService localizationService;

		protected override int ChoiceCount => 0;

		protected override int CurrentChoice => 0;

		[Inject]
		private void Construct(ILocalizationService localizationService)
		{
		}

		protected override string GetChoiceLabel(int choice)
		{
			return null;
		}

		protected override void Select(int choice)
		{
		}
	}
}
