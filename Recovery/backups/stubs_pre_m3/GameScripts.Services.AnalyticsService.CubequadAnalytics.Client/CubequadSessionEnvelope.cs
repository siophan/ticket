using System;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	[Serializable]
	public class CubequadSessionEnvelope
	{
		public string player;

		public string install;

		public string session;

		public int tzMinutes;

		public CubequadBuild build;
	}
}
