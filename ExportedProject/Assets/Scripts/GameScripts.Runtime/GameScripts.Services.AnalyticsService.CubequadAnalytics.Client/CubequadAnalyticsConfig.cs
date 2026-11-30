using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client
{
	[CreateAssetMenu(fileName = "CubequadAnalyticsConfig", menuName = "Configs/CubequadAnalyticsConfig")]
	public class CubequadAnalyticsConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public string EndpointUrl { get; private set; } = "https://cubequad.net/analytics/php/ingest.php"; // [recovered]

		[field: SerializeField]
		public string GameId { get; private set; }

		[field: SerializeField]
		public string IngestKey { get; private set; }

		[field: SerializeField]
		public bool SendFromEditor { get; private set; } = true; // [recovered]

		[field: SerializeField]
		public string PrivacyPolicyUrl { get; private set; }

		[field: SerializeField]
		public float HeartbeatSeconds { get; private set; } = 60f; // [recovered]

		[field: SerializeField]
		public int RequestTimeoutSeconds { get; private set; } = 15; // [recovered]

		[field: SerializeField]
		public float QuitHoldSeconds { get; private set; } = 1.5f; // [recovered]

		[field: SerializeField]
		public float RetryDelaySeconds { get; private set; } = 60f; // [recovered]

		[field: SerializeField]
		public float LongestRetryDelaySeconds { get; private set; } = 300f; // [recovered]

		[field: SerializeField]
		public int MaxEventsPerRequest { get; private set; } = 500; // [recovered]

		[field: SerializeField]
		public int MaxQueuedEvents { get; private set; } = 5000; // [recovered]

		[field: SerializeField]
		public int MaxErrorsPerSession { get; private set; } = 20; // [recovered]

		[field: SerializeField]
		public float SlowFrameSeconds { get; private set; } = 0.05f; // [recovered]

		// [recovered]
		public bool HasPlatform => !string.IsNullOrWhiteSpace(EndpointUrl) && !string.IsNullOrWhiteSpace(GameId) && !string.IsNullOrWhiteSpace(IngestKey);
	}
}
