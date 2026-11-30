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

		private void OpenReportsFolder()
		{
		}
	}
}
