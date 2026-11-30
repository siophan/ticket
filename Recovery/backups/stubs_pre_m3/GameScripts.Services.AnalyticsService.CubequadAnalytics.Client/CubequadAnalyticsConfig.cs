using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	[CreateAssetMenu(fileName = "CubequadAnalyticsConfig", menuName = "Configs/CubequadAnalyticsConfig")]
	public class CubequadAnalyticsConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public string EndpointUrl { get; private set; }

		[field: SerializeField]
		public string GameId { get; private set; }

		[field: SerializeField]
		public string IngestKey { get; private set; }

		[field: SerializeField]
		public bool SendFromEditor { get; private set; }

		[field: SerializeField]
		public string PrivacyPolicyUrl { get; private set; }

		[field: SerializeField]
		public float HeartbeatSeconds { get; private set; }

		[field: SerializeField]
		public int RequestTimeoutSeconds { get; private set; }

		[field: SerializeField]
		public float QuitHoldSeconds { get; private set; }

		[field: SerializeField]
		public float RetryDelaySeconds { get; private set; }

		[field: SerializeField]
		public float LongestRetryDelaySeconds { get; private set; }

		[field: SerializeField]
		public int MaxEventsPerRequest { get; private set; }

		[field: SerializeField]
		public int MaxQueuedEvents { get; private set; }

		[field: SerializeField]
		public int MaxErrorsPerSession { get; private set; }

		[field: SerializeField]
		public float SlowFrameSeconds { get; private set; }

		public bool HasPlatform => false;
	}
}
