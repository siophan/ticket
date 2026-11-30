using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace GameScripts.StoryNotes;

[Serializable]
public class StoryNotesData
{
	private int HandedOutCount__BackingField;

	private int ReadCount__BackingField;

	private List<int> FoundExtraNotes__BackingField;

	private List<int> ReadExtraNotes__BackingField;

	public int HandedOutCount
	{
		get
		{
			return HandedOutCount__BackingField;
		}
		private set
		{
			HandedOutCount__BackingField = value;
		}
	}

	public int ReadCount
	{
		get
		{
			return ReadCount__BackingField;
		}
		private set
		{
			ReadCount__BackingField = value;
		}
	}

	public List<int> FoundExtraNotes
	{
		get
		{
			return FoundExtraNotes__BackingField;
		}
		private set
		{
			FoundExtraNotes__BackingField = value;
		}
	}

	public List<int> ReadExtraNotes
	{
		get
		{
			return ReadExtraNotes__BackingField;
		}
		private set
		{
			ReadExtraNotes__BackingField = value;
		}
	}

	public bool HasUnreadNote
	{
		get
		{
			//IL_0011: Expected Obj, but got I4
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected I4, but got Unknown
			object obj = ReadCount__BackingField - HandedOutCount__BackingField;
			int num = ReadCount__BackingField ^ HandedOutCount__BackingField;
			int num2 = ReadCount__BackingField ^ obj;
			int num3 = num & num2;
			bool flag = num3 < 0;
			bool flag2 = (nint)obj < 0;
			return flag2 != flag;
		}
	}

	public int UnreadExtraNote
	{
		get
		{
			//IL_0115: Expected I4, but got Obj
			//IL_0107: Expected I4, but got I8
			List<int> list = FoundExtraNotes__BackingField;
			bool flag = FoundExtraNotes__BackingField == null;
			int num = 0;
			int num2 = 0;
			if (!flag)
			{
				while (true)
				{
					int num3 = num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rcx_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
					if ((nint)num3 < (nint)0)
					{
						if (FoundExtraNotes__BackingField == null)
						{
							break;
						}
						int item = FoundExtraNotes__BackingField.get_Item(num);
						if (ReadExtraNotes__BackingField == null)
						{
							break;
						}
						bool flag2 = ReadExtraNotes__BackingField.Contains(item);
						list = FoundExtraNotes__BackingField;
						if (flag2)
						{
							num++;
							if (FoundExtraNotes__BackingField == null)
							{
								break;
							}
							num2 = num;
							continue;
						}
						if (FoundExtraNotes__BackingField == null)
						{
							break;
						}
						return FoundExtraNotes__BackingField.get_Item(num);
					}
					return -1;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public void HandOutNext()
	{
		int num = HandedOutCount__BackingField + 1;
		HandedOutCount__BackingField = num;
	}

	public void HandOutThrough(int index)
	{
		if (HandedOutCount__BackingField <= index)
		{
			int num = HandedOutCount__BackingField;
			int num2 = default;
			num = num2;
			do
			{
				num++;
			}
			while (num <= index);
			HandedOutCount__BackingField = num;
		}
	}

	public void ReadNext()
	{
		int num = ReadCount__BackingField + 1;
		if (num >= HandedOutCount__BackingField)
		{
			num = HandedOutCount__BackingField;
		}
		ReadCount__BackingField = num;
	}

	public bool IsExtraNoteFound(int index)
	{
		//IL_002b: Expected I4, but got Obj
		if (FoundExtraNotes__BackingField != null)
		{
			return FoundExtraNotes__BackingField.Contains(index);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public bool IsExtraNoteRead(int index)
	{
		//IL_002b: Expected I4, but got Obj
		if (ReadExtraNotes__BackingField != null)
		{
			return ReadExtraNotes__BackingField.Contains(index);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void FindExtraNote(int index)
	{
		//IL_0059: Expected Obj, but got I
		//IL_00b4: Expected Obj, but got I
		if (!FoundExtraNotes__BackingField.Contains(index))
		{
			List<int> list = FoundExtraNotes__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r8_v5+18]");
			if (num >= 0)
			{
				list.AddWithResize(index);
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
			object obj2 = (nint)0 + (nint)1;
		}
	}

	public void ReadExtraNote(int index)
	{
		//IL_0085: Expected Obj, but got I
		//IL_00e0: Expected Obj, but got I
		if (FoundExtraNotes__BackingField.Contains(index) && !ReadExtraNotes__BackingField.Contains(index))
		{
			List<int> list = ReadExtraNotes__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rcx_v7 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rcx_v7 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rcx_v7 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r8_v6+18]");
			if (num >= 0)
			{
				list.AddWithResize(index);
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ rcx_v7 (System.Collections.Generic.List`1<System.Int32>)+18]");
			object obj2 = (nint)0 + (nint)1;
		}
	}

	public void AddMissingLists()
	{
		if (FoundExtraNotes__BackingField == null)
		{
			List<int> list = new List<int>();
			FoundExtraNotes__BackingField = list;
		}
		if (ReadExtraNotes__BackingField == null)
		{
			List<int> list2 = new List<int>();
			ReadExtraNotes__BackingField = list2;
		}
	}

	public void Clear()
	{
		List<int> list = FoundExtraNotes__BackingField;
		HandedOutCount__BackingField = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		List<int> list2 = ReadExtraNotes__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rcx_v2 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
	}

	public StoryNotesData()
	{
		List<int> list = new List<int>();
		FoundExtraNotes__BackingField = list;
		List<int> list2 = new List<int>();
		ReadExtraNotes__BackingField = list2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
