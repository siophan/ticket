using System;
using Cpp2ILInjected;
using GameScripts.Utilities.Extensions;

namespace GameScripts.Currency.Common;

[Serializable]
public class Currency
{
	private CurrencyData Data__BackingField;

	private Action<ulong> m_OnChanged;

	private Action<ulong> m_OnIncrease;

	private Action<ulong> m_OnDecrease;

	private static Action<Currency> m_OnCurrencyChanged;

	public CurrencyData Data
	{
		get
		{
			return Data__BackingField;
		}
		private set
		{
			Data__BackingField = value;
		}
	}

	public bool IsEmpty
	{
		get
		{
			//IL_0050: Expected I4, but got Obj
			CurrencyData currencyData = Data__BackingField;
			if (Data__BackingField != null)
			{
				return currencyData.Amount__BackingField == 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public CurrencyId Id
	{
		get
		{
			//IL_0041: Expected I4, but got Obj
			CurrencyData currencyData = Data__BackingField;
			if (Data__BackingField != null)
			{
				return currencyData.Id__BackingField;
			}
			NullReferenceException ex = new NullReferenceException();
			return (CurrencyId)ex;
		}
	}

	public ulong Amount
	{
		get
		{
			//IL_0041: Expected I8, but got Obj
			CurrencyData currencyData = Data__BackingField;
			if (Data__BackingField != null)
			{
				return currencyData.Amount__BackingField;
			}
			NullReferenceException ex = new NullReferenceException();
			return (ulong)(long)ex;
		}
	}

	public event Action<ulong> OnChanged
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnChanged;
			Action<ulong> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<ulong> onChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ulong>);
					onChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnChanged)
				{
					this.m_OnChanged = onChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnChanged;
				}
				object obj4 = this + 24;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnChanged;
			Action<ulong> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<ulong> onChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ulong>);
					onChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnChanged)
				{
					this.m_OnChanged = onChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnChanged;
				}
				object obj4 = this + 24;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action<ulong> OnIncrease
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnIncrease;
			Action<ulong> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<ulong> onIncrease;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onIncrease = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ulong>);
					onIncrease = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnIncrease;
				Delegate obj3;
				if ((object)obj == this.m_OnIncrease)
				{
					this.m_OnIncrease = onIncrease;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnIncrease;
				}
				object obj4 = this + 32;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnIncrease;
			Action<ulong> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<ulong> onIncrease;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onIncrease = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ulong>);
					onIncrease = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnIncrease;
				Delegate obj3;
				if ((object)obj == this.m_OnIncrease)
				{
					this.m_OnIncrease = onIncrease;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnIncrease;
				}
				object obj4 = this + 32;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public event Action<ulong> OnDecrease
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnDecrease;
			Action<ulong> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<ulong> onDecrease;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onDecrease = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ulong>);
					onDecrease = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnDecrease;
				Delegate obj3;
				if ((object)obj == this.m_OnDecrease)
				{
					this.m_OnDecrease = onDecrease;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnDecrease;
				}
				object obj4 = this + 40;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnDecrease;
			Action<ulong> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<ulong> onDecrease;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onDecrease = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<ulong>);
					onDecrease = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnDecrease;
				Delegate obj3;
				if ((object)obj == this.m_OnDecrease)
				{
					this.m_OnDecrease = onDecrease;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnDecrease;
				}
				object obj4 = this + 40;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public static event Action<Currency> OnCurrencyChanged
	{
		add
		{
			//IL_00ea: Expected I, but got Obj
			//IL_00fa: Expected Obj, but got I
			//IL_000e: Expected Obj, but got I4
			//IL_0050: Expected I, but got Obj
			//IL_0060: Expected Obj, but got I
			nint num = (nint)typeof(Currency);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
			object obj = 0;
			Delegate obj2 = (Delegate)obj;
			object obj5 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Combine(obj2, value);
				object obj4;
				if ((object)obj3 == null)
				{
					obj4 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj5 == null;
					obj4 = obj5;
					if (flag)
					{
						break;
					}
				}
				nint num2 = (nint)typeof(Currency);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v5 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
				object obj6 = 0;
				bool flag2 = obj2 == obj6;
				Delegate obj7;
				if (obj2 == obj6)
				{
					obj6 = obj4;
					obj7 = obj2;
				}
				else
				{
					obj7 = (Delegate)obj6;
				}
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj7;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00ea: Expected I, but got Obj
			//IL_00fa: Expected Obj, but got I
			//IL_000e: Expected Obj, but got I4
			//IL_0050: Expected I, but got Obj
			//IL_0060: Expected Obj, but got I
			nint num = (nint)typeof(Currency);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
			object obj = 0;
			Delegate obj2 = (Delegate)obj;
			object obj5 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Remove(obj2, value);
				object obj4;
				if ((object)obj3 == null)
				{
					obj4 = 0;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = obj5 == null;
					obj4 = obj5;
					if (flag)
					{
						break;
					}
				}
				nint num2 = (nint)typeof(Currency);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rcx_v5 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
				object obj6 = 0;
				bool flag2 = obj2 == obj6;
				Delegate obj7;
				if (obj2 == obj6)
				{
					obj6 = obj4;
					obj7 = obj2;
				}
				else
				{
					obj7 = (Delegate)obj6;
				}
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj7;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public Currency(CurrencyId id, ulong amount)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		Data__BackingField = new CurrencyData(CurrencyId.Bills, amount)
		{
			Id__BackingField = id,
			Amount__BackingField = amount
		};
		CurrencyData currencyData = Data__BackingField;
		Set(currencyData.Amount__BackingField);
	}

	public Currency(CurrencyData data)
	{
		Data__BackingField = data;
		CurrencyData currencyData = Data__BackingField;
		Set(currencyData.Amount__BackingField);
	}

	public void Add(ulong amount)
	{
		//IL_00b4: Expected I, but got Obj
		//IL_00c4: Expected Obj, but got I
		if (amount != 0)
		{
			CurrencyData currencyData = Data__BackingField;
			ulong num = currencyData.Amount__BackingField + amount;
			currencyData.Amount__BackingField = num;
			Action<ulong> onChanged = this.m_OnChanged;
			if (this.m_OnChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v85 @ rcx_v3 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
			}
			nint num2 = (nint)typeof(Currency);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v5 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
			object obj = 0;
			object obj2 = obj;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v124 @ rcx_v6+18] (should have been resolved before IL gen)");
			}
			Action<ulong> onIncrease = this.m_OnIncrease;
			if (this.m_OnIncrease != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v62 @ rcx_v8 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	public void Reduce(ulong amount)
	{
		//IL_0067: Expected I8, but got I4
		//IL_0117: Expected I, but got Obj
		//IL_0127: Expected Obj, but got I
		if (amount != 0)
		{
			CurrencyData currencyData = Data__BackingField;
			if ((long)currencyData.Amount__BackingField >= (long)amount)
			{
				ulong num = currencyData.Amount__BackingField - amount;
				currencyData.Amount__BackingField = num;
			}
			else
			{
				currencyData.Amount__BackingField = 0uL;
			}
			Action<ulong> onChanged = this.m_OnChanged;
			if (this.m_OnChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v116 @ rcx_v3 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
			}
			nint num2 = (nint)typeof(Currency);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ rax_v6 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
			object obj = 0;
			object obj2 = obj;
			if (obj != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v138 @ rcx_v6+18] (should have been resolved before IL gen)");
			}
			Action<ulong> onDecrease = this.m_OnDecrease;
			if (this.m_OnDecrease != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v62 @ rcx_v8 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	public unsafe void Multiply(ulong multiplier, out ulong increase)
	{
		//IL_004a: Expected Obj, but got I8
		//IL_00c5: Expected I, but got Obj
		//IL_00d5: Expected Obj, but got I
		CurrencyData currencyData = Data__BackingField;
		ulong num = multiplier * currencyData.Amount__BackingField;
		currencyData.Amount__BackingField = num;
		CurrencyData currencyData2 = Data__BackingField;
		object obj = currencyData2.Amount__BackingField - currencyData.Amount__BackingField;
		ref ulong reference = ref *(ulong*)obj;
		Action<ulong> onChanged = this.m_OnChanged;
		if (this.m_OnChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v73 @ rcx_v4 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
		}
		nint num2 = (nint)typeof(Currency);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v5 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
		object obj2 = 0;
		object obj3 = obj2;
		if (obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v93 @ rcx_v7+18] (should have been resolved before IL gen)");
		}
		Action<ulong> onIncrease = this.m_OnIncrease;
		if (this.m_OnIncrease != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v147 @ rcx_v9 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
		}
	}

	public unsafe void Divide(ulong divider, out ulong decrease)
	{
		//IL_0054: Expected Obj, but got I8
		//IL_00cf: Expected I, but got Obj
		//IL_00df: Expected Obj, but got I
		CurrencyData currencyData = Data__BackingField;
		CurrencyData currencyData2 = Data__BackingField;
		long num = (long)currencyData2.Amount__BackingField / (long)divider;
		currencyData2.Amount__BackingField = (ulong)num;
		CurrencyData currencyData3 = Data__BackingField;
		object obj = currencyData.Amount__BackingField - currencyData3.Amount__BackingField;
		ref ulong reference = ref *(ulong*)obj;
		Action<ulong> onChanged = this.m_OnChanged;
		if (this.m_OnChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v83 @ rcx_v4 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
		}
		nint num2 = (nint)typeof(Currency);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rax_v8 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
		object obj2 = 0;
		object obj3 = obj2;
		if (obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v105 @ rcx_v7+18] (should have been resolved before IL gen)");
		}
		Action<ulong> onDecrease = this.m_OnDecrease;
		if (this.m_OnDecrease != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v162 @ rcx_v9 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
		}
	}

	public void Set(ulong amount)
	{
		//IL_0076: Expected I, but got Obj
		//IL_0086: Expected Obj, but got I
		CurrencyData currencyData = Data__BackingField;
		currencyData.Amount__BackingField = amount;
		Action<ulong> onChanged = this.m_OnChanged;
		if (this.m_OnChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v41 @ rcx_v2 (System.Action`1<System.UInt64>)+18] (should have been resolved before IL gen)");
		}
		nint num = (nint)typeof(Currency);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rax_v5 (Il2CppClass<GameScripts.Currency.Common.Currency>)+98]");
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v64 @ rcx_v5+18] (should have been resolved before IL gen)");
		}
	}

	public void Reset()
	{
		//IL_001d: Expected I8, but got I4
		CurrencyData currencyData = Data__BackingField;
		currencyData.Amount__BackingField = 0uL;
	}

	public static bool operator >(Currency a, Currency b)
	{
		//IL_010c: Expected I4, but got Obj
		//IL_00c7: Expected Obj, but got I8
		if (a != null)
		{
			CurrencyData currencyData = a.Data__BackingField;
			if (a.Data__BackingField != null && b != null)
			{
				CurrencyData currencyData2 = b.Data__BackingField;
				if (b.Data__BackingField != null)
				{
					bool flag = (long)currencyData.Amount__BackingField < (long)currencyData2.Amount__BackingField;
					object obj = currencyData.Amount__BackingField - currencyData2.Amount__BackingField;
					bool flag2 = obj == null;
					bool flag3 = !flag;
					bool flag4 = !flag2;
					return flag4 & flag3;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <(Currency a, Currency b)
	{
		//IL_00c3: Expected I4, but got Obj
		if (a != null)
		{
			CurrencyData currencyData = a.Data__BackingField;
			if (a.Data__BackingField != null && b != null)
			{
				CurrencyData currencyData2 = b.Data__BackingField;
				if (b.Data__BackingField != null)
				{
					return (long)currencyData.Amount__BackingField < (long)currencyData2.Amount__BackingField;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator >=(Currency a, Currency b)
	{
		//IL_00ce: Expected I4, but got Obj
		if (a != null)
		{
			CurrencyData currencyData = a.Data__BackingField;
			if (a.Data__BackingField != null && b != null)
			{
				CurrencyData currencyData2 = b.Data__BackingField;
				if (b.Data__BackingField != null)
				{
					bool flag = (long)currencyData.Amount__BackingField < (long)currencyData2.Amount__BackingField;
					return !flag;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public static bool operator <=(Currency a, Currency b)
	{
		//IL_00f6: Expected I4, but got Obj
		//IL_00c7: Expected Obj, but got I8
		if (a != null)
		{
			CurrencyData currencyData = a.Data__BackingField;
			if (a.Data__BackingField != null && b != null)
			{
				CurrencyData currencyData2 = b.Data__BackingField;
				if (b.Data__BackingField != null)
				{
					bool flag = (long)currencyData.Amount__BackingField < (long)currencyData2.Amount__BackingField;
					object obj = currencyData.Amount__BackingField - currencyData2.Amount__BackingField;
					bool flag2 = obj == null;
					return flag | flag2;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public override string ToString()
	{
		//IL_000e: Expected I4, but got Obj
		//IL_003a: Expected I8, but got Obj
		if (Data__BackingField != null)
		{
			object obj = default;
			object arg = (CurrencyId)obj;
			if (Data__BackingField != null)
			{
				object obj2 = default;
				object arg2 = (ulong)(long)obj2;
				return $"{arg}: {arg2}";
			}
		}
		return (string)(object)new NullReferenceException();
	}

	public string ToSingleLineStringWithPlus()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929170]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		string text = ToSingleLineString();
		return "+" + text;
	}

	public string ToSingleLineString()
	{
		//IL_0060: Expected I4, but got Obj
		CurrencyData currencyData = Data__BackingField;
		if (Data__BackingField != null)
		{
			string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(currencyData.Amount__BackingField);
			CurrencyData currencyData2 = Data__BackingField;
			if (Data__BackingField != null)
			{
				int textSpriteIndex = CurrenciesConfig.GetTextSpriteIndex(currencyData2.Id__BackingField);
				object obj = default;
				object arg = (int)obj;
				return $"{numberWithAbbreviation}<sprite={arg}>";
			}
		}
		return (string)(object)new NullReferenceException();
	}
}
