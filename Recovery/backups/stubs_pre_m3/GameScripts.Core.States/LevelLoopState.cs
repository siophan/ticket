using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;

namespace GameScripts.Core.States
{
	public class LevelLoopState : IState, IInjectable
	{
		private IUIService uiFactory;

		private ICameraService cameraService;

		private IInputService inputService;

		private IAudioService audioService;

		private IPlayerProgressService playerProgressService;

		private SoundId LevelMusic => SoundId.None;

		[Inject]
		private void Construct(IUIService uiFactory, ICameraService cameraService, IInputService inputService, IAudioService audioService, IPlayerProgressService playerProgressService)
		{
		}

		public void Enter()
		{
		}

		public void Exit()
		{
		}
	}
}
