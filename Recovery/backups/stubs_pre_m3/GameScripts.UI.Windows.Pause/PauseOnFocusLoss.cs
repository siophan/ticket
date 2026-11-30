using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.SteamService;
using GameScripts.Services.TimeService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using UnityEngine;

namespace GameScripts.UI.Windows.Pause
{
	public class PauseOnFocusLoss : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COpenPause_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public PauseOnFocusLoss _003C_003E4__this;

			public CancellationToken cancellationToken;

			private PausePopup _003Cpause_003E5__2;

			private UniTask<PausePopup>.Awaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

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

		private IUIService uiService;

		private GameStateMachine gameStateMachine;

		private IBugReportService bugReportService;

		private ISteamService steamService;

		private ITimeService timeService;

		private bool isOpening;

		private bool isHoldingTimeUnderBoard;

		private static bool IsGameWindowFocused => false;

		[Inject]
		private void Construct(IUIService uiService, GameStateMachine gameStateMachine, IBugReportService bugReportService, ISteamService steamService, ITimeService timeService)
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		private void PauseGameInPlay()
		{
		}

		private bool IsAnyMenuOpen()
		{
			return false;
		}

		private void HoldTimeUnderBoard()
		{
		}

		private void ReleaseTimeUnderBoard()
		{
		}

		private bool IsOpen<T>(UIElementId id) where T : UIPopup
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COpenPause_003Ed__17))]
		private UniTaskVoid OpenPause(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
