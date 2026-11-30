using System;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	[Serializable]
	public class CubequadBuild
	{
		public string kind;

		public string edition;

		public string version;

		public string buildId;

		public string platform;
	}
}
