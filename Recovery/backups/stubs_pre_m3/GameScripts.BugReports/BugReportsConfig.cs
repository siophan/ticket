using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.BugReports
{
	[CreateAssetMenu(fileName = "BugReportsConfig", menuName = "Configs/BugReportsConfig")]
	public class BugReportsConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public string ReportEndpointUrl { get; private set; }

		[field: SerializeField]
		public int ReportsKept { get; private set; }

		[field: SerializeField]
		public int ScreenshotQuality { get; private set; }

		[field: SerializeField]
		public int LogTailKilobytes { get; private set; }

		[field: SerializeField]
		public int SummaryProblemCount { get; private set; }
	}
}
