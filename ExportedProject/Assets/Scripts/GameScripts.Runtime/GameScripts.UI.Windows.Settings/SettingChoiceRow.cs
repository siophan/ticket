using GameScripts.Services.SettingsService;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingChoiceRow : SettingStepperRow
	{
		// [recovered]
		protected override int ChoiceCount => Config.ChoiceLabels.Length;

		// [recovered]
		protected override int CurrentChoice => SettingsService.GetChoice(Id);

		// [recovered]
		protected override string CurrentLabel
		{
			get
			{
				if (IsCustomChoice)
				{
					return Config.CustomChoiceLabel.GetLocalizedString();
				}
				return base.CurrentLabel;
			}
		}

		// [recovered]
		private bool IsCustomChoice => !Config.CustomChoiceLabel.IsEmpty && SettingsService.HasChoiceSettingsChanged(Id);

		// [recovered]
		protected override string GetChoiceLabel(int choice)
		{
			return Config.ChoiceLabels[choice].GetLocalizedString();
		}

		// [recovered]
		protected override void Select(int choice)
		{
			SettingsService.SelectChoice(Id, choice);
		}

		// [recovered]
		public override bool Follows(SettingId id)
		{
			if (id == Id)
			{
				return true;
			}
			return Config.SetsOtherSettings(id);
		}
	}
}
