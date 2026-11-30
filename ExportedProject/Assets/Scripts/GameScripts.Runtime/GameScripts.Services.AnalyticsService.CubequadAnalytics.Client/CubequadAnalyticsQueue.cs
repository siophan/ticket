using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	public class CubequadAnalyticsQueue
	{
		// [recovered]
		private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		};

		private readonly string path;

		private readonly int maxEvents;

		private List<CubequadSessionEvents> sessions = new List<CubequadSessionEvents>(); // [recovered]

		public int EventCount { get; private set; }

		// [recovered]
		public CubequadAnalyticsQueue(string path, int maxEvents)
		{
			this.path = path;
			this.maxEvents = maxEvents;
		}

		// [recovered]
		public void Add(CubequadSessionEnvelope envelope, CubequadEvent queuedEvent)
		{
			CubequadSessionEvents cubequadSessionEvents = FindSession(envelope.session);
			if (cubequadSessionEvents == null)
			{
				cubequadSessionEvents = new CubequadSessionEvents
				{
					envelope = envelope
				};
				sessions.Add(cubequadSessionEvents);
			}
			cubequadSessionEvents.events.Add(queuedEvent);
			EventCount++;
			TrimToCap();
		}

		// [recovered]
		public CubequadSessionEvents PeekBatch(int maxCount)
		{
			for (int i = 0; i < sessions.Count; i++)
			{
				CubequadSessionEvents cubequadSessionEvents = sessions[i];
				if (cubequadSessionEvents.events.Count != 0)
				{
					int count = System.Math.Min(maxCount, cubequadSessionEvents.events.Count);
					return new CubequadSessionEvents
					{
						envelope = cubequadSessionEvents.envelope,
						events = cubequadSessionEvents.events.GetRange(0, count)
					};
				}
			}
			return null;
		}

		// [recovered]
		public void Remove(CubequadSessionEvents batch)
		{
			CubequadSessionEvents cubequadSessionEvents = FindSession(batch.envelope.session);
			if (cubequadSessionEvents == null)
			{
				return;
			}
			HashSet<long> sent = new HashSet<long>();
			for (int i = 0; i < batch.events.Count; i++)
			{
				sent.Add(batch.events[i].seq);
			}
			int num = cubequadSessionEvents.events.RemoveAll((CubequadEvent queuedEvent) => sent.Contains(queuedEvent.seq));
			EventCount -= num;
			if (cubequadSessionEvents.events.Count == 0)
			{
				sessions.Remove(cubequadSessionEvents);
			}
		}

		// [recovered]
		public void Clear()
		{
			sessions.Clear();
			EventCount = 0;
		}

		// [recovered]
		public void Load()
		{
			sessions.Clear();
			EventCount = 0;
			if (!File.Exists(path))
			{
				return;
			}
			string value = File.ReadAllText(path);
			sessions = JsonConvert.DeserializeObject<List<CubequadSessionEvents>>(value) ?? new List<CubequadSessionEvents>();
			sessions.RemoveAll((CubequadSessionEvents group) => group == null || group.envelope == null || group.events == null);
			for (int i = 0; i < sessions.Count; i++)
			{
				EventCount += sessions[i].events.Count;
			}
		}

		// [recovered]
		public void Save()
		{
			if (EventCount == 0)
			{
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				return;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			string text = path + ".tmp";
			string contents = JsonConvert.SerializeObject(sessions, JsonSettings);
			File.WriteAllText(text, contents);
			if (File.Exists(path))
			{
				File.Replace(text, path, null);
			}
			else
			{
				File.Move(text, path);
			}
		}

		// [recovered]
		private CubequadSessionEvents FindSession(string session)
		{
			for (int i = 0; i < sessions.Count; i++)
			{
				if (sessions[i].envelope.session == session)
				{
					return sessions[i];
				}
			}
			return null;
		}

		// [recovered] (first loop is RemoveOldest("Heartbeat") inlined, second is RemoveOldest(null) inlined)
		private void TrimToCap()
		{
			while (EventCount > maxEvents && RemoveOldest("Heartbeat"))
			{
			}
			while (EventCount > maxEvents && RemoveOldest(null))
			{
			}
		}

		// [recovered]
		private bool RemoveOldest(string name)
		{
			for (int i = 0; i < sessions.Count; i++)
			{
				List<CubequadEvent> events = sessions[i].events;
				for (int j = 0; j < events.Count; j++)
				{
					if (name == null || events[j].name == name)
					{
						events.RemoveAt(j);
						EventCount--;
						if (events.Count == 0)
						{
							sessions.RemoveAt(i);
						}
						return true;
					}
				}
			}
			return false;
		}
	}
}
