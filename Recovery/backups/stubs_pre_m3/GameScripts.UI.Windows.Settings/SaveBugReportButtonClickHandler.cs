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
	public class SaveBugReportButtonClickHandler : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSaveReportAsync_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public SaveBugReportButtonClickHandler _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<string>.Awaiter _003C_003Eu__1;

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

		private void SaveReport()
		{
		}

		[AsyncStateMachine(typeof(_003CSaveReportAsync_003Ed__8))]
		private UniTaskVoid SaveReportAsync(CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
