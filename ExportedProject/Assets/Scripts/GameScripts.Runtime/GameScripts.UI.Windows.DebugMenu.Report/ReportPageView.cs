using GameScripts.UI.Windows.DebugMenu.Common;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report
{
	public class ReportPageView : DebugMenuPage
	{
		[SerializeField]
		private LogListView logList;

		[SerializeField]
		private LogDetailsView logDetails;

		// [recovered] PickedEntry getter inlined
		private void OnEnable()
		{
			logList.OnEntryPicked += logDetails.Show;
			if (logList.PickedEntry != null)
			{
				logDetails.Show(logList.PickedEntry);
			}
		}

		// [recovered]
		private void OnDisable()
		{
			logList.OnEntryPicked -= logDetails.Show;
		}
	}
}
