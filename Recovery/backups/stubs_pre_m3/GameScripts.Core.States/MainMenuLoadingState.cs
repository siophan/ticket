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

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IUIService uiFactory, IVibrationsService vibrationsService, IAudioService audioService, ILoadingCurtainService loadingCurtainService, ILevelsService levelsService)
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
