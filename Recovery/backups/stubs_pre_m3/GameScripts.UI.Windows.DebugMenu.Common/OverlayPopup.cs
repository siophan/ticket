using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.UI.Popups;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public abstract class OverlayPopup : UIPopup
	{
		private IInputService inputService;

		private bool hadPlayerInput;

		[Inject]
		private void Construct(IInputService inputService)
		{
		}

		protected override void OnShow()
		{
		}

		protected override void OnHide()
		{
		}
	}
}
