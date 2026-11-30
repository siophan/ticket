using System;
using System.Collections.Generic;
using System.Text;
using Cpp2ILInjected;
using GameScripts.Owners;
using GameScripts.Services.ConfigsProvider;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Vaults;

public class VaultCodeConfig : ScriptableObject, IConfig
{
	[Serializable]
	public class FragmentHandOut
	{
		public float ShareOfRoom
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

		public bool IsLastTicket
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

		public int DemoFirstScan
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

		public int DemoLastScan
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
	}

	private int DigitsPerFragment__BackingField = 2;

	private List<FragmentHandOut> HandOuts__BackingField;

	public int DigitsPerFragment
	{
		get
		{
			return DigitsPerFragment__BackingField;
		}
		private set
		{
			DigitsPerFragment__BackingField = value;
		}
	}

	public List<FragmentHandOut> HandOuts
	{
		get
		{
			return HandOuts__BackingField;
		}
		private set
		{
			HandOuts__BackingField = value;
		}
	}

	public List<CodeFragmentData> DealCode(IReadOnlyList<OwnerId> owners)
	{
		//IL_004b: Expected I4, but got Obj
		//IL_0067: Expected I4, but got Obj
		//IL_05cb: Expected Obj, but got I
		//IL_014e: Expected Obj, but got I
		//IL_01a3: Expected Obj, but got I
		//IL_0249: Expected Obj, but got I
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Expected I4, but got Unknown
		//IL_0285: Expected Obj, but got I
		//IL_056a: Expected Obj, but got I4
		//IL_0573: Expected Obj, but got I4
		//IL_02e7: Expected I, but got Obj
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected Obj, but got Unknown
		//IL_02d1: Expected Obj, but got I4
		List<FragmentHandOut> list = HandOuts__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (list._size > (nint)obj)
		{
			string arg = name;
			object obj2 = default;
			object arg2 = (int)obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj3 = default;
			object arg3 = (int)obj3;
			string message = $"{arg} hands out {arg2} secret tickets, but only {arg3} owners can wear them.";
			Debug.LogError(message, this);
		}
		List<FragmentHandOut> list2 = HandOuts__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		int num = default;
		bool flag = list2._size >= num;
		int num2 = num;
		if (!flag)
		{
			num2 = list2._size;
		}
		List<OwnerId> list3 = (List<OwnerId>)(object)new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((IEnumerable<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)owners);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18065B9B0");
		List<int> list4 = new List<int>(num2);
		bool flag2 = num2 <= 0;
		List<OwnerId> list5 = list3;
		if (flag2)
		{
			goto IL_04c0;
		}
		int num3 = 0;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ rax_v15 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ rax_v15 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ rax_v15 (System.Collections.Generic.List`1<System.Int32>)+18]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ rax_v15 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rdx_v40+18]");
			if (num4 >= 0)
			{
				list4.AddWithResize(num3);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ rax_v15 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj6 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v565 @ rax_v15 (System.Collections.Generic.List`1<System.Int32>)+18]");
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ rdx_v40+18]");
				if (num5 >= 0)
				{
					break;
				}
			}
			num3++;
			if (num3 < num2)
			{
				continue;
			}
			goto IL_01e1;
		}
		goto IL_0503;
		IL_01e1:
		list5 = list3;
		goto IL_04c0;
		IL_04c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18065B9B0");
		HashSet<string> hashSet = (HashSet<string>)(object)new HashSet<System.__Canon>();
		List<CodeFragmentData> list6 = new List<CodeFragmentData>(num2);
		bool flag3 = num2 <= 0;
		int num6 = 0;
		if (flag3)
		{
			goto IL_048f;
		}
		string text = default;
		OwnerId ownerId = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ rax_v24+18]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ rax_v24+18]");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ rax_v24+1C]");
			if (num7 <= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ rax_v24+1C]");
				obj7 = 0;
			}
			int maxExclusive = obj7 + 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ rax_v24+18]");
			int num8 = UnityEngine.Random.Range(0, maxExclusive);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
			do
			{
				StringBuilder stringBuilder = new StringBuilder(DigitsPerFragment__BackingField);
				bool flag4 = DigitsPerFragment__BackingField <= 0;
				object obj8 = 0;
				object obj9 = 0;
				if (!flag4)
				{
					bool flag5;
					do
					{
						int num9 = UnityEngine.Random.Range(0, 10);
						char value = (char)(num9 + 48);
						StringBuilder stringBuilder2 = stringBuilder.Append(value);
						obj9++;
						flag5 = (nint)obj9 < DigitsPerFragment__BackingField;
						obj8 = 0;
					}
					while (flag5);
				}
				nint num10 = (nint)stringBuilder;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v838 @ rdx_v26 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
			}
			while (!hashSet.Add(text));
			int num11 = list4.get_Item(num6);
			CodeFragmentData codeFragmentData = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			codeFragmentData.Owner__BackingField = ownerId;
			codeFragmentData.Digits__BackingField = text;
			codeFragmentData.HandOutScan__BackingField = num8;
			codeFragmentData.CodePosition__BackingField = num11;
			int version = list6._version + 1;
			list6._version = version;
			CodeFragmentData[] items = list6._items;
			int size = list6._size;
			if (list6._size >= items.Length)
			{
				((List<System.__Canon>)(object)list6).AddWithResize((System.__Canon)(object)codeFragmentData);
			}
			else
			{
				int size2 = list6._size + 1;
				list6._size = size2;
				if (list6._size >= items.Length)
				{
					break;
				}
				items[size] = codeFragmentData;
			}
			num6++;
			if (num6 < num2)
			{
				list5 = list3;
				continue;
			}
			goto IL_048f;
		}
		goto IL_0503;
		IL_0503:
		return (List<CodeFragmentData>)(object)new IndexOutOfRangeException();
		IL_048f:
		return list6;
	}

	public bool IsInDemo(int fragmentIndex)
	{
		//IL_0092: Expected I4, but got Obj
		List<FragmentHandOut> list = HandOuts__BackingField;
		if (HandOuts__BackingField != null)
		{
			if (fragmentIndex >= list._size)
			{
				return false;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj = default;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v4+15]");
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private string DealDigits(HashSet<string> dealtDigits)
	{
		//IL_0101: Expected Obj, but got I4
		//IL_010a: Expected Obj, but got I4
		//IL_0070: Expected I, but got Obj
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_003d: Expected Obj, but got I4
		string text = default;
		while (true)
		{
			StringBuilder stringBuilder = new StringBuilder(DigitsPerFragment__BackingField);
			bool flag = DigitsPerFragment__BackingField <= 0;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				while (true)
				{
					int num = UnityEngine.Random.Range(0, 10);
					char value = (char)(num + 48);
					if (stringBuilder == null)
					{
						break;
					}
					StringBuilder stringBuilder2 = stringBuilder.Append(value);
					obj2++;
					bool flag2 = (nint)obj2 < DigitsPerFragment__BackingField;
					obj = 0;
					if (flag2)
					{
						continue;
					}
					goto IL_004b;
				}
				break;
			}
			goto IL_004b;
			IL_004b:
			if (stringBuilder == null)
			{
				break;
			}
			nint num2 = (nint)stringBuilder;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v148 @ rdx_v8 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
			if (dealtDigits == null)
			{
				break;
			}
			if (dealtDigits.Add(text))
			{
				return text;
			}
		}
		return (string)(object)new NullReferenceException();
	}

	private static void Shuffle<T>(List<T> list)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected I4, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		object obj = list._size - 1;
		if ((nint)obj > 0)
		{
			do
			{
				int maxExclusive = obj + 1;
				int num = UnityEngine.Random.Range(0, maxExclusive);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C78240");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C78240");
				obj--;
			}
			while ((nint)obj > 0);
		}
	}

	public VaultCodeConfig()
	{
		List<FragmentHandOut> list = new List<FragmentHandOut>();
		HandOuts__BackingField = list;
		base._002Ector();
	}
}
