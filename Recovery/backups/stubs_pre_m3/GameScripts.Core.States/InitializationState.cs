using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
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
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitializeAsyncServices_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public InitializationState _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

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

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ICameraService cameraService, IInputService inputService, IUIService uiFactory, IEffectsFactory effectsFactory, ILoadingCurtainService loadingCurtainService, IGraphicsSettingsService graphicsSettingsService, ISceneLoader sceneLoader, IConfigsProvider configsProvider, ICurrencyService currencyService, IPlayerProgressService playerProgressService, IAudioService audioService, IAnalyticsService analyticsService, ITimeService timeService)
		{
		}

		public void Enter()
		{
		}

		public void Exit()
		{
		}

		[AsyncStateMachine(typeof(_003CInitializeAsyncServices_003Ed__17))]
		private UniTaskVoid InitializeAsyncServices()
		{
			return default;
		}

		private void LoadMainScene()
		{
		}

		private void TryLoadNextState()
		{
		}
	}
}
