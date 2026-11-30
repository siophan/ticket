using System;
using Cpp2ILInjected;
using GameScripts.TicketTiers;
using GameScripts.Upgrades;

namespace GameScripts.Achievements;

[Serializable]
public class AchievementConfig
{
	private AchievementCondition Condition__BackingField;

	public string SteamName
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

	public AchievementCondition Condition
	{
		get
		{
			return Condition__BackingField;
		}
		private set
		{
			Condition__BackingField = value;
		}
	}

	public long Threshold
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

	public TicketTierId Tier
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

	public UpgradeId Upgrade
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

	public string ProgressStat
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

	private bool HasThreshold
	{
		get
		{
			//IL_004e: Expected Obj, but got I4
			if (Condition__BackingField != AchievementCondition.RoomCleared && Condition__BackingField != AchievementCondition.AllNotesRead)
			{
				object obj = Condition__BackingField + -11;
				if ((nint)obj > 1)
				{
					return true;
				}
			}
			return false;
		}
	}

	private bool IsTierCondition
	{
		get
		{
			//IL_0010: Expected Obj, but got I4
			object obj = Condition__BackingField - 2;
			return obj == null;
		}
	}

	private bool IsUpgradeCondition
	{
		get
		{
			//IL_0010: Expected Obj, but got I4
			object obj = Condition__BackingField - 7;
			return obj == null;
		}
	}

	public AchievementConfig()
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_0033: Expected I8, but got I4
		//IL_0041: Expected I, but got Obj
		//IL_0051: Expected Obj, but got I
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		SteamName__BackingField = (string)obj;
		Threshold__BackingField = 1L;
		nint num2 = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rax_v3 (Il2CppClass<System.String>)+98]");
		object obj2 = 0;
		ProgressStat__BackingField = (string)obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
