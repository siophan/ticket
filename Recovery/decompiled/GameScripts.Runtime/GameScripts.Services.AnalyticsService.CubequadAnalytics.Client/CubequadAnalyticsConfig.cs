using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;

public class CubequadAnalyticsConfig : ScriptableObject, IConfig
{
	private string EndpointUrl__BackingField;

	private string GameId__BackingField;

	private string IngestKey__BackingField;

	public string EndpointUrl
	{
		get
		{
			return EndpointUrl__BackingField;
		}
		private set
		{
			EndpointUrl__BackingField = value;
		}
	}

	public string GameId
	{
		get
		{
			return GameId__BackingField;
		}
		private set
		{
			GameId__BackingField = value;
		}
	}

	public string IngestKey
	{
		get
		{
			return IngestKey__BackingField;
		}
		private set
		{
			IngestKey__BackingField = value;
		}
	}

	public bool SendFromEditor
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public string PrivacyPolicyUrl
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float HeartbeatSeconds
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public int RequestTimeoutSeconds
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float QuitHoldSeconds
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float RetryDelaySeconds
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float LongestRetryDelaySeconds
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public int MaxEventsPerRequest
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public int MaxQueuedEvents
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public int MaxErrorsPerSession
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float SlowFrameSeconds
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool HasPlatform
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(EndpointUrl__BackingField) && !string.IsNullOrWhiteSpace(GameId__BackingField))
			{
				bool flag = string.IsNullOrWhiteSpace(IngestKey__BackingField);
				return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
			}
			return false;
		}
	}

	public CubequadAnalyticsConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392991C]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		EndpointUrl__BackingField = "https://cubequad.net/analytics/php/ingest.php";
		SendFromEditor__BackingField = true;
		HeartbeatSeconds__BackingField = 60f;
		RequestTimeoutSeconds__BackingField = 15;
		QuitHoldSeconds__BackingField = 1.5f;
		RetryDelaySeconds__BackingField = 60f;
		LongestRetryDelaySeconds__BackingField = 300f;
		MaxEventsPerRequest__BackingField = 500;
		MaxQueuedEvents__BackingField = 5000;
		MaxErrorsPerSession__BackingField = 20;
		SlowFrameSeconds__BackingField = 0.05f;
		base._002Ector();
	}
}
