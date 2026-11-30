using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Cpp2ILInjected;
using Unity.IL2CPP.Metadata;

namespace GameScripts.Currency.Common;

[Serializable]
public class Price
{
	private List<Currency> Currencies__BackingField;

	public List<Currency> Currencies
	{
		get
		{
			return Currencies__BackingField;
		}
		private set
		{
			Currencies__BackingField = value;
		}
	}

	public bool IsPayedOut
	{
		get
		{
			//IL_0024: Expected Obj, but got I4
			//IL_002d: Expected Obj, but got I4
			//IL_013c: Expected I4, but got Obj
			//IL_0091: Expected Obj, but got I
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected Obj, but got Unknown
			List<Currency> list = Currencies__BackingField;
			bool flag = Currencies__BackingField == null;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = default;
				while (true)
				{
					if ((nint)obj < list._size)
					{
						if (Currencies__BackingField == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj3 == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v4+10]");
						object obj4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v4+10]");
						if ((nint)0 == 0)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v5+18]");
						if ((nint)0 == 0)
						{
							list = Currencies__BackingField;
							obj2++;
							if (Currencies__BackingField == null)
							{
								break;
							}
							obj = obj2;
							continue;
						}
						return false;
					}
					return true;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsEmpty
	{
		get
		{
			//IL_0163: Expected I4, but got Obj
			//IL_0054: Expected Obj, but got I4
			//IL_005d: Expected Obj, but got I4
			//IL_00b8: Expected Obj, but got I
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Expected Obj, but got Unknown
			List<Currency> list = Currencies__BackingField;
			if (Currencies__BackingField != null)
			{
				if (list._size != 0)
				{
					object obj = 0;
					object obj2 = 0;
					object obj3 = default;
					while ((nint)obj < list._size)
					{
						if (Currencies__BackingField != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							if (obj3 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v7+10]");
								object obj4 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v7+10]");
								if ((nint)0 != 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v8+18]");
									if ((nint)0 != 0)
									{
										return false;
									}
									list = Currencies__BackingField;
									obj2++;
									if (Currencies__BackingField != null)
									{
										obj = obj2;
										continue;
									}
								}
							}
						}
						goto IL_0155;
					}
				}
				return true;
			}
			goto IL_0155;
			IL_0155:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public static Price One
	{
		get
		{
			//IL_00ba: Expected I8, but got I4
			//IL_002a: Expected I, but got Obj
			Currency[] array = new Currency[1];
			Currency currency = new Currency(CurrencyId.Bills, 1uL);
			if (currency != null)
			{
				nint num = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj = default;
				if (obj == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj2 = default;
					throw obj2;
				}
			}
			if (array.Length > 0)
			{
				array[0] = currency;
				return new Price(array);
			}
			return (Price)(object)new IndexOutOfRangeException();
		}
	}

