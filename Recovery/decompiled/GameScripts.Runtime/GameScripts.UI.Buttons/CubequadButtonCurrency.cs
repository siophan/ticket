using System;
using Cpp2ILInjected;
using GameScripts.Currency.Common;
using GameScripts.Utilities.Extensions;
using TMPro;

namespace GameScripts.UI.Buttons;

public class CubequadButtonCurrency : CubequadButton
{
	protected TMP_Text priceTextField;

	protected GameScripts.Currency.Common.Currency currency;

	private ulong CurrentPrice__BackingField;

	private bool IsDeactivatedForced__BackingField;

	private Action m_OnBecameActive;

	public ulong CurrentPrice
	{
		get
		{
			return CurrentPrice__BackingField;
		}
		private set
		{
			CurrentPrice__BackingField = value;
		}
	}

	public bool IsDeactivatedForced
	{
		get
		{
			return IsDeactivatedForced__BackingField;
		}
		protected set
		{
			IsDeactivatedForced__BackingField = value;
		}
	}

	public bool CanBeBought
	{
		get
		{
			//IL_005c: Expected I4, but got Obj
			if (currency != null)
			{
				ulong amount = currency.Amount;
				bool flag = (long)amount < (long)CurrentPrice__BackingField;
				return !flag;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public event Action OnBecameActive
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnBecameActive;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnBecameActive;
				Delegate obj4;
				if ((object)obj == this.m_OnBecameActive)
				{
					this.m_OnBecameActive = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnBecameActive;
				}
				object obj5 = this + 464;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnBecameActive;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnBecameActive;
				Delegate obj4;
				if ((object)obj == this.m_OnBecameActive)
				{
					this.m_OnBecameActive = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnBecameActive;
				}
				object obj5 = this + 464;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public void Initialize(GameScripts.Currency.Common.Currency currency, ulong price)
	{
		//IL_0029: Expected I, but got Obj
		//IL_0038: Expected I, but got Obj
		this.currency = currency;
		TMP_Text tMP_Text = priceTextField;
		CurrentPrice__BackingField = price;
		string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(price);
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v61 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v67 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+490] (should have been resolved before IL gen)");
		RemoveEvents();
		Action<ulong> value = OnCurrencyChanged;
		this.currency.OnChanged += value;
	}

	public void SetCurrency(GameScripts.Currency.Common.Currency currency)
	{
		this.currency = currency;
	}

	public void SetPrice(ulong price)
	{
		//IL_001f: Expected I, but got Obj
		//IL_002e: Expected I, but got Obj
		TMP_Text tMP_Text = priceTextField;
		CurrentPrice__BackingField = price;
		string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(price);
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v60 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v66 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+490] (should have been resolved before IL gen)");
		RemoveEvents();
		Action<ulong> value = OnCurrencyChanged;
		currency.OnChanged += value;
	}

	public void ApplyCurrentPrice()
	{
		currency.Reduce(CurrentPrice__BackingField);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 11 Invalid \"Jump target not found in method: 0x180633AF0\"");
	}

	private void SignEvents()
	{
		Action<ulong> value = OnCurrencyChanged;
		currency.OnChanged += value;
	}

	private void RemoveEvents()
	{
		if (currency != null)
		{
			Action<ulong> value = OnCurrencyChanged;
			currency.OnChanged -= value;
		}
	}

	private void OnCurrencyChanged(ulong changeAmount)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+490]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+498]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void UpdateInteractivity()
	{
		//IL_008d: Expected I, but got Obj
		//IL_006e: Expected I, but got Obj
		//IL_007d: Expected I, but got Obj
		//IL_00db: Expected I, but got Obj
		while (CurrentPrice__BackingField != 0 && !IsDeactivatedForced__BackingField)
		{
			ulong amount = currency.Amount;
			if ((long)amount < (long)CurrentPrice__BackingField)
			{
				TMP_Text tMP_Text = priceTextField;
				nint num = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v203 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
				nint num2 = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v207 @ rdx_v11 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+480] (should have been resolved before IL gen)");
				break;
			}
			nint num3 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v186 @ rdx_v4 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+470] (should have been resolved before IL gen)");
			if ((bool)priceTextField)
			{
				TMP_Text tMP_Text2 = priceTextField;
				nint num4 = (nint)tMP_Text2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v237 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
			}
			Action onBecameActive = this.m_OnBecameActive;
			if (this.m_OnBecameActive == null)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v66.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public virtual void RemoveForcedDeactivation()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0020: Expected Obj, but got I
		//IL_0030: Expected Obj, but got I
		nint num = (nint)this;
		IsDeactivatedForced__BackingField = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+490]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+498]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public virtual void DeactivateForced()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0020: Expected Obj, but got I
		//IL_0030: Expected Obj, but got I
		nint num = (nint)this;
		IsDeactivatedForced__BackingField = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+480]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonCurrency>)+488]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
