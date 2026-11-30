using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class SendReportButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton button;

		[SerializeField]
		private TMP_InputField note;

		[SerializeField]
		private ReportStatusView status;

		private IBugReportService bugReportService;

		private bool isSending;

		// [recovered]
		[Inject]
		private void Construct(IBugReportService bugReportService)
		{
			this.bugReportService = bugReportService;
		}

		// [recovered] interface slot 0 = CanSend; vtable +0x480 = Deactivate
		private void OnEnable()
		{
			button.OnClickUp += SendReport;
			button.OnClickUpInactive += ExplainCannotSend;
			if (!bugReportService.CanSend)
			{
				button.Deactivate();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= SendReport;
			button.OnClickUpInactive -= ExplainCannotSend;
		}

		// [recovered]
		private void SendReport()
		{
			SendReportAsync(this.GetCancellationTokenOnDestroy()).Forget();
		}

		// [recovered] slots 6/7 = SaveReport/SendReport; ShowSending/ShowSent inlined; isSending reset + Activate in finally.
		// [recovered:inferred] catch type assumed System.Exception (handler funclet: ShowSendFailed(ex.Message) + LogWarning)
		private async UniTaskVoid SendReportAsync(CancellationToken cancellationToken)
		{
			isSending = true;
			button.Deactivate();
			status.ShowSending();
			try
			{
				string reportPath = await bugReportService.SaveReport(note.text, cancellationToken);
				await bugReportService.SendReport(reportPath, note.text, cancellationToken);
				status.ShowSent();
			}
			catch (Exception ex)
			{
				status.ShowSendFailed(ex.Message);
				Debug.LogWarning("Sending a bug report failed: " + ex.Message);
			}
			finally
			{
				isSending = false;
				button.Activate();
			}
		}

		// [recovered] status.ShowCannotSend() inlined
		private void ExplainCannotSend()
		{
			status.ShowCannotSend();
		}
	}
}
