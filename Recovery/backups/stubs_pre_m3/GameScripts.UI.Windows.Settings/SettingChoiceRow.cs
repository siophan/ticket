using GameScripts.Services.SettingsService;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingChoiceRow : SettingStepperRow
	{
		protected override int ChoiceCount => 0;

		protected override int CurrentChoice => 0;

		protected override string CurrentLabel => null;

		private bool IsCustomChoice => false;

		protected override string GetChoiceLabel(int choice)
		{
			return null;
		}

		protected override void Select(int choice)
		{
		}

		public override bool Follows(SettingId id)
		{
			return false;
		}
	}
}
