using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.UI.Popups;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public abstract class OverlayPopup : UIPopup
	{
		private IInputService inputService;

		private bool hadPlayerInput;

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService)
		{
			this.inputService = inputService;
		}

		// [recovered] interface slots 26/49 = IsPlayerInputEnabled / DisablePlayerInput
		protected override void OnShow()
		{
			hadPlayerInput = inputService.IsPlayerInputEnabled;
			inputService.DisablePlayerInput();
		}

		// [recovered] interface slot 48 = EnablePlayerInput
		protected override void OnHide()
		{
			if (hadPlayerInput)
			{
				hadPlayerInput = false;
				inputService.EnablePlayerInput();
			}
		}
	}
}