	public Price()
	{
		List<Currency> list = new List<Currency>();
		Currencies__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	public Price(Price sourcePrice)
	{
		//IL_0036: Expected Obj, but got I4
		//IL_003f: Expected Obj, but got I4
		//IL_0091: Expected Obj, but got I
		//IL_00b5: Expected Obj, but got I
		//IL_0227: Expected I8, but got I4
		//IL_00ee: Expected I8, but got I
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected Obj, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		List<Currency> list = new List<Currency>();
		Currencies__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		List<Currency> list2 = new List<Currency>();
		Currencies__BackingField = list2;
		object obj = 0;
		object obj2 = 0;
		int num = default;
		while (true)
		{
			List<Currency> list3 = sourcePrice.Currencies__BackingField;
			if ((nint)obj2 < list3._size)
			{
				List<System.__Canon> list4 = (List<System.__Canon>)(object)Currencies__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rax_v11+10]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v13+10]");
				object obj4 = 0;
				Currency currency = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, 0uL);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ rax_v12+10]");
				currencyData.Id__BackingField = CurrencyId.Bills;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v14+18]");
				currencyData.Amount__BackingField = 0uL;
				currency.Data__BackingField = currencyData;
				CurrencyData currencyData2 = currency.Data__BackingField;
				currency.Set(currencyData2.Amount__BackingField);
				int version = list4._version + 1;
				list4._version = version;
				System.__Canon[] items = list4._items;
				if (list4._size >= items.Length)
				{
					list4.AddWithResize((System.__Canon)(object)currency);
					obj++;
					obj2 = obj;
				}
				else
				{
					int size = list4._size + 1;
					list4._size = size;
					items[num] = (System.__Canon)(object)currency;
					obj++;
					obj2 = obj;
				}
				continue;
			}
			break;
		}
	}

	public Price(Currency[] currencies)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0043: Expected I8, but got I
		//IL_004c: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_008e: Expected Obj, but got I
		//IL_00c7: Expected I8, but got I
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected Obj, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected Obj, but got Unknown
		//IL_020b: Expected I8, but got I
		//IL_0168: Expected Obj, but got I
		//IL_0178: Expected I8, but got I
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected Obj, but got Unknown
		List<Currency> list = new List<Currency>();
		Currencies__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		List<Currency> list2 = new List<Currency>();
		Currencies__BackingField = list2;
		object obj = currencies + 32;
		IntPtr intPtr = default;
		ulong amount = (ulong)(nint)intPtr;
		object obj2 = 0;
		object obj3 = 0;
		Price price = this;
		int num2 = default;
		while ((nint)obj3 < currencies.Length)
		{
			List<System.__Canon> list3 = (List<System.__Canon>)(object)price.Currencies__BackingField;
			object obj4 = obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v15+10]");
			object obj5 = 0;
			Currency currency = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, amount);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rcx_v12+10]");
			currencyData.Id__BackingField = CurrencyId.Bills;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rcx_v12+18]");
			currencyData.Amount__BackingField = 0uL;
			currency.Data__BackingField = currencyData;
			CurrencyData currencyData2 = currency.Data__BackingField;
			currency.Set(currencyData2.Amount__BackingField);
			nint num = 0;
			int version = list3._version + 1;
			list3._version = version;
			System.__Canon[] items = list3._items;
			if (list3._size >= items.Length)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r8_v5 (Il2CppMethodInfo)+38]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v326 @ r8_v6+58]");
				amount = 0uL;
				list3.AddWithResize((System.__Canon)(object)currency);
				obj2++;
				obj += 8;
				obj3 = obj2;
				price = this;
			}
			else
			{
				int size = list3._size + 1;
				list3._size = size;
				items[num2] = (System.__Canon)(object)currency;
				obj2++;
				obj += 8;
				amount = 0uL;
				obj3 = obj2;
				price = this;
			}
		}
	}

	public bool TryGet(CurrencyId currencyId)
	{
		Currency thisCurrency;
		return TryGet(currencyId, out thisCurrency);
	}

	public unsafe bool TryGet(CurrencyId currencyId, out Currency thisCurrency)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0187: Expected I4, but got Obj
		//IL_0091: Expected Obj, but got I
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		List<Currency> list = Currencies__BackingField;
		bool flag = Currencies__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj5 = default;
			while (true)
			{
				ref Currency reference;
				if ((nint)obj < list._size)
				{
					if (Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v6+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v6+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					list = Currencies__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v7+10]");
					if ((nint)0 != (nint)currencyId)
					{
						obj2++;
						if (Currencies__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					reference = ref *(Currency*)obj5;
					return true;
				}
				reference = ref *(Currency*)null;
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public bool Contains(CurrencyId currencyId)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_015c: Expected I4, but got Obj
		//IL_00b5: Expected Obj, but got I
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		List<Currency> list = Currencies__BackingField;
		bool flag = Currencies__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v6+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v6+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v7+10]");
					if ((nint)0 != (nint)currencyId)
					{
						list = Currencies__BackingField;
						obj2++;
						if (Currencies__BackingField == null)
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

	public bool Contains(Currency currency)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_01ad: Expected I4, but got Obj
		//IL_00b5: Expected Obj, but got I
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		List<Currency> list = Currencies__BackingField;
		bool flag = Currencies__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rax_v6+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rax_v6+10]");
					if ((nint)0 == 0 || currency == null)
					{
						break;
					}
					CurrencyData currencyData = currency.Data__BackingField;
					if (currency.Data__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v4+10]");
					if ((nint)0 != (nint)currencyData.Id__BackingField)
					{
						list = Currencies__BackingField;
						obj2++;
						if (Currencies__BackingField == null)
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

	public unsafe void TryAdd(Currency currency)
	{
		CurrencyData currencyData = currency.Data__BackingField;
		if (!TryGet(currencyData.Id__BackingField, out var thisCurrency))
		{
			CurrencyData currencyData2 = currency.Data__BackingField;
			List<System.__Canon> list = (List<System.__Canon>)(object)Currencies__BackingField;
			Currency currency2 = null;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			CurrencyData currencyData3 = new CurrencyData(CurrencyId.Bills, (ulong)(nint)(&thisCurrency));
			currencyData3.Id__BackingField = currencyData2.Id__BackingField;
			currencyData3.Amount__BackingField = currencyData2.Amount__BackingField;
			currency2.Data__BackingField = currencyData3;
			CurrencyData currencyData4 = currency2.Data__BackingField;
			currency2.Set(currencyData4.Amount__BackingField);
			int version = list._version + 1;
			list._version = version;
			System.__Canon[] items = list._items;
			if (list._size >= items.Length)
			{
				list.AddWithResize((System.__Canon)(object)currency2);
				return;
			}
			int size = list._size + 1;
			list._size = size;
			int num = default;
			items[num] = (System.__Canon)(object)currency2;
		}
		else
		{
			CurrencyData currencyData5 = currency.Data__BackingField;
			thisCurrency.Add(currencyData5.Amount__BackingField);
		}
	}

	public void TryReduce(Currency currency)
	{
		CurrencyData currencyData = currency.Data__BackingField;
		if (TryGet(currencyData.Id__BackingField, out var thisCurrency))
		{
			CurrencyData currencyData2 = currency.Data__BackingField;
			thisCurrency.Reduce(currencyData2.Amount__BackingField);
		}
	}

	public void ApplyOperations(PriceOperations operations)
	{
		//IL_0009: Expected I8, but got I4
		//IL_0012: Expected I8, but got I4
		//IL_00c1: Expected Obj, but got I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		ulong num = 0uL;
		ulong num2 = 0uL;
		PriceOperations.PriceOperation priceOperation = default;
		while (true)
		{
			List<PriceOperations.PriceOperation> list = operations.Operations__BackingField;
			if ((long)num >= (long)list._size)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (TryGet(priceOperation.Id__BackingField, out var thisCurrency))
			{
				bool flag = priceOperation.Operation__BackingField == PriceOperations.PriceOperation.OperationType.Add;
				if (!flag)
				{
					object obj = priceOperation.Operation__BackingField - 1;
					if (!flag)
					{
						object obj2 = obj - 1;
						ulong increase;
						if (!flag)
						{
							if ((nint)obj2 != 1)
							{
								break;
							}
							ulong value = priceOperation.Value;
							thisCurrency.Divide(value, out increase);
							num2++;
							num = num2;
						}
						else
						{
							ulong value2 = priceOperation.Value;
							thisCurrency.Multiply(value2, out increase);
							num2++;
							num = num2;
						}
					}
					else
					{
						ulong value3 = priceOperation.Value;
						thisCurrency.Reduce(value3);
						num2++;
						num = num2;
					}
					continue;
				}
				ulong value4 = priceOperation.Value;
				thisCurrency.Add(value4);
			}
			num2++;
			num = num2;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		throw ex;
	}

	public void Clear()
	{
		List<Currency> list = Currencies__BackingField;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
	}

	protected bool Equals(Price other)
	{
		//IL_003a: Expected I4, but got Obj
		if ((object)other != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2C70");
			bool result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public override bool Equals(object obj)
	{
		//IL_0074: Expected I, but got Obj
		//IL_007c: Expected I, but got Obj
		//IL_008c: Expected Obj, but got I
		//IL_00c8: Expected Obj, but got I
		if (obj != null)
		{
			if (this == obj)
			{
				return true;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_vm_object_is_inst\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180458E20");
			object obj2 = default;
			if (obj2 == null)
			{
				nint num = (nint)typeof(Price);
				nint num2 = (nint)obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rdx_v3 (Il2CppClass<GameScripts.Currency.Common.Price>)+128]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ r8_v3 (Il2CppClass<System.Object>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rdx_v3 (Il2CppClass<GameScripts.Currency.Common.Price>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ r8_v3 (Il2CppClass<System.Object>)+A8]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v12+FFFFFFF8+v171 @ rax_v9*8]");
					if (0 == (nint)typeof(Price))
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181BC2C70");
						bool result = default;
						return result;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				bool result2 = default;
				return result2;
			}
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0031: Expected I, but got Obj
		//IL_0041: Expected Obj, but got I
		//IL_0051: Expected Obj, but got I
		if (Currencies__BackingField != null)
		{
			List<Currency> list = Currencies__BackingField;
			nint num = (nint)list;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.Currency.Common.Currency>>)+150]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.Currency.Common.Currency>>)+158]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		}
		return 0;
	}

	public static Price operator +(Price a, Price b)
	{
		//IL_0203: Expected Obj, but got I4
		//IL_020c: Expected Obj, but got I4
		//IL_0060: Expected Obj, but got I
		//IL_00de: Expected Obj, but got I
		//IL_0233: Expected I8, but got I4
		//IL_0137: Expected I8, but got I
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		Price price = new Price(a);
		bool flag = (object)b == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj5 = default;
			while (true)
			{
				List<Currency> list = b.Currencies__BackingField;
				if (b.Currencies__BackingField == null)
				{
					break;
				}
				if ((nint)obj2 < list._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v7+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v7+10]");
					if ((nint)0 == 0 || b.Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj5 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v9+10]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v9+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					Currency currency = null;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, 0uL);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rax_v8+10]");
					currencyData.Id__BackingField = CurrencyId.Bills;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v10+18]");
					currencyData.Amount__BackingField = 0uL;
					currency.Data__BackingField = currencyData;
					CurrencyData currencyData2 = currency.Data__BackingField;
					if (currency.Data__BackingField == null)
					{
						break;
					}
					currency.Set(currencyData2.Amount__BackingField);
					if ((object)price == null)
					{
						break;
					}
					price.TryAdd(currency);
					obj++;
					obj2 = obj;
					continue;
				}
				return price;
			}
		}
		return (Price)(object)new NullReferenceException();
	}

	public static Price operator -(Price a, Price b)
	{
		//IL_01d7: Expected Obj, but got I4
		//IL_01e0: Expected Obj, but got I4
		//IL_0048: Expected Obj, but got I
		//IL_006c: Expected Obj, but got I
		//IL_01fe: Expected I8, but got I4
		//IL_00a5: Expected I8, but got I
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		Price price = new Price(a);
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			List<Currency> list = b.Currencies__BackingField;
			if ((nint)obj2 < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ rax_v7+10]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v9+10]");
				object obj4 = 0;
				Currency currency = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, 0uL);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v8+10]");
				currencyData.Id__BackingField = CurrencyId.Bills;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v10+18]");
				currencyData.Amount__BackingField = 0uL;
				currency.Data__BackingField = currencyData;
				CurrencyData currencyData2 = currency.Data__BackingField;
				currency.Set(currencyData2.Amount__BackingField);
				CurrencyData currencyData3 = currency.Data__BackingField;
				if (currency.Data__BackingField == null)
				{
					break;
				}
				if (price.TryGet(currencyData3.Id__BackingField, out var thisCurrency))
				{
					CurrencyData currencyData4 = currency.Data__BackingField;
					if (currency.Data__BackingField == null || thisCurrency == null)
					{
						break;
					}
					thisCurrency.Reduce(currencyData4.Amount__BackingField);
				}
				obj++;
				obj2 = obj;
				continue;
			}
			return price;
		}
		return (Price)(object)new NullReferenceException();
	}

	public static Price operator *(Price a, ulong multiplier)
	{
		//IL_0220: Expected Obj, but got I4
		//IL_0229: Expected Obj, but got I4
		//IL_0067: Expected Obj, but got I
		//IL_008b: Expected Obj, but got I
		//IL_024f: Expected I8, but got I4
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		Price price = new Price();
		object obj = 0;
		object obj2 = 0;
		ulong num = multiplier;
		int num3 = default;
		while (true)
		{
			List<Currency> list = a.Currencies__BackingField;
			if ((nint)obj2 < list._size)
			{
				List<System.__Canon> list2 = (List<System.__Canon>)(object)price.Currencies__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rax_v11+10]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v153 @ rax_v13+10]");
				object obj4 = 0;
				Currency currency = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ rax_v14+18]");
				ulong num2 = 0 * num;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, 0uL);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v12+10]");
				currencyData.Id__BackingField = CurrencyId.Bills;
				currencyData.Amount__BackingField = num2;
				currency.Data__BackingField = currencyData;
				CurrencyData currencyData2 = currency.Data__BackingField;
				currency.Set(currencyData2.Amount__BackingField);
				int version = list2._version + 1;
				list2._version = version;
				System.__Canon[] items = list2._items;
				if (list2._size >= items.Length)
				{
					list2.AddWithResize((System.__Canon)(object)currency);
					obj++;
					obj2 = obj;
					num = multiplier;
					continue;
				}
				int size = list2._size + 1;
				list2._size = size;
				if (list2._size >= items.Length)
				{
					break;
				}
				items[num3] = (System.__Canon)(object)currency;
				obj++;
				obj2 = obj;
				num = multiplier;
				continue;
			}
			return price;
		}
		return (Price)(object)new IndexOutOfRangeException();
	}

	public static Price operator /(Price a, ulong divider)
	{
		//IL_01fe: Expected Obj, but got I4
		//IL_0207: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I
		//IL_0079: Expected Obj, but got I
		//IL_0225: Expected I8, but got I4
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		Price price = new Price();
		object obj = 0;
		object obj2 = 0;
		int num2 = default;
		while (true)
		{
			List<Currency> list = a.Currencies__BackingField;
			if ((nint)obj2 < list._size)
			{
				List<System.__Canon> list2 = (List<System.__Canon>)(object)price.Currencies__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rax_v9+10]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rax_v11+10]");
				object obj4 = 0;
				Currency currency = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, 0uL);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v10+10]");
				currencyData.Id__BackingField = CurrencyId.Bills;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v12+18]");
				long num = 0L / (long)divider;
				currencyData.Amount__BackingField = (ulong)num;
				currency.Data__BackingField = currencyData;
				CurrencyData currencyData2 = currency.Data__BackingField;
				currency.Set(currencyData2.Amount__BackingField);
				int version = list2._version + 1;
				list2._version = version;
				System.__Canon[] items = list2._items;
				if (list2._size >= items.Length)
				{
					list2.AddWithResize((System.__Canon)(object)currency);
					obj++;
					obj2 = obj;
					continue;
				}
				int size = list2._size + 1;
				list2._size = size;
				if (list2._size >= items.Length)
				{
					break;
				}
				items[num2] = (System.__Canon)(object)currency;
				obj++;
				obj2 = obj;
				continue;
			}
			return price;
		}
		return (Price)(object)new IndexOutOfRangeException();
	}

	public static Price operator *(Price a, double multiplier)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_006c: Expected Obj, but got I
		//IL_0090: Expected Obj, but got I
		//IL_00b2: Expected Obj, but got I
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_02f8: Expected Obj, but got I4
		//IL_0301: Expected Obj, but got I4
		//IL_0332: Expected I8, but got I4
		//IL_014e: Expected Obj, but got I4
		//IL_0190: Expected I8, but got Obj
		//IL_0169: Expected Obj, but got I8
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected Obj, but got Unknown
		Price price = new Price();
		object obj = 0;
		object obj2 = 0;
		int num2 = default;
		while (true)
		{
			List<Currency> list = a.Currencies__BackingField;
			if ((nint)obj2 < list._size)
			{
				List<System.__Canon> list2 = (List<System.__Canon>)(object)price.Currencies__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v11+10]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ rax_v13+10]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v10+18]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v10+18]");
				object obj5 = num ^ 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v10+18]");
				object obj6 = 0 & obj5;
				bool flag = (nint)obj6 < 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rcx_v10+18]");
				bool flag2 = (nint)0 < (nint)0;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rcx\"");
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rax\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm0\"");
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"mulsd xmm0,xmm7\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm6\"");
				bool flag3 = flag2 == flag;
				object obj7 = !flag3;
				object obj8 = 0;
				if (obj7 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"subsd xmm0,xmm6\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,xmm6\"");
					bool flag4 = flag2 == flag;
					obj8 = 0;
					if (!flag4)
					{
						obj8 = -9223372036854775808L;
					}
				}
				Currency currency = null;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, 0uL);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rax_v12+10]");
				currencyData.Id__BackingField = CurrencyId.Bills;
				currencyData.Amount__BackingField = (ulong)(long)obj8;
				currency.Data__BackingField = currencyData;
				CurrencyData currencyData2 = currency.Data__BackingField;
				currency.Set(currencyData2.Amount__BackingField);
				int version = list2._version + 1;
				list2._version = version;
				System.__Canon[] items = list2._items;
				if (list2._size >= items.Length)
				{
					list2.AddWithResize((System.__Canon)(object)currency);
					obj++;
					obj2 = obj;
					continue;
				}
				int size = list2._size + 1;
				list2._size = size;
				if (list2._size >= items.Length)
				{
					break;
				}
				items[num2] = (System.__Canon)(object)currency;
				obj++;
				obj2 = obj;
				continue;
			}
			return price;
		}
		return (Price)(object)new IndexOutOfRangeException();
	}

	public static Price operator *(Price a, int multiplier)
	{
		//IL_000d: Expected I8, but got I4
		return a * (ulong)multiplier;
	}

	public static bool operator >(Price a, Price b)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_025d: Expected I4, but got Obj
		//IL_00c2: Expected Obj, but got I
		//IL_0188: Expected I8, but got I4
		//IL_01c4: Expected Obj, but got I
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		bool flag = (object)b == null;
		object obj = 0;
		object obj2 = 0;
		bool result = false;
		if (!flag)
		{
			object obj3 = default;
			object obj5 = default;
			while (true)
			{
				List<Currency> list = b.Currencies__BackingField;
				if (b.Currencies__BackingField == null)
				{
					break;
				}
				if ((nint)obj < list._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rax_v7+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rax_v7+10]");
					if ((nint)0 == 0 || (object)a == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v177 @ rdx_v6+10]");
					bool flag2 = a.TryGet(CurrencyId.Bills, out var thisCurrency);
					ulong num;
					if (thisCurrency != null)
					{
						CurrencyData currencyData = thisCurrency.Data__BackingField;
						if (thisCurrency.Data__BackingField == null)
						{
							break;
						}
						num = currencyData.Amount__BackingField;
					}
					else
					{
						num = 0uL;
					}
					if (b.Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj5 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v11+10]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v11+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					ulong num2 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v12+18]");
					if ((long)num2 > 0L)
					{
						obj2++;
						obj = obj2;
						result = true;
						continue;
					}
					return false;
				}
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <(Price a, Price b)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_025d: Expected I4, but got Obj
		//IL_00c2: Expected Obj, but got I
		//IL_0188: Expected I8, but got I4
		//IL_01c4: Expected Obj, but got I
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		bool flag = (object)b == null;
		object obj = 0;
		object obj2 = 0;
		bool result = false;
		if (!flag)
		{
			object obj3 = default;
			object obj5 = default;
			while (true)
			{
				List<Currency> list = b.Currencies__BackingField;
				if (b.Currencies__BackingField == null)
				{
					break;
				}
				if ((nint)obj < list._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rax_v7+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rax_v7+10]");
					if ((nint)0 == 0 || (object)a == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v177 @ rdx_v6+10]");
					bool flag2 = a.TryGet(CurrencyId.Bills, out var thisCurrency);
					ulong num;
					if (thisCurrency != null)
					{
						CurrencyData currencyData = thisCurrency.Data__BackingField;
						if (thisCurrency.Data__BackingField == null)
						{
							break;
						}
						num = currencyData.Amount__BackingField;
					}
					else
					{
						num = 0uL;
					}
					if (b.Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj5 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v11+10]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v11+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					ulong num2 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rax_v12+18]");
					if ((long)num2 < 0L)
					{
						obj2++;
						obj = obj2;
						result = true;
						continue;
					}
					return false;
				}
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator >=(Price a, Price b)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_0249: Expected I4, but got Obj
		//IL_00b9: Expected Obj, but got I
		//IL_017f: Expected I8, but got I4
		//IL_01bb: Expected Obj, but got I
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		bool flag = (object)b == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj5 = default;
			while (true)
			{
				List<Currency> list = b.Currencies__BackingField;
				if (b.Currencies__BackingField == null)
				{
					break;
				}
				if ((nint)obj < list._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v7+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v7+10]");
					if ((nint)0 == 0 || (object)a == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rdx_v5+10]");
					bool flag2 = a.TryGet(CurrencyId.Bills, out var thisCurrency);
					ulong num;
					if (thisCurrency != null)
					{
						CurrencyData currencyData = thisCurrency.Data__BackingField;
						if (thisCurrency.Data__BackingField == null)
						{
							break;
						}
						num = currencyData.Amount__BackingField;
					}
					else
					{
						num = 0uL;
					}
					if (b.Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj5 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v11+10]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v11+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					ulong num2 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v12+18]");
					if ((long)num2 >= 0L)
					{
						obj2++;
						obj = obj2;
						continue;
					}
					return false;
				}
				return true;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <=(Price a, Price b)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_0249: Expected I4, but got Obj
		//IL_00b9: Expected Obj, but got I
		//IL_017f: Expected I8, but got I4
		//IL_01bb: Expected Obj, but got I
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		bool flag = (object)b == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj5 = default;
			while (true)
			{
				List<Currency> list = b.Currencies__BackingField;
				if (b.Currencies__BackingField == null)
				{
					break;
				}
				if ((nint)obj < list._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v7+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v7+10]");
					if ((nint)0 == 0 || (object)a == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rdx_v5+10]");
					bool flag2 = a.TryGet(CurrencyId.Bills, out var thisCurrency);
					ulong num;
					if (thisCurrency != null)
					{
						CurrencyData currencyData = thisCurrency.Data__BackingField;
						if (thisCurrency.Data__BackingField == null)
						{
							break;
						}
						num = currencyData.Amount__BackingField;
					}
					else
					{
						num = 0uL;
					}
					if (b.Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj5 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v11+10]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v11+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					ulong num2 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v12+18]");
					if ((long)num2 <= 0L)
					{
						obj2++;
						obj = obj2;
						continue;
					}
					return false;
				}
				return true;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator ==(Price a, Price b)
	{
		//IL_02ee: Expected I4, but got Obj
		//IL_00d8: Expected Obj, but got I4
		//IL_0170: Expected Obj, but got I
		//IL_0224: Expected Obj, but got I
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected Obj, but got Unknown
		if ((object)a != b)
		{
			if ((object)a != null && (object)b != null)
			{
				List<Currency> list = a.Currencies__BackingField;
				if (a.Currencies__BackingField != null)
				{
					List<Currency> list2 = b.Currencies__BackingField;
					if (b.Currencies__BackingField != null)
					{
						bool flag = list._size != list2._size;
						object obj = 0;
						if (flag)
						{
							goto IL_02d4;
						}
						object obj2 = default;
						object obj4 = default;
						while (true)
						{
							List<Currency> list3 = a.Currencies__BackingField;
							if (a.Currencies__BackingField == null)
							{
								break;
							}
							if ((nint)obj < list3._size)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj2 == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ rax_v11+10]");
								object obj3 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ rax_v11+10]");
								if ((nint)0 == 0)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rdx_v6+10]");
								if (b.TryGet(CurrencyId.Bills, out var thisCurrency))
								{
									if (a.Currencies__BackingField == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
									if (obj4 == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ rax_v13+10]");
									object obj5 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ rax_v13+10]");
									if ((nint)0 == 0 || thisCurrency == null)
									{
										break;
									}
									CurrencyData currencyData = thisCurrency.Data__BackingField;
									if (thisCurrency.Data__BackingField == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v10+18]");
									if (0 == currencyData.Amount__BackingField)
									{
										obj++;
										continue;
									}
								}
								goto IL_02d4;
							}
							goto IL_02da;
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_02d4;
		}
		goto IL_02da;
		IL_02da:
		return true;
		IL_02d4:
		return false;
	}

	public static bool operator !=(Price a, Price b)
	{
		//IL_02ee: Expected I4, but got Obj
		//IL_00d8: Expected Obj, but got I4
		//IL_0170: Expected Obj, but got I
		//IL_0224: Expected Obj, but got I
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected Obj, but got Unknown
		if ((object)a != b)
		{
			if ((object)a != null && (object)b != null)
			{
				List<Currency> list = a.Currencies__BackingField;
				if (a.Currencies__BackingField != null)
				{
					List<Currency> list2 = b.Currencies__BackingField;
					if (b.Currencies__BackingField != null)
					{
						bool flag = list._size != list2._size;
						object obj = 0;
						if (flag)
						{
							goto IL_02d4;
						}
						object obj2 = default;
						object obj4 = default;
						while (true)
						{
							List<Currency> list3 = a.Currencies__BackingField;
							if (a.Currencies__BackingField == null)
							{
								break;
							}
							if ((nint)obj < list3._size)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
								if (obj2 == null)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ rax_v11+10]");
								object obj3 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ rax_v11+10]");
								if ((nint)0 == 0)
								{
									break;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rdx_v6+10]");
								if (b.TryGet(CurrencyId.Bills, out var thisCurrency))
								{
									if (a.Currencies__BackingField == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
									if (obj4 == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ rax_v13+10]");
									object obj5 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ rax_v13+10]");
									if ((nint)0 == 0 || thisCurrency == null)
									{
										break;
									}
									CurrencyData currencyData = thisCurrency.Data__BackingField;
									if (thisCurrency.Data__BackingField == null)
									{
										break;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rcx_v10+18]");
									if (0 == currencyData.Amount__BackingField)
									{
										obj++;
										continue;
									}
								}
								goto IL_02d4;
							}
							goto IL_02da;
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_02d4;
		}
		goto IL_02da;
		IL_02da:
		return false;
		IL_02d4:
		return true;
	}

	public unsafe static Price Lerp(Price a, Price b, float t)
	{
		//IL_06b8: Invalid comparison between I4 and F4
		//IL_002c: Expected F4, but got I4
		//IL_0124: Expected Obj, but got I
		//IL_02c9: Expected I, but got Obj
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_0220: Expected Obj, but got I
		//IL_02e6: Expected VT, but got Ref
		//IL_0724: Expected VT, but got Obj
		//IL_0740: Expected Obj, but got VT
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_079b: Invalid comparison between I4 and F4
		//IL_0349: Expected Obj, but got I
		//IL_04d8: Expected F4, but got I4
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Expected Obj, but got Unknown
		//IL_04bd: Expected Obj, but got I
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Expected Obj, but got Unknown
		//IL_03ad: Expected VT, but got Obj
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Expected Obj, but got Unknown
		//IL_0411: Expected Obj, but got I
		//IL_0447: Expected Obj, but got I
		float num;
		if (0f > t)
		{
			num = 0f;
		}
		else
		{
			bool flag = !(t > 1f);
			num = t;
			if (!flag)
			{
				num = 1f;
			}
		}
		Price price = new Price();
		HashSet<CurrencyId> hashSet = (HashSet<CurrencyId>)(object)new HashSet<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
		((HashSet<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)hashSet)._002Ector();
		bool flag2 = (object)a == null;
		List<Currency> list = null;
		List<Currency> list2 = null;
		if (!flag2)
		{
			object obj = default;
			object obj3 = default;
			HashSet<CurrencyId>.Enumerator enumerator = default;
			object obj5 = default;
			CurrencyId currencyId = default;
			object obj7 = default;
			ulong amount = default;
			Price price4 = default;
			while (true)
			{
				List<Currency> list3 = a.Currencies__BackingField;
				if (a.Currencies__BackingField == null)
				{
					break;
				}
				if ((nint)list2 < list3._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ rax_v70+10]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ rax_v70+10]");
					if ((nint)0 == 0 || hashSet == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v180 @ rdx_v34+10]");
					bool flag3 = hashSet.Add(CurrencyId.Bills);
					list = (List<Currency>)(list + 1);
					list2 = list;
					continue;
				}
				bool flag4 = (object)b == null;
				List<Currency> list4 = null;
				List<Currency> list5 = null;
				if (flag4)
				{
					break;
				}
				while (true)
				{
					List<Currency> list6 = b.Currencies__BackingField;
					if (b.Currencies__BackingField == null)
					{
						break;
					}
					if ((nint)list5 < list6._size)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj3 == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v285 @ rax_v68+10]");
						object obj4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v285 @ rax_v68+10]");
						if ((nint)0 == 0 || hashSet == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ rdx_v31+10]");
						bool flag5 = hashSet.Add(CurrencyId.Bills);
						list4 = (List<Currency>)(list4 + 1);
						list5 = list4;
						continue;
					}
					if (hashSet == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E9740");
					List<Currency> list7 = null;
					nint num2 = unchecked((nint)null);
					Price price2 = b;
					while (true)
					{
						if (enumerator.MoveNext())
						{
							List<Currency> list8 = list7;
							HashSet<CurrencyId>.Enumerator enumerator2 = (HashSet<CurrencyId>.Enumerator)(&enumerator);
							List<Currency> list10;
							Price price3;
							while (true)
							{
								HashSet<CurrencyId>.Enumerator enumerator3 = (HashSet<CurrencyId>.Enumerator)a.Currencies__BackingField;
								bool flag6 = a.Currencies__BackingField == null;
								price3 = (Price)enumerator2;
								if (!flag6)
								{
									List<Currency> list9 = list8;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v852 @ rax_v42 (System.Collections.Generic.HashSet`1<GameScripts.Currency.Common.CurrencyId>+Enumerator<GameScripts.Currency.Common.CurrencyId>)+18]");
									if ((nint)list9 < 0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
										if (obj5 != null)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v563 @ rax_v63+10]");
											object obj6 = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v563 @ rax_v63+10]");
											if ((nint)0 != 0)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v467 @ rax_v64+10]");
												if ((nint)0 != (nint)currencyId)
												{
													list8 = (List<Currency>)(list8 + 1);
													enumerator2 = (HashSet<CurrencyId>.Enumerator)a.Currencies__BackingField;
													continue;
												}
												if (a.Currencies__BackingField != null)
												{
													Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
													if (obj7 != null)
													{
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ stack_8_v16+10]");
														object obj8 = 0;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v306 @ stack_8_v16+10]");
														if ((nint)0 != 0)
														{
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ rdi_v25+18]");
															list10 = (List<Currency>)0;
															break;
														}
														throw new NullReferenceException();
													}
													throw new NullReferenceException();
												}
												throw new NullReferenceException();
											}
											throw new NullReferenceException();
										}
										throw new NullReferenceException();
									}
									list10 = list7;
									break;
								}
								throw new NullReferenceException();
							}
							if (price2.TryGet(currencyId, out var thisCurrency))
							{
								bool flag7 = thisCurrency == null;
								price3 = price2;
								if (flag7)
								{
									throw new NullReferenceException();
								}
								price3 = (Price)(object)thisCurrency.Data__BackingField;
								if (thisCurrency.Data__BackingField == null)
								{
									throw new NullReferenceException();
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v826 @ rcx_v9 (GameScripts.Currency.Common.Price)+18]");
								price3 = (Price)0;
							}
							else
							{
								price3 = (Price)(object)list7;
							}
							float num3;
							if (0f > num)
							{
								num3 = 0f;
							}
							else
							{
								num3 = ((!(num > 1f)) ? num : 1f);
							}
							if ((nint)price3 >= 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rcx\"");
							}
							else
							{
								price3 = (Price)(price3 & 1);
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rax\"");
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm0\"");
							}
							if ((nint)list10 >= 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rdi\"");
							}
							else
							{
								object obj9 = (object)list10 >> 1;
								object obj10 = list10 & 1;
								price3 = (Price)(obj9 | obj10);
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rcx\"");
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm0\"");
							}
							float num4 = 0f * num3;
							if ((nint)list10 >= 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rdi\"");
							}
							else
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rax\"");
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"addsd xmm0,xmm0\"");
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
							if ((object)price == null)
							{
								break;
							}
							Currency currency = new Currency(currencyId, amount);
							bool flag8 = price.Currencies__BackingField == null;
							price3 = (Price)(object)currency;
							if (!flag8)
							{
								price.Currencies__BackingField.Add(currency);
								list7 = null;
								num2 = 0;
								price2 = price4;
								continue;
							}
							throw new NullReferenceException();
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						return price;
					}
					throw new NullReferenceException();
				}
				break;
			}
		}
		throw new NullReferenceException();
	}

	public override string ToString()
	{
		//IL_0134: Expected I, but got Obj
		//IL_0144: Expected Obj, but got I
		//IL_0170: Expected Obj, but got I4
		//IL_0179: Expected Obj, but got I4
		//IL_00c0: Expected Obj, but got I4
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929184]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		nint num = (nint)typeof(string);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v2 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		List<Currency> list = Currencies__BackingField;
		string text = (string)obj;
		bool flag = Currencies__BackingField == null;
		object obj2 = 0;
		object obj3 = 0;
		if (!flag)
		{
			object arg = default;
			while (true)
			{
				if ((nint)obj3 < list._size)
				{
					if (Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					string text2 = $"{arg}";
					string text3 = text + text2;
					List<Currency> list2 = Currencies__BackingField;
					if (Currencies__BackingField == null)
					{
						break;
					}
					object obj4 = list2._size - 1;
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
					text = text3;
					if (!flag2)
					{
						string text4 = text3 + ", ";
						text = text4;
					}
					list = Currencies__BackingField;
					obj2++;
					if (Currencies__BackingField == null)
					{
						break;
					}
					obj3 = obj2;
					continue;
				}
				return text;
			}
		}
		return (string)(object)new NullReferenceException();
	}

	public Price Normalize()
	{
		//IL_01aa: Expected Obj, but got I4
		//IL_01b3: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I
		//IL_01da: Expected I8, but got I4
		//IL_00ad: Expected I8, but got I4
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		Price price = new Price();
		List<Currency> list = Currencies__BackingField;
		bool flag = Currencies__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			while (true)
			{
				if ((nint)obj2 < list._size)
				{
					if (Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rax_v6+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rax_v6+10]");
					if ((nint)0 == 0)
					{
						break;
					}
					Currency currency = null;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, 0uL);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v7+10]");
					currencyData.Id__BackingField = CurrencyId.Bills;
					currencyData.Amount__BackingField = 1uL;
					currency.Data__BackingField = currencyData;
					CurrencyData currencyData2 = currency.Data__BackingField;
					if (currency.Data__BackingField == null)
					{
						break;
					}
					currency.Set(currencyData2.Amount__BackingField);
					if ((object)price == null)
					{
						break;
					}
					price.TryAdd(currency);
					list = Currencies__BackingField;
					obj++;
					if (Currencies__BackingField == null)
					{
						break;
					}
					obj2 = obj;
					continue;
				}
				return price;
			}
		}
		return (Price)(object)new NullReferenceException();
	}

	public string ToSingleLineStringWithPlus()
	{
		//IL_0210: Expected Obj, but got I4
		//IL_0219: Expected Obj, but got I4
		//IL_01aa: Expected I, but got Obj
		//IL_01ba: Expected Obj, but got I
		//IL_01ca: Expected Obj, but got I
		//IL_00f9: Expected Obj, but got I4
		//IL_0113: Expected Obj, but got I4
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_013c: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929187]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<Currency> list = Currencies__BackingField;
		bool flag = Currencies__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			Currency currency = default;
			while (true)
			{
				if ((nint)obj2 < list._size)
				{
					if (Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (currency == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929170]");
					if ((nint)0 == 0)
					{
						_ = 1;
					}
					string text = currency.ToSingleLineString();
					string value = "+" + text;
					if (stringBuilder == null)
					{
						break;
					}
					StringBuilder stringBuilder2 = stringBuilder.Append(value);
					List<Currency> list2 = Currencies__BackingField;
					if (Currencies__BackingField == null)
					{
						break;
					}
					object obj3 = list2._size - 1;
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj4 = 0;
					if (!flag2)
					{
						StringBuilder stringBuilder3 = stringBuilder.Append(" ");
						obj4 = 0;
					}
					list = Currencies__BackingField;
					obj++;
					if (Currencies__BackingField == null)
					{
						break;
					}
					obj2 = obj;
					continue;
				}
				if (stringBuilder != null)
				{
					nint num = (nint)stringBuilder;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ rdx_v3 (Il2CppClass<System.Text.StringBuilder>)+160]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v203 @ rdx_v3 (Il2CppClass<System.Text.StringBuilder>)+168]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v187 @ rax_v6 (should have been resolved before IL gen)");
				}
				break;
			}
		}
		return (string)(object)new NullReferenceException();
	}

	public string ToSingleLineString()
	{
		//IL_022b: Expected Obj, but got I4
		//IL_0234: Expected Obj, but got I4
		//IL_01c5: Expected I, but got Obj
		//IL_01d5: Expected Obj, but got I
		//IL_01e5: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I4
		//IL_012e: Expected Obj, but got I4
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_0157: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929188]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<Currency> list = Currencies__BackingField;
		bool flag = Currencies__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			Currency currency = default;
			while (true)
			{
				if ((nint)obj2 < list._size)
				{
					if (Currencies__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (currency == null)
					{
						break;
					}
					string value = currency.ToSingleLineString();
					if (stringBuilder == null)
					{
						break;
					}
					StringBuilder stringBuilder2 = stringBuilder.Append(value);
					List<Currency> list2 = Currencies__BackingField;
					if (Currencies__BackingField == null)
					{
						break;
					}
					object obj3 = list2._size - 1;
					bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj4 = 0;
					if (!flag2)
					{
						StringBuilder stringBuilder3 = stringBuilder.Append(" ");
						obj4 = 0;
					}
					list = Currencies__BackingField;
					obj++;
					if (Currencies__BackingField == null)
					{
						break;
					}
					obj2 = obj;
					continue;
				}
				if (stringBuilder != null)
				{
					nint num = (nint)stringBuilder;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ rdx_v4 (Il2CppClass<System.Text.StringBuilder>)+160]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ rdx_v4 (Il2CppClass<System.Text.StringBuilder>)+168]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v172 @ rax_v8 (should have been resolved before IL gen)");
				}
				break;
			}
		}
		return (string)(object)new NullReferenceException();
	}
}
