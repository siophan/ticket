using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;

namespace GameScripts.Core.States
{
	public abstract class LevelFinishedState : AsyncState
	{
		protected GameStateMachine gameStateMachine;

		protected IConfigsProvider configsProvider;

		protected IUIService uiFactory;

		protected IPlayerProgressService playerProgressService;

		protected ILevelsService levelsService;

		// [recovered]
		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IConfigsProvider configsProvider, IUIService uiFactory, IPlayerProgressService playerProgressService, ILevelsService levelsService)
		{
			this.gameStateMachine = gameStateMachine;
			this.configsProvider = configsProvider;
			this.uiFactory = uiFactory;
			this.playerProgressService = playerProgressService;
			this.levelsService = levelsService;
		}

		// [recovered]
		protected override async UniTask EnterAsync(CancellationToken cancellationToken)
		{
			VignetteView vignette = await uiFactory.GetUIElement<VignetteView>(UIElementId.Vignette).AttachExternalCancellation(cancellationToken);
			vignette.HideAll();
			SetPlayedFirstTime();
		}

		// [recovered]
		protected void TryLoadNextState()
		{
			if (!configsProvider.GetConfig<GameConfig>().UseMainMenu)
			{
				gameStateMachine.Enter<LevelLoadingState>();
			}
			else
			{
				gameStateMachine.Enter<MainMenuLoadingState>();
			}
		}

		// [recovered]
		protected void TryRestartLevel()
		{
			gameStateMachine.GetState<LevelLoadingState>().CurrentLevelLoadingAction = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
			gameStateMachine.Enter<LevelLoadingState>();
		}

		// [recovered]
		private void SetPlayedFirstTime()
		{
			playerProgressService.PlayerProgress.IsPlayedFirstTime = true;
		}
	}
}
