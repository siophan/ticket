using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class OpenReportsFolderButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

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
			button.OnClickUp += OpenReportsFolder;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= OpenReportsFolder;
		}

		// [recovered] interface slot 8 = IBugReportService.OpenReportsFolder
		private void OpenReportsFolder()
		{
			bugReportService.OpenReportsFolder();
		}
	}
}
