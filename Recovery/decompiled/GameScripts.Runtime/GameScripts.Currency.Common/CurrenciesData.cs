using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace GameScripts.Currency.Common;

[Serializable]
public class CurrenciesData
{
	private List<CurrencyData> CurrenciesList__BackingField;

	public List<CurrencyData> CurrenciesList
	{
		get
		{
			return CurrenciesList__BackingField;
		}
		private set
		{
			CurrenciesList__BackingField = value;
		}
	}

	public bool IsInitialMoneyApplied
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

	public CurrenciesData()
	{
		//IL_0025: Expected VT, but got I
		//IL_02aa: Expected I, but got Obj
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_009d: Expected I, but got Obj
		//IL_00fd: Expected I4, but got Obj
		//IL_010b: Expected I8, but got I4
		//IL_0143: Expected I, but got Obj
		//IL_0213: Expected I8, but got I
		//IL_0181: Expected Obj, but got I
		//IL_0191: Expected I8, but got I
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected Obj, but got Unknown
		//IL_01c2: Expected I, but got Obj
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected Obj, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected Obj, but got Unknown
		//IL_0248: Expected I8, but got I
		//IL_0250: Expected I, but got Obj
		List<CurrencyData> list = new List<CurrencyData>();
		CurrenciesList__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183658D08]");
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		Array values = Enum.GetValues(typeFromHandle);
		bool flag = (object)values.GetType() != typeof(CurrencyId[]);
		Array array = null;
		if (!flag)
		{
			array = values;
		}
		bool flag2 = array == null;
		nint num = (nint)typeof(CurrencyId[]);
		IndexOutOfRangeException ex = (IndexOutOfRangeException)(object)values;
		if (!flag2)
		{
			object obj = array + 32;
			Array array2 = null;
			num = (nint)typeof(CurrencyId[]);
			Array array3 = null;
			ulong amount = default;
			while (true)
			{
				Array array4 = array3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v137 @ r14_v3 (System.Array)+18]");
				if ((nint)array4 >= 0)
				{
					return;
				}
				List<System.__Canon> list2 = (List<System.__Canon>)(object)CurrenciesList__BackingField;
				Array array5 = array2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v137 @ r14_v3 (System.Array)+18]");
				if ((nint)array5 >= 0)
				{
					break;
				}
				CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, amount)
				{
					Id__BackingField = (CurrencyId)obj,
					Amount__BackingField = 0uL
				};
				nint num2 = 0;
				int version = list2._version + 1;
				list2._version = version;
				num = (nint)list2._items;
				int size = list2._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rdx_v8 (Il2CppClass<GameScripts.Currency.Common.CurrencyId[]>)+18]");
				if ((nint)size >= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ r8_v5 (Il2CppMethodInfo)+38]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ r8_v6+58]");
					amount = 0uL;
					list2.AddWithResize((System.__Canon)(object)currencyData);
					array2 = (Array)(array2 + 1);
					obj += 4;
					num = (nint)currencyData;
					array3 = array2;
					continue;
				}
				int size2 = list2._size + 1;
				list2._size = size2;
				int size3 = list2._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rdx_v8 (Il2CppClass<GameScripts.Currency.Common.CurrencyId[]>)+18]");
				bool flag3 = (nint)size3 >= (nint)0;
				amount = 0uL;
				if (flag3)
				{
					break;
				}
				array2 = (Array)(array2 + 1);
				obj += 4;
				amount = 0uL;
				num = (nint)currencyData;
				array3 = array2;
			}
			ex = new IndexOutOfRangeException();
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		throw new NullReferenceException();
	}

	public CurrencyData GetCurrencyData(CurrencyId currencyId)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		List<CurrencyData> list = CurrenciesList__BackingField;
		bool flag = CurrenciesList__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			CurrencyData result = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (CurrenciesList__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					list = CurrenciesList__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v6+10]");
					if ((nint)0 != (nint)currencyId)
					{
						obj2++;
						if (CurrenciesList__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (CurrenciesList__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					return result;
				}
				return null;
			}
		}
		return (CurrencyData)(object)new NullReferenceException();
	}
}
