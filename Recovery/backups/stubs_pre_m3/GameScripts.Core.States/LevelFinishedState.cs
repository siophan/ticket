using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;

namespace GameScripts.Core.States
{
	public abstract class LevelFinishedState : AsyncState
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnterAsync_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LevelFinishedState _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<GameScripts.UI.Common.VignetteView>.Awaiter _003C_003Eu__1;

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

		protected GameStateMachine gameStateMachine;

		protected IConfigsProvider configsProvider;

		protected IUIService uiFactory;

		protected IPlayerProgressService playerProgressService;

		protected ILevelsService levelsService;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IConfigsProvider configsProvider, IUIService uiFactory, IPlayerProgressService playerProgressService, ILevelsService levelsService)
		{
		}

		[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__6))]
		protected override UniTask EnterAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		protected void TryLoadNextState()
		{
		}

		protected void TryRestartLevel()
		{
		}

		private void SetPlayedFirstTime()
		{
		}
	}
}
