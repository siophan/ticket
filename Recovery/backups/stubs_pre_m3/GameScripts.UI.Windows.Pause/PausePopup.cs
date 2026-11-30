using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.UI.Popups;

namespace GameScripts.UI.Windows.Pause
{
	public class PausePopup : UIPopup
	{
		private IInputService inputService;

		private GameStateMachine gameStateMachine;

		private CameraDepthOfField depthOfField;

		[Inject]
		private void Construct(IInputService inputService, GameStateMachine gameStateMachine, ICameraService cameraService)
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
