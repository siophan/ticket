using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace GameScripts.Services.SettingsService;

[Serializable]
public class SettingsData
{
	private List<SettingValue> Values__BackingField;

	public List<SettingValue> Values
	{
		get
		{
			return Values__BackingField;
		}
		private set
		{
			Values__BackingField = value;
		}
	}

	public string KeyBindings
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public unsafe bool TryGetValue(SettingId id, out float value)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0172: Expected I4, but got Obj
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		List<SettingValue> list = Values__BackingField;
		bool flag = Values__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				ref float reference;
				if ((nint)obj < list._size)
				{
					if (Values__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					list = Values__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rax_v5+10]");
					if ((nint)0 != (nint)id)
					{
						obj2++;
						if (Values__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (Values__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj4 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rax_v6+14]");
					reference = ref *(float*)null;
					return true;
				}
				reference = ref *(float*)null;
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void SetValue(SettingId id, float value)
	{
		//IL_016c: Expected Obj, but got I4
		//IL_0175: Expected Obj, but got I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		List<SettingValue> list = Values__BackingField;
		object obj = 0;
		object obj2 = 0;
		List<System.__Canon> list2;
		while (true)
		{
			list2 = (List<System.__Canon>)(object)Values__BackingField;
			if ((nint)obj2 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			list = Values__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rax_v12+10]");
			if ((nint)0 != (nint)id)
			{
				obj++;
				obj2 = obj;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			return;
		}
		SettingValue settingValue = new SettingValue(SettingId.None, 0f);
		settingValue.Value__BackingField = value;
		settingValue.Id__BackingField = id;
		int version = list2._version + 1;
		list2._version = version;
		System.__Canon[] items = list2._items;
		if (list2._size >= items.Length)
		{
			((List<System.__Canon>)(object)Values__BackingField).AddWithResize((System.__Canon)(object)settingValue);
			return;
		}
		int size = list2._size + 1;
		list2._size = size;
		int num = default;
		items[num] = (System.__Canon)(object)settingValue;
	}

	public SettingsData()
	{
		List<SettingValue> list = new List<SettingValue>();
		Values__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
