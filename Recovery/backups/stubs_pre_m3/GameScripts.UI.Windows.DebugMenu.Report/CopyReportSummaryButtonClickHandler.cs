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

		private void CopySummary()
		{
		}
	}
}
