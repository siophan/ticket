using System;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	[Serializable]
	public class CubequadMachineRecord
	{
		public string InstallId;

		public string LastSessionId;

		public bool LastSessionEnded;
	}
}
