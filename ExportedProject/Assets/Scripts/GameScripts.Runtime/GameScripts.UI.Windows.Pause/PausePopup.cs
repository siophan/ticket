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
		private void Construct(IInputService inputService, GameStateMachine gameStateMachine, ICameraService cameraService) // [recovered]
		{
			this.inputService = inputService;
			this.gameStateMachine = gameStateMachine;
			depthOfField = cameraService.MainCamera.DepthOfField;
		}

		protected override void OnShow() // [recovered] (IInputService slot 49 = DisablePlayerInput)
		{
			inputService.DisablePlayerInput();
			depthOfField.Show(this);
		}

		protected override void OnHide() // [recovered] (IInputService slot 48 = EnablePlayerInput)
		{
			depthOfField.Hide(this);
			if (gameStateMachine.CurrentState is LevelLoopState)
			{
				inputService.EnablePlayerInput();
			}
		}
	}
}
