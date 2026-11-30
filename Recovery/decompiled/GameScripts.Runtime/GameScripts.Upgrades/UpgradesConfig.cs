using System;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;

namespace GameScripts.Upgrades;

public class UpgradesConfig : ConfigsContainerDictionary<UpgradeConfig, UpgradeId>
{
	public UpgradeCardConfig Root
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

	public float PurchaseHoldDuration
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

	public UpgradeRankConfig GetRank(UpgradeRank rank)
	{
		//IL_005e: Expected I4, but got VT
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		UpgradeConfig config = GetConfig((UpgradeId)rank);
		UpgradeRankConfig[] array = config.Ranks__BackingField;
		object obj2 = default;
		object obj = obj2 - 1;
		if ((nint)obj < array.Length)
		{
			return array[obj];
		}
		return (UpgradeRankConfig)(object)new IndexOutOfRangeException();
	}

	public UpgradesConfig()
	{
		UpgradeCardConfig upgradeCardConfig = new UpgradeCardConfig();
		Root__BackingField = upgradeCardConfig;
		PurchaseHoldDuration__BackingField = 0.5f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
