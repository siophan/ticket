using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.BugReports
{
	[CreateAssetMenu(fileName = "BugReportsConfig", menuName = "Configs/BugReportsConfig")]
	public class BugReportsConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public string ReportEndpointUrl { get; private set; } = "https://cubequad.net/analytics/php/report.php"; // [recovered]

		[field: SerializeField]
		public int ReportsKept { get; private set; } = 20; // [recovered]

		[field: SerializeField]
		public int ScreenshotQuality { get; private set; } = 80; // [recovered]

		[field: SerializeField]
		public int LogTailKilobytes { get; private set; } = 3072; // [recovered]

		[field: SerializeField]
		public int SummaryProblemCount { get; private set; } = 20; // [recovered]
	}
}
