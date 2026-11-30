using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class CrashReportOffer : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COffer_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public CrashReportOffer _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<CrashReportPopup>.Awaiter _003C_003Eu__1;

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

		private IBugReportService bugReportService;

		private IUIService uiService;

		private GameStateMachine gameStateMachine;

		private bool isOffered;

		[Inject]
		private void Construct(IBugReportService bugReportService, IUIService uiService, GameStateMachine gameStateMachine)
		{
		}

		private void Update()
		{
		}

		private bool IsTimeToOffer()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COffer_003Ed__7))]
		private UniTaskVoid Offer(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
