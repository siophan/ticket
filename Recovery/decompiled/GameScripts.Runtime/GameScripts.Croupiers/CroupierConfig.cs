using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Croupiers;

public class CroupierConfig : ScriptableObject, IConfig
{
	public float RideSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 1.5f;

	public float RideAcceleration
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 3f;

	public float TurnSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 160f;

	public float ReachHeight
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.8f;

	public float MinReach
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.35f;

	public float MaxReach
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.85f;

	public float CoverCheckHeight
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.5f;

	public LayerMask CoverMask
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

	public float PickDuration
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

	public float ClearDuration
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

	public int TrayCapacity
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

	public float UnloadInterval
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

	public int TicketsKeptPerMachine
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

	public int ScannerStackLimit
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

	public float RestDuration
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

	public float PlayerClearance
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

	public float PlayerRadius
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

	public float PlayerDetourRadius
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

	public float CroupierClearance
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

	public float CroupierWaitDuration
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

	public float HigherCroupierWaitDuration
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

	public float CardLeftAloneDuration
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

	public float CheerCooldown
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

	public float ProtestInterval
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

	public CroupierConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
		LayerMask layerMask = default;
		CoverMask__BackingField = layerMask;
		PickDuration__BackingField = 2f;
		ClearDuration__BackingField = 1f;
		TrayCapacity__BackingField = 10;
		UnloadInterval__BackingField = 0.2f;
		TicketsKeptPerMachine__BackingField = 2;
		ScannerStackLimit__BackingField = 30;
		RestDuration__BackingField = 3f;
		PlayerClearance__BackingField = 1.3f;
		PlayerRadius__BackingField = 0.4f;
		PlayerDetourRadius__BackingField = 1.3f;
		CroupierClearance__BackingField = 0.8f;
		CroupierWaitDuration__BackingField = 0.5f;
		HigherCroupierWaitDuration__BackingField = 1.5f;
		CardLeftAloneDuration__BackingField = 10f;
		CheerCooldown__BackingField = 3f;
		ProtestInterval__BackingField = 3f;
		base._002Ector();
	}
}
