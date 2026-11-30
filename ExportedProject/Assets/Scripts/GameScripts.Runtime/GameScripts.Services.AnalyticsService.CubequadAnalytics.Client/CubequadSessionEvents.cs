using System;
using System.Collections.Generic;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	[Serializable]
	public class CubequadSessionEvents
	{
		public CubequadSessionEnvelope envelope;

		public List<CubequadEvent> events = new List<CubequadEvent>(); // [recovered]
	}
}
