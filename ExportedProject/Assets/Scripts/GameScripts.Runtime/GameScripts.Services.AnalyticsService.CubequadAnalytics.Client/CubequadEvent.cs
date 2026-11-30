using System;
using System.Collections.Generic;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	[Serializable]
	public class CubequadEvent
	{
		public long seq;

		public long t;

		public string run;

		public string name;

		public long pt;

		public Dictionary<string, object> p;
	}
}
