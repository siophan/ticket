using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.UIService;
using GameScripts.Services.VibrationsService;

namespace GameScripts.Core.States
{
	public class MainMenuLoadingState : IState, IInjectable
	{
		private GameStateMachine gameStateMachine;

		private IUIService uiFactory;

		private ILoadingCurtainService loadingCurtainService;

		private ILevelsService levelsService;

		// [recovered]
		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IUIService uiFactory, IVibrationsService vibrationsService, IAudioService audioService, ILoadingCurtainService loadingCurtainService, ILevelsService levelsService)
		{
			this.gameStateMachine = gameStateMachine;
			this.uiFactory = uiFactory;
			this.loadingCurtainService = loadingCurtainService;
			this.levelsService = levelsService;
		}

		// [recovered] returning from a level: drop it (not awaited), hide curtain, go to menu.
		public void Enter()
		{
			levelsService.DestroyCurrentLevel();
			loadingCurtainService.Hide();
			gameStateMachine.Enter<MainMenuState>();
		}

		public void Exit()
		{
		}
	}
}
