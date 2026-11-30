using System;
using System.Collections.Generic;
using System.Text;
using Cpp2ILInjected;
using GameScripts.Endings;
using GameScripts.Owners;

namespace GameScripts.Vaults;

[Serializable]
public class VaultData
{
	private List<CodeFragmentData> Fragments__BackingField;

	private bool IsOpen__BackingField;

	private EndingId Ending__BackingField;

	private bool IsEndingPlayed__BackingField;

	public List<CodeFragmentData> Fragments
	{
		get
		{
			return Fragments__BackingField;
		}
		private set
		{
			Fragments__BackingField = value;
		}
	}

	public bool IsOpen
	{
		get
		{
			return IsOpen__BackingField;
		}
		private set
		{
			IsOpen__BackingField = value;
		}
	}

	public EndingId Ending
	{
		get
		{
			return Ending__BackingField;
		}
		private set
		{
			Ending__BackingField = value;
		}
	}

	public bool IsEndingPlayed
	{
		get
		{
			return IsEndingPlayed__BackingField;
		}
		private set
		{
			IsEndingPlayed__BackingField = value;
		}
	}

	public bool IsCodeDealt
	{
		get
		{
			//IL_00c2: Expected I4, but got Obj
			List<CodeFragmentData> list = Fragments__BackingField;
			if (Fragments__BackingField != null)
			{
				int num = list._size ^ list._size;
				int num2 = list._size & num;
				bool flag = num2 < 0;
				bool flag2 = list._size < 0;
				bool flag3 = list._size == 0;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsAnyFragmentFound
	{
		get
		{
			//IL_0024: Expected Obj, but got I4
			//IL_002d: Expected Obj, but got I4
			//IL_0107: Expected I4, but got Obj
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Expected Obj, but got Unknown
			List<CodeFragmentData> list = Fragments__BackingField;
			bool flag = Fragments__BackingField == null;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = default;
				while (true)
				{
					if ((nint)obj < list._size)
					{
						if (Fragments__BackingField == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj3 == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v4+29]");
						if ((nint)0 == 0)
						{
							list = Fragments__BackingField;
							obj2++;
							if (Fragments__BackingField == null)
							{
								break;
							}
							obj = obj2;
							continue;
						}
						return true;
					}
					return false;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public string Code
	{
		get
		{
			//IL_0033: Expected Obj, but got I4
			//IL_003d: Expected Obj, but got I4
			//IL_01db: Expected I, but got Obj
			//IL_01eb: Expected Obj, but got I
			//IL_01fb: Expected Obj, but got I
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Expected Obj, but got Unknown
			//IL_00e6: Expected Obj, but got I4
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Expected Obj, but got Unknown
			//IL_016c: Expected Obj, but got I
			//IL_0179: Expected Obj, but got I4
			StringBuilder stringBuilder = new StringBuilder();
			List<CodeFragmentData> list = Fragments__BackingField;
			bool flag = Fragments__BackingField == null;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = default;
				object obj5 = default;
				while (true)
				{
					if ((nint)obj2 < list._size)
					{
						string text = null;
						while (true)
						{
							List<CodeFragmentData> list2 = Fragments__BackingField;
							if (Fragments__BackingField == null)
							{
								break;
							}
							if ((nint)text >= list2._size)
							{
								goto IL_0191;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							if (obj3 == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ rax_v11+20]");
							bool flag2 = 0 != (nint)obj;
							object obj4 = 0;
							if (!flag2)
							{
								if (Fragments__BackingField == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj5 == null || stringBuilder == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ rax_v13+18]");
								StringBuilder stringBuilder2 = stringBuilder.Append((string)0);
								obj4 = 0;
							}
							text++;
						}
					}
					else if (stringBuilder != null)
					{
						nint num = (nint)stringBuilder;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ rdx_v4 (Il2CppClass<System.Text.StringBuilder>)+160]");
						object obj6 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v197 @ rdx_v4 (Il2CppClass<System.Text.StringBuilder>)+168]");
						object obj7 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v199 @ rax_v7 (should have been resolved before IL gen)");
					}
					break;
					IL_0191:
					obj++;
					obj2 = obj;
					list = Fragments__BackingField;
				}
			}
			return (string)(object)new NullReferenceException();
		}
	}

	public int GetNumeral(OwnerId owner)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0182: Expected I4, but got Obj
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		List<CodeFragmentData> list = Fragments__BackingField;
		bool flag = Fragments__BackingField == null;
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
					if (Fragments__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					list = Fragments__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v6+10]");
					if ((nint)0 != (nint)owner)
					{
						obj2++;
						if (Fragments__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (Fragments__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj4 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v7+20]");
					return (int)((nint)0 + (nint)1);
				}
				return 0;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public void DealCode(List<CodeFragmentData> fragments)
	{
		List<CodeFragmentData> list = Fragments__BackingField;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		((List<System.__Canon>)(object)Fragments__BackingField).AddRange((IEnumerable<System.__Canon>)fragments);
		IsOpen__BackingField = false;
		Ending__BackingField = EndingId.None;
		IsEndingPlayed__BackingField = false;
	}

	public void Open(EndingId ending)
	{
		IsOpen__BackingField = true;
		Ending__BackingField = ending;
		IsEndingPlayed__BackingField = false;
	}

	public void FinishEnding()
	{
		IsEndingPlayed__BackingField = true;
	}

	public VaultData()
	{
		List<CodeFragmentData> list = new List<CodeFragmentData>();
		Fragments__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
