using System;
using Cpp2ILInjected;
using GameScripts.Currency.Common;

namespace GameScripts.Upgrades;

[Serializable]
public class UpgradeRankConfig : UpgradeCardConfig
{
	public float Value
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
	}

	public float ClimbSlope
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

	public UpgradeId ShownValueMultipliedBy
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

	public Price Price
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

	public UpgradeRank[] Requires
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

	public bool IsForSale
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

	public bool IsInDemo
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

	public UpgradeRankConfig()
	{
		//IL_0025: Expected Obj, but got I
		Price price = new Price();
		Price__BackingField = price;
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rcx_v7 (Il2CppClass<System.EmptyArray`1<GameScripts.Upgrades.UpgradeRank>>)+98]");
		Requires__BackingField = (UpgradeRank[])0;
		IsForSale__BackingField = true;
		base._002Ector();
	}
}
