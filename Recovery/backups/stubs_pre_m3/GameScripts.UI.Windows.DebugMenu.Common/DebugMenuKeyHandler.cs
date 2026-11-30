using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public class DebugMenuKeyHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COpenOverScreenshot_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public DebugMenuKeyHandler _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private UniTask<DebugMenuPopup>.Awaiter _003C_003Eu__2;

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

		private IBugReportService bugReportService;

		private bool isOpening;

		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, IBugReportService bugReportService)
		{
		}

		private void Update()
		{
		}

		private void ToggleMenu()
		{
		}

		[AsyncStateMachine(typeof(_003COpenOverScreenshot_003Ed__7))]
		private UniTaskVoid OpenOverScreenshot(CancellationToken cancellationToken)
		{
			return default;
		}

		private static bool IsTyping()
		{
			return false;
		}
	}
}
