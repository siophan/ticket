using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.LuckyGlints;

public class LuckyGlintConfig : ScriptableObject, IConfig
{
	public TicketTierId LowestTier
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = TicketTierId.Rare;

	public int TicketsBetweenGlints
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 12;

	public float MinDistance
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

	public float MaxDistance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 6f;

	public float RelocateDistance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 10f;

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
	}

	public LuckyGlintConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
		LayerMask layerMask = default;
		CoverMask__BackingField = layerMask;
		CoverCheckHeight__BackingField = 1f;
		base._002Ector();
	}
}
