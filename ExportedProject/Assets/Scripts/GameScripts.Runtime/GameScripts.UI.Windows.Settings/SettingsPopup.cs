using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using GameScripts.UI.Popups;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingsPopup : UIPopup
	{
		private ISettingsService settingsService;

		private bool hasUnsavedChanges;

		// [recovered] ctor initializer; the original also set the base's private
		// scaleAnimationMultiplier = 1.1f, which is not reachable from here.
		public SettingsPopup()
		{
			animationDuration = 0.2f;
		}

		// [recovered]
		[Inject]
		private void Construct(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
		}

		// [recovered]
		protected override void OnShow()
		{
			settingsService.OnSettingChanged += NoteUnsavedChange;
			settingsService.OnKeyBindingsChanged += NoteUnsavedChange;
		}

		// [recovered]
		protected override void OnHide()
		{
			StopNotingChanges();
			SaveUnsavedChanges();
		}

		// [recovered]
		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (settingsService != null)
			{
				StopNotingChanges();
			}
		}

		// [recovered]
		private void StopNotingChanges()
		{
			settingsService.OnSettingChanged -= NoteUnsavedChange;
			settingsService.OnKeyBindingsChanged -= NoteUnsavedChange;
		}

		// [recovered]
		private void NoteUnsavedChange(SettingId id)
		{
			hasUnsavedChanges = true;
		}

		// [recovered]
		private void NoteUnsavedChange()
		{
			hasUnsavedChanges = true;
		}

		// [recovered]
		private void SaveUnsavedChanges()
		{
			if (hasUnsavedChanges)
			{
				hasUnsavedChanges = false;
				settingsService.Save();
			}
		}
	}
}
