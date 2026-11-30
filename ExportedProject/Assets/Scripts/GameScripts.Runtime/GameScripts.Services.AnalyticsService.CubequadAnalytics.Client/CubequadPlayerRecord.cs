using System;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	[Serializable]
	public class CubequadPlayerRecord
	{
		public string PlayerId;

		public string RunId;

		public float RunPlaytimeSeconds;

		public bool RunStartedBeforeAnalytics;
	}
}
