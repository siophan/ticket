using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.VibrationsService;
using GameScripts.UI.Windows.FailWindow;

namespace GameScripts.Core.States
{
	public class LevelFailedState : LevelFinishedState
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnterAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LevelFailedState _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<FailWindow>.Awaiter _003C_003Eu__2;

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

		private IVibrationsService vibrationsService;

		private FailWindow failWindow;

		[Inject]
		private void Construct(IVibrationsService vibrationsService)
		{
		}

		[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__3))]
		protected override UniTask EnterAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		protected override void OnExit()
		{
		}

		private void UnsubscribeFromFailWindow()
		{
		}

		private void FailWindowOnContinueClicked()
		{
		}
	}
}
