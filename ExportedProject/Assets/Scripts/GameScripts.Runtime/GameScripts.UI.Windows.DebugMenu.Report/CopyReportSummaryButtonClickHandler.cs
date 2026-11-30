using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class CopyReportSummaryButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private TMP_InputField note;

		[SerializeField]
		private ReportStatusView status;

		private IBugReportService bugReportService;

		// [recovered]
		[Inject]
		private void Construct(IBugReportService bugReportService)
		{
			this.bugReportService = bugReportService;
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += CopySummary;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= CopySummary;
		}

		// [recovered] interface slot 5 = IBugReportService.WriteSummary; status.ShowCopied() inlined
		private void CopySummary()
		{
			GUIUtility.systemCopyBuffer = bugReportService.WriteSummary(note.text);
			status.ShowCopied();
		}
	}
}
