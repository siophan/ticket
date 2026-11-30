using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class SendBugReportButtonClickHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendReportAsync_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public SendBugReportButtonClickHandler _003C_003E4__this;

			public string noteText;

			public CancellationToken cancellationToken;

			private UniTask<string>.Awaiter _003C_003Eu__1;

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

		[SerializeField]
		private CubequadButton button;

		[SerializeField]
		private TMP_InputField note;

		[SerializeField]
		private BugReportStatusView status;

		private IBugReportService bugReportService;

		private bool isSending;

		private bool wasSent;

		[Inject]
		private void Construct(IBugReportService bugReportService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void SendReport()
		{
		}

		[AsyncStateMachine(typeof(_003CSendReportAsync_003Ed__10))]
		private UniTaskVoid SendReportAsync(string noteText, CancellationToken cancellationToken)
		{
			return default;
		}

		private void ExplainWhyInactive()
		{
		}
	}
}
