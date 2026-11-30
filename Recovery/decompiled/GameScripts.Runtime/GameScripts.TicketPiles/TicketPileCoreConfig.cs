using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.TicketPiles;

public class TicketPileCoreConfig : ScriptableObject, IConfig
{
	public float SinkStep
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.02f;

	public float SinkDuration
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

	public Ease SinkEase
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = Ease.InOutSine;

	public float MaxWaitForFalls
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 2f;

	public LayerMask SolidLayers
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

	public int TicketCount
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

	public int PushedCardCount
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

	public float PushSpread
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

	public float PushInterval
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

	public float SlideDistance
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

	public float SlideDepth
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

	public float SlideAcceleration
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

	public int BareRays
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

	public TicketPileCoreConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
		LayerMask layerMask = default;
		SolidLayers__BackingField = layerMask;
		TicketCount__BackingField = 100000;
		PushedCardCount__BackingField = 6;
		PushSpread__BackingField = 0.03f;
		PushInterval__BackingField = 0.12f;
		SlideDistance__BackingField = 0.9f;
		SlideDepth__BackingField = 0.4f;
		SlideAcceleration__BackingField = 4f;
		BareRays__BackingField = 4;
		base._002Ector();
	}
}
