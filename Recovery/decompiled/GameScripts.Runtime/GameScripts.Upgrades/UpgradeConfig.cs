using System;
using Cpp2ILInjected;

namespace GameScripts.Upgrades;

[Serializable]
public class UpgradeConfig
{
	private UpgradeRankConfig[] Ranks__BackingField;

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

	public UpgradeRankConfig[] Ranks
	{
		get
		{
			return Ranks__BackingField;
		}
		private set
		{
			Ranks__BackingField = value;
		}
	}

	public int MaxLevel
	{
		get
		{
			//IL_003e: Expected I4, but got Obj
			UpgradeRankConfig[] array = Ranks__BackingField;
			if (Ranks__BackingField != null)
			{
				return array.Length;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public UpgradeRankConfig GetRank(int level)
	{
		//IL_001d: Expected Obj, but got I4
		UpgradeRankConfig[] array = Ranks__BackingField;
		object obj = level - 1;
		if ((nint)obj < array.Length)
		{
			return array[obj];
		}
		return (UpgradeRankConfig)(object)new IndexOutOfRangeException();
	}

	public UpgradeConfig()
	{
		//IL_0020: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.Upgrades.UpgradeRankConfig>>)+98]");
		object obj = 0;
		Ranks__BackingField = (UpgradeRankConfig[])obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
