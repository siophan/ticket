using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace GameScripts.Upgrades;

[Serializable]
public class UpgradesData
{
	[Serializable]
	public class UpgradeData
	{
		private UpgradeId Id__BackingField;

		private int Level__BackingField;

		public UpgradeId Id
		{
			get
			{
				return Id__BackingField;
			}
			private set
			{
				Id__BackingField = value;
			}
		}

		public int Level
		{
			get
			{
				return Level__BackingField;
			}
			set
			{
				Level__BackingField = value;
			}
		}

		public UpgradeData(UpgradeId id, int level)
		{
			Id__BackingField = id;
			Level__BackingField = level;
		}
	}

	private List<UpgradeData> Levels__BackingField;

	public List<UpgradeData> Levels
	{
		get
		{
			return Levels__BackingField;
		}
		private set
		{
			Levels__BackingField = value;
		}
	}

	public int GetLevel(UpgradeId id)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0174: Expected I4, but got Obj
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		List<UpgradeData> list = Levels__BackingField;
		bool flag = Levels__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (Levels__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					list = Levels__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v6+10]");
					if ((nint)0 != (nint)id)
					{
						obj2++;
						if (Levels__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (Levels__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj4 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v7+14]");
					return 0;
				}
				return 0;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public void SetLevel(UpgradeId id, int level)
	{
		//IL_0174: Expected Obj, but got I4
		//IL_0185: Expected Obj, but got I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		List<UpgradeData> list = Levels__BackingField;
		object obj = 0;
		int level2 = level;
		object obj2 = 0;
		List<System.__Canon> list2;
		while (true)
		{
			list2 = (List<System.__Canon>)(object)Levels__BackingField;
			if ((nint)obj2 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			list = Levels__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rax_v12+10]");
			if ((nint)0 != (nint)id)
			{
				obj++;
				level2 = 0;
				obj2 = obj;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			return;
		}
		UpgradeData upgradeData = new UpgradeData(UpgradeId.None, level2);
		upgradeData.Id__BackingField = id;
		upgradeData.Level__BackingField = level;
		int version = list2._version + 1;
		list2._version = version;
		System.__Canon[] items = list2._items;
		if (list2._size >= items.Length)
		{
			((List<System.__Canon>)(object)Levels__BackingField).AddWithResize((System.__Canon)(object)upgradeData);
			return;
		}
		int size = list2._size + 1;
		list2._size = size;
		int num = default;
		items[num] = (System.__Canon)(object)upgradeData;
	}

	public UpgradesData()
	{
		List<UpgradeData> list = new List<UpgradeData>();
		Levels__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
