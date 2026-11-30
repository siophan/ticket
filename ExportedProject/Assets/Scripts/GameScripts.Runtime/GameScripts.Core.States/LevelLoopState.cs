using GameScripts.Cameras;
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

		// [recovered]
		private SoundId LevelMusic => playerProgressService.PlayerProgress.Vault.IsOpen ? SoundId.VaultMusic : SoundId.GameplayMusic;

		// [recovered]
		[Inject]
		private void Construct(IUIService uiFactory, ICameraService cameraService, IInputService inputService, IAudioService audioService, IPlayerProgressService playerProgressService)
		{
			this.uiFactory = uiFactory;
			this.cameraService = cameraService;
			this.inputService = inputService;
			this.audioService = audioService;
			this.playerProgressService = playerProgressService;
		}

		// [recovered]
		public void Enter()
		{
			audioService.PlayMusic(LevelMusic);
			audioService.Play(SoundId.RoomAmbience);
			uiFactory.HUD.OpenAnimated();
			cameraService.SelectVirtualCamera(VirtualCameraId.Player);
			inputService.EnablePlayerInput();
		}

		// [recovered]
		public void Exit()
		{
			inputService.DisablePlayerInput();
		}
	}
}
