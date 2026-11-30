using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Players;

public class PlayerConfig : ScriptableObject, IConfig
{
	public float WalkSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 3.5f;

	public float Acceleration
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 20f;

	public float FirstFootstepDistance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.1f;

	public float FootstepDistance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 1.2f;

	public float JumpHeight
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 1f;

	public float Gravity
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 20f;

	public float FallGravityMultiplier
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

	public float LandingFallHeight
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

	public float PileClimbSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 2.5f;

	public LayerMask PileClimbMask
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

	public float LookSensitivity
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

	public float PitchLimit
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

	public float Reach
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

	public float AimTolerance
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

	public LayerMask ReachMask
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

	public int CarryCapacity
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

	public float SendReach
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

	public float PocketDropInterval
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

	public float HandfulReach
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

	public float HandfulStashDelay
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

	public float FanRevealInterval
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

	public LocalizedString PickUpPrompt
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

	public LocalizedString ScratchPrompt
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

	public LocalizedString ClearFoilPrompt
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

	public LocalizedString StashPrompt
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

	public LocalizedString SendPrompt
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

	public LocalizedString SendStackPrompt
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

	public LocalizedString HandsFullPrompt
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

	public LocalizedString NoTicketsPrompt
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

	public LocalizedString ScannerFullPrompt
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

	public LocalizedString EnterCodePrompt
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

	public LocalizedString PlacePrompt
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

	public LocalizedString LiftPrompt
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

	public LocalizedString MoveHerePrompt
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

	public LocalizedString SwapPrompt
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

	public LocalizedString PutBackPrompt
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

	public LocalizedString NotAPrizePrompt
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

	public LocalizedString NoCodeTicketPrompt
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

	public LocalizedString PutAwayPrompt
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

	public LocalizedString ReadNotePrompt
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

	public LocalizedString PutOnPrompt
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

	public float ZoomMagnification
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

	public float ZoomDuration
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

	public PlayerConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
		LayerMask layerMask = default;
		PileClimbMask__BackingField = layerMask;
		LookSensitivity__BackingField = 0.1f;
		PitchLimit__BackingField = 80f;
		Reach__BackingField = 2.5f;
		AimTolerance__BackingField = 0.15f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
		LayerMask layerMask2 = default;
		ReachMask__BackingField = layerMask2;
		CarryCapacity__BackingField = 2;
		SendReach__BackingField = 3f;
		PocketDropInterval__BackingField = 0.25f;
		HandfulReach__BackingField = 1f;
		HandfulStashDelay__BackingField = 0.8f;
		FanRevealInterval__BackingField = 0.12f;
		LocalizedString localizedString = new LocalizedString();
		localizedString._002Ector();
		PickUpPrompt__BackingField = localizedString;
		LocalizedString localizedString2 = new LocalizedString();
		ScratchPrompt__BackingField = localizedString2;
		LocalizedString localizedString3 = new LocalizedString();
		ClearFoilPrompt__BackingField = localizedString3;
		LocalizedString localizedString4 = new LocalizedString();
		StashPrompt__BackingField = localizedString4;
		LocalizedString localizedString5 = new LocalizedString();
		SendPrompt__BackingField = localizedString5;
		LocalizedString localizedString6 = new LocalizedString();
		SendStackPrompt__BackingField = localizedString6;
		LocalizedString localizedString7 = new LocalizedString();
		HandsFullPrompt__BackingField = localizedString7;
		LocalizedString localizedString8 = new LocalizedString();
		NoTicketsPrompt__BackingField = localizedString8;
		LocalizedString localizedString9 = new LocalizedString();
		ScannerFullPrompt__BackingField = localizedString9;
		LocalizedString localizedString10 = new LocalizedString();
		EnterCodePrompt__BackingField = localizedString10;
		LocalizedString localizedString11 = new LocalizedString();
		PlacePrompt__BackingField = localizedString11;
		LocalizedString localizedString12 = new LocalizedString();
		LiftPrompt__BackingField = localizedString12;
		LocalizedString localizedString13 = new LocalizedString();
		MoveHerePrompt__BackingField = localizedString13;
		LocalizedString localizedString14 = new LocalizedString();
		SwapPrompt__BackingField = localizedString14;
		LocalizedString localizedString15 = new LocalizedString();
		PutBackPrompt__BackingField = localizedString15;
		LocalizedString localizedString16 = new LocalizedString();
		NotAPrizePrompt__BackingField = localizedString16;
		LocalizedString localizedString17 = new LocalizedString();
		NoCodeTicketPrompt__BackingField = localizedString17;
		LocalizedString localizedString18 = new LocalizedString();
		PutAwayPrompt__BackingField = localizedString18;
		LocalizedString localizedString19 = new LocalizedString();
		ReadNotePrompt__BackingField = localizedString19;
		LocalizedString localizedString20 = new LocalizedString();
		PutOnPrompt__BackingField = localizedString20;
		ZoomMagnification__BackingField = 1.25f;
		ZoomDuration__BackingField = 0.2f;
		base._002Ector();
	}
}
