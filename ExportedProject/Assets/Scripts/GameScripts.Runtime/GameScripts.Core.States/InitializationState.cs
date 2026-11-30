using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.EffectsFactory;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.InputService;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SceneLoader;
using GameScripts.Services.TimeService;
using GameScripts.Services.UIService;

namespace GameScripts.Core.States
{
	public class InitializationState : IState, IInjectable
	{
		private GameStateMachine gameStateMachine;

		private ICameraService cameraService;

		private IInputService inputService;

		private IUIService uiService;

		private IEffectsFactory effectsFactory;

		private ILoadingCurtainService loadingCurtainService;

		private IGraphicsSettingsService graphicsSettingsService;

		private ISceneLoader sceneLoader;

		private IConfigsProvider configsProvider;

		private ICurrencyService currencyService;

		private IPlayerProgressService playerProgressService;

		private IAudioService audioService;

		private IAnalyticsService analyticsService;

		private ITimeService timeService;

		// [recovered]
		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ICameraService cameraService, IInputService inputService, IUIService uiFactory, IEffectsFactory effectsFactory, ILoadingCurtainService loadingCurtainService, IGraphicsSettingsService graphicsSettingsService, ISceneLoader sceneLoader, IConfigsProvider configsProvider, ICurrencyService currencyService, IPlayerProgressService playerProgressService, IAudioService audioService, IAnalyticsService analyticsService, ITimeService timeService)
		{
			this.gameStateMachine = gameStateMachine;
			this.cameraService = cameraService;
			this.inputService = inputService;
			uiService = uiFactory;
			this.effectsFactory = effectsFactory;
			this.loadingCurtainService = loadingCurtainService;
			this.graphicsSettingsService = graphicsSettingsService;
			this.sceneLoader = sceneLoader;
			this.configsProvider = configsProvider;
			this.currencyService = currencyService;
			this.playerProgressService = playerProgressService;
			this.audioService = audioService;
			this.analyticsService = analyticsService;
			this.timeService = timeService;
		}

		// [recovered] runs once, right after the Initial scene is loaded.
		public void Enter()
		{
			timeService.PlayNormalTime();
			loadingCurtainService.Show();
			cameraService.Initialize();
			currencyService.Initialize();
			graphicsSettingsService.Initialize();
			inputService.Initialize();
			analyticsService.Initialize();
			InitializeAsyncServices().Forget();
		}

		// [recovered]
		public void Exit()
		{
			inputService.EnableUIInput();
		}

		// [recovered]
		private async UniTaskVoid InitializeAsyncServices()
		{
			await UniTask.WhenAll(audioService.Initialize(), effectsFactory.Initialize(), uiService.Initialize());
			LoadMainScene();
		}

		// [recovered]
		private void LoadMainScene()
		{
			inputService.DisableUIInput();
			sceneLoader.LoadMainSceneAsync(null, TryLoadNextState);
		}

		// [recovered] GameConfig.UseMainMenu decides whether the game boots into the menu or straight into the level.
		private void TryLoadNextState()
		{
			if (configsProvider.GetConfig<GameConfig>().UseMainMenu)
			{
				gameStateMachine.Enter<MainMenuLoadingState>();
			}
			else
			{
				gameStateMachine.Enter<LevelLoadingState>();
			}
		}
	}
}
