using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.TutorialService;

namespace GameScripts.Core.States
{
	public class LevelPreparationState : AsyncState
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnterAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LevelPreparationState _003C_003E4__this;

			public CancellationToken cancellationToken;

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

		private ILoadingCurtainService loadingCurtainService;

		private ILevelsService levelsService;

		private ITutorialService tutorialService;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ILoadingCurtainService loadingCurtainService, ILevelsService levelsService, ITutorialService tutorialService)
		{
		}

		[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__5))]
		protected override UniTask EnterAsync(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
