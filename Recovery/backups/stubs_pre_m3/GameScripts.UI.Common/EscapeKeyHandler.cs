using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.Pause;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class EscapeKeyHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COpenPause_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public EscapeKeyHandler _003C_003E4__this;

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

		private IInputService inputService;

		private IUIService uiService;

		private GameStateMachine gameStateMachine;

		private IBugReportService bugReportService;

		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, GameStateMachine gameStateMachine, IBugReportService bugReportService)
		{
		}

		private void Update()
		{
		}

		private void StepBackOrPause()
		{
		}

		private bool CloseTopMenu()
		{
			return false;
		}

		private bool TryClose<T>(UIElementId id) where T : UIPopup
		{
			return false;
		}

		private bool TryCloseUpgradeBoard()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COpenPause_003Ed__10))]
		private UniTaskVoid OpenPause(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
