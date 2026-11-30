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

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
