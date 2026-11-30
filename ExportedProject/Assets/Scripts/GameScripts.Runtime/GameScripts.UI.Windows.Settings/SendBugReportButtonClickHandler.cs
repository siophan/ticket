using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class SendBugReportButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton button;

		[SerializeField]
		private TMP_InputField note;

		[SerializeField]
		private BugReportStatusView status;

		private IBugReportService bugReportService;

		private bool isSending;

		private bool wasSent;

		// [recovered]
		[Inject]
		private void Construct(IBugReportService bugReportService)
		{
			this.bugReportService = bugReportService;
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += SendReport;
			button.OnClickUpInactive += ExplainWhyInactive;
			wasSent = false;
			if (!isSending && bugReportService.CanSend)
			{
				button.Activate();
			}
			else
			{
				button.Deactivate();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= SendReport;
			button.OnClickUpInactive -= ExplainWhyInactive;
		}

		// [recovered]
		private void SendReport()
		{
			SendReportAsync(note.text, this.GetCancellationTokenOnDestroy()).Forget();
		}

		// [recovered] IBugReportService slots 6/7 = SaveReport/SendReport; ShowX calls were inlined;
		// finally: isSending = false, re-activate unless already sent or sending is unavailable.
		// [recovered:inferred] catch type assumed System.Exception (handler: ShowSendFailed + LogWarning; literal found in metadata)
		private async UniTaskVoid SendReportAsync(string noteText, CancellationToken cancellationToken)
		{
			isSending = true;
			button.Deactivate();
			status.ShowSending();
			try
			{
				string reportPath = await bugReportService.SaveReport(noteText, cancellationToken);
				await bugReportService.SendReport(reportPath, noteText, cancellationToken);
				wasSent = true;
				note.text = string.Empty;
				status.ShowSent();
			}
			catch (Exception exception)
			{
				status.ShowSendFailed();
				Debug.LogWarning("Sending a bug report failed: " + exception.Message);
			}
			finally
			{
				isSending = false;
				if (!wasSent && bugReportService.CanSend)
				{
					button.Activate();
				}
			}
		}

		// [recovered]
		private void ExplainWhyInactive()
		{
			if (isSending)
			{
				return;
			}
			if (bugReportService.CanSend)
			{
				if (wasSent)
				{
					status.ShowSent();
				}
				return;
			}
			status.ShowCannotSend();
		}
	}
}
