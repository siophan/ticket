using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Endings;

[Serializable]
public class EndingsData
{
	private List<EndingId> SeenEndings__BackingField;

	private EndingId LastSeenEnding__BackingField;

	public List<EndingId> SeenEndings
	{
		get
		{
			return SeenEndings__BackingField;
		}
		private set
		{
			SeenEndings__BackingField = value;
		}
	}

	public EndingId LastSeenEnding
	{
		get
		{
			return LastSeenEnding__BackingField;
		}
		private set
		{
			LastSeenEnding__BackingField = value;
		}
	}

	public EndingId Draw(List<EndingId> endings)
	{
		//IL_015c: Expected I4, but got Obj
		List<EndingId> list = FindUnseen(endings);
		if (list != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.Endings.EndingId>)+18]");
			bool flag = (nint)0 != 0;
			List<EndingId> list2 = list;
			if (flag)
			{
				goto IL_00f2;
			}
			List<EndingId> list3 = SeenEndings__BackingField;
			if (SeenEndings__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rcx_v7 (System.Collections.Generic.List`1<GameScripts.Endings.EndingId>)+1C]");
				_ = (nint)0 + (nint)1;
				_ = 0;
				List<EndingId> list4 = FindUnseen(endings);
				if (list4 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rax_v9 (System.Collections.Generic.List`1<GameScripts.Endings.EndingId>)+18]");
					bool flag2 = (nint)0 <= (nint)1;
					list2 = list4;
					if (!flag2)
					{
						bool flag3 = ((List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)list4).Remove((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)LastSeenEnding__BackingField);
						list2 = list4;
					}
					goto IL_00f2;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (EndingId)ex;
		IL_00f2:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rbx_v3 (System.Collections.Generic.List`1<GameScripts.Endings.EndingId>)+18]");
		if ((nint)0 == 0)
		{
			return EndingId.None;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rbx_v3 (System.Collections.Generic.List`1<GameScripts.Endings.EndingId>)+18]");
		int num = UnityEngine.Random.Range(0, 0);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
		EndingId result = default;
		return result;
	}

	public void See(EndingId ending)
	{
		//IL_0059: Expected Obj, but got I
		//IL_00b9: Expected Obj, but got I
		if (!((List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)SeenEndings__BackingField).Contains((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ending))
		{
			List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> list = (List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)SeenEndings__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v6 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v6 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v6 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v5+18]");
			if (num >= 0)
			{
				list.AddWithResize((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ending);
				LastSeenEnding__BackingField = ending;
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v6 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]");
			object obj2 = (nint)0 + (nint)1;
		}
		LastSeenEnding__BackingField = ending;
	}

	public void AddMissingLists()
	{
		if (SeenEndings__BackingField == null)
		{
			List<EndingId> list = new List<EndingId>();
			SeenEndings__BackingField = list;
		}
	}

	private List<EndingId> FindUnseen(List<EndingId> endings)
	{
		//IL_00ff: Expected Obj, but got I4
		//IL_0108: Expected Obj, but got I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		List<EndingId> list = new List<EndingId>();
		bool flag = endings == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj4 = default;
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum item = default;
			EndingId item2 = default;
			while (true)
			{
				object obj3 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [endings @ rdx (System.Collections.Generic.List`1<GameScripts.Endings.EndingId>)+18]");
				if ((nint)obj3 < 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
					if (obj4 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
						if (SeenEndings__BackingField == null)
						{
							break;
						}
						if (!((List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)SeenEndings__BackingField).Contains(item))
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
							if (list == null)
							{
								break;
							}
							list.Add(item2);
						}
					}
					obj++;
					obj2 = obj;
					continue;
				}
				return list;
			}
		}
		return (List<EndingId>)(object)new NullReferenceException();
	}

	public EndingsData()
	{
		List<EndingId> list = new List<EndingId>();
		SeenEndings__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
