using System.Collections.Generic;
using Newtonsoft.Json;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	public class CubequadAnalyticsQueue
	{
		private static readonly JsonSerializerSettings JsonSettings;

		private readonly string path;

		private readonly int maxEvents;

		private List<CubequadSessionEvents> sessions;

		public int EventCount { get; private set; }

		public CubequadAnalyticsQueue(string path, int maxEvents)
		{
		}

		public void Add(CubequadSessionEnvelope envelope, CubequadEvent queuedEvent)
		{
		}

		public CubequadSessionEvents PeekBatch(int maxCount)
		{
			return null;
		}

		public void Remove(CubequadSessionEvents batch)
		{
		}

		public void Clear()
		{
		}

		public void Load()
		{
		}

		public void Save()
		{
		}

		private CubequadSessionEvents FindSession(string session)
		{
			return null;
		}

		private void TrimToCap()
		{
		}

		private bool RemoveOldest(string name)
		{
			return false;
		}
	}
}
