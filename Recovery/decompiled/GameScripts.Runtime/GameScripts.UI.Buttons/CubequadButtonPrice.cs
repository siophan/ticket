using System;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Currency.AdaptivePriceView;
using GameScripts.Currency.Common;
using GameScripts.Services.CurrencyService;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons;

public class CubequadButtonPrice : CubequadButton, IInjectable
{
	protected AdaptivePriceView priceView;

	private ICurrencyService currencyService;

	private Price CurrentPrice__BackingField;

	private bool IsDeactivatedForced__BackingField;

	private Action m_OnBecameActive;

	public Price CurrentPrice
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
		set
		{
			IsDeactivatedForced__BackingField = value;
		}
	}

	public bool CanBeBought
	{
		get
		{
			//IL_0115: Expected I4, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_004e: Expected Obj, but got I4
			//IL_00d9: Expected Obj, but got I
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Expected Obj, but got Unknown
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			ICurrencyService currencyService = this.currencyService;
			if (this.currencyService != null)
			{
				nint num = (nint)currencyService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v1 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0085;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v1 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
				object obj = 0;
				object obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r8_v6+v59 @ rax_v10*8]");
					if (0 == (nint)typeof(ICurrencyService))
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v1 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_0085;
				}
				object obj5 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r8_v6+8+v117 @ rcx_v10*8]");
				object obj6 = (nint)0 + (nint)4;
				object obj7 = obj6 + 19;
				object obj8 = obj7 << 4;
				object obj9 = obj8 + num;
				goto IL_0094;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v114 @ rax_v3] (should have been resolved before IL gen)");
			Price price = default;
			return price >= CurrentPrice__BackingField;
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0094;
		}
	}

	public bool IsPriceSet => CurrentPrice__BackingField != null;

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

	private void Construct(ICurrencyService currencyService)
	{
		this.currencyService = currencyService;
	}

	public void SetPrice(Price price)
	{
		//IL_0023: Expected I, but got Obj
		//IL_0033: Expected Obj, but got I
		//IL_0043: Expected Obj, but got I
		CurrentPrice__BackingField = price;
		priceView.FillNoIcon(price);
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+490]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+498]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v31 @ rax_v4 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void SetText(string text)
	{
		string[] texts = new string[1] { text };
		priceView.Fill(texts);
	}

	public void SubtractCurrentPrice()
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ac: Expected Obj, but got I
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00d9: Expected Obj, but got I
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		ICurrencyService currencyService = this.currencyService;
		Price price = CurrentPrice__BackingField;
		nint num = (nint)currencyService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+v60 @ rax_v8*8]");
			if (0 == (nint)typeof(ICurrencyService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ r10_v1 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		goto IL_00b6;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		object obj6 = default;
		object obj5 = obj6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rax_v3+8]");
		object obj7 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v130 @ r9_v2 (should have been resolved before IL gen)");
		goto IL_00b6;
		IL_00b6:
		object obj8 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v5+8+v118 @ rcx_v9*8]");
		object obj9 = (nint)0 + (nint)12;
		object obj10 = obj9 + 19;
		object obj11 = obj10 << 4;
		obj6 = obj11 + num;
		goto IL_0094;
	}

	protected override void OnEnable()
	{
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_003b: Expected Obj, but got I
		((Selectable)this).OnEnable();
		PlayShake();
		while (true)
		{
			Action<GameScripts.Currency.Common.Currency> value = CurrencyMediatorOnCurrencyChanged;
			GameScripts.Currency.Common.Currency.OnCurrencyChanged += value;
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+490]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+498]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v44 @ rax_v7 (should have been resolved before IL gen)");
		}
	}

	protected unsafe override void OnDisable()
	{
		//IL_0039: Expected VT, but got Ref
		//IL_004d: Expected VT, but got Ref
		((Selectable)this).OnDisable();
		if (base.IsShakeEnabled__BackingField)
		{
			int num = DOTween.Kill(base.shakeTweenId);
			Vector3 vector = default;
			baseRect.localScale = (Vector3)(&vector);
			baseRect.localRotation = (Quaternion)(&vector);
		}
		Action<GameScripts.Currency.Common.Currency> value = CurrencyMediatorOnCurrencyChanged;
		GameScripts.Currency.Common.Currency.OnCurrencyChanged -= value;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Action<GameScripts.Currency.Common.Currency> value = CurrencyMediatorOnCurrencyChanged;
		GameScripts.Currency.Common.Currency.OnCurrencyChanged -= value;
	}

	private void SignEvents()
	{
		Action<GameScripts.Currency.Common.Currency> value = CurrencyMediatorOnCurrencyChanged;
		GameScripts.Currency.Common.Currency.OnCurrencyChanged += value;
	}

	private void RemoveEvents()
	{
		Action<GameScripts.Currency.Common.Currency> value = CurrencyMediatorOnCurrencyChanged;
		GameScripts.Currency.Common.Currency.OnCurrencyChanged -= value;
	}

	private void CurrencyMediatorOnCurrencyChanged(GameScripts.Currency.Common.Currency currency)
	{
		//IL_0005: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+490]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+498]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected unsafe virtual void UpdateInteractivity()
	{
		//IL_00b7: Expected I, but got Obj
		//IL_00d1: Expected Obj, but got I
		//IL_00e5: Expected VT, but got Ref
		//IL_0073: Expected Obj, but got I
		//IL_0082: Expected VT, but got Ref
		//IL_0087: Expected I, but got Obj
		//IL_0097: Expected Obj, but got I
		//IL_00a7: Expected Obj, but got I
		if (!(CurrentPrice__BackingField != null) || IsDeactivatedForced__BackingField)
		{
			return;
		}
		object obj2 = default;
		if (!CanBeBought)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53920]");
			object obj = 0;
			priceView.SetTextColor((Color)(&obj2));
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rdx_v10 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+480]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rdx_v10 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+488]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v107 @ rax_v11 (should have been resolved before IL gen)");
			return;
		}
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v134 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+470] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		object obj5 = 0;
		priceView.SetTextColor((Color)(&obj2));
		Action onBecameActive = this.m_OnBecameActive;
		if (this.m_OnBecameActive == null)
		{
			return;
		}
		IntPtr invoke_impl = ((Delegate)onBecameActive).invoke_impl;
		IntPtr method = ((Delegate)onBecameActive).method;
		IntPtr method_code = ((Delegate)onBecameActive).method_code;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ rax_v9 (System.IntPtr) (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public virtual void RemoveForcedDeactivation()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0020: Expected Obj, but got I
		//IL_0030: Expected Obj, but got I
		nint num = (nint)this;
		IsDeactivatedForced__BackingField = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+490]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+498]");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+480]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonPrice>)+488]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v2 @ rax_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected override void Down()
	{
		if (!IsDeactivatedForced__BackingField && CanBeBought)
		{
			base.Down();
		}
	}

	protected override void Up()
	{
		if (!IsDeactivatedForced__BackingField && CanBeBought)
		{
			base.Up();
		}
	}

	protected override void FailedUp()
	{
		if (!IsDeactivatedForced__BackingField && CanBeBought)
		{
			base.FailedUp();
		}
	}
}
