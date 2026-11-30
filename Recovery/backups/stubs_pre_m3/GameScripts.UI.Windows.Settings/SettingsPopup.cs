using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using GameScripts.UI.Popups;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingsPopup : UIPopup
	{
		private ISettingsService settingsService;

		private bool hasUnsavedChanges;

		[Inject]
		private void Construct(ISettingsService settingsService)
		{
		}

		protected override void OnShow()
		{
		}

		protected override void OnHide()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void StopNotingChanges()
		{
		}

		private void NoteUnsavedChange(SettingId id)
		{
		}

		private void NoteUnsavedChange()
		{
		}

		private void SaveUnsavedChanges()
		{
		}
	}
}
