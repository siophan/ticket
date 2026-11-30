using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Endings;
using GameScripts.Services.TimeService;
using GameScripts.TicketRooms;

namespace GameScripts.Core.States
{
	public class LevelCompletedState : LevelFinishedState
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnterAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LevelCompletedState _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CShowDemoEnd_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LevelCompletedState _003C_003E4__this;

			public CancellationToken cancellationToken;

			private TicketRoom _003Croom_003E5__2;

			private int _003CleftCount_003E5__3;

			private UniTask<DemoEndPopup>.Awaiter _003C_003Eu__1;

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

		private ITimeService timeService;

		private DemoEndPopup demoEndPopup;

		private bool isTimePaused;

		[Inject]
		private void Construct(ITimeService timeService)
		{
		}

		[AsyncStateMachine(typeof(_003CEnterAsync_003Ed__4))]
		protected override UniTask EnterAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		protected override void OnExit()
		{
		}

		[AsyncStateMachine(typeof(_003CShowDemoEnd_003Ed__6))]
		private UniTask ShowDemoEnd(CancellationToken cancellationToken)
		{
			return default;
		}

		private void HideDemoEnd()
		{
		}

		private void ResumeTime()
		{
		}
	}
}
