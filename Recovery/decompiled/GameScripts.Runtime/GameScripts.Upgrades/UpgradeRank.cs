using System;

namespace GameScripts.Upgrades;

[Serializable]
public struct UpgradeRank
{
	public UpgradeId Id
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

	public int Level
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

	public UpgradeRank(UpgradeId id, int level)
	{
		Id__BackingField = id;
		Level__BackingField = level;
	}

	public override string ToString()
	{
		//IL_0013: Expected I4, but got Obj
		//IL_0020: Expected I4, but got Obj
		object obj = default;
		object arg = (UpgradeId)obj;
		object obj2 = default;
		object arg2 = (int)obj2;
		return $"{arg} {arg2}";
	}
}
