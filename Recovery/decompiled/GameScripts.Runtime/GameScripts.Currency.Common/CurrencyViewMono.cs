using System;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Currency.Common;

public class CurrencyViewMono : CurrencyView, IInjectable
{
	private CurrencyId currencyId;

	private IConfigsProvider configsProvider;

	private ICurrencyService currencyService;

	private Currency Currency__BackingField;

	public bool IsInitialized
	{
		get
		{
			bool flag = (nint)Currency__BackingField < 0;
			bool flag2 = Currency__BackingField == null;
			bool flag3 = !flag;
			bool flag4 = !flag2;
			return flag4 & flag3;
		}
	}

	public Currency Currency
	{
		get
		{
			return Currency__BackingField;
		}
		protected set
		{
			Currency__BackingField = value;
		}
	}

	private void Construct(IConfigsProvider configsProvider, ICurrencyService currencyService)
	{
		this.currencyService = currencyService;
		this.configsProvider = configsProvider;
	}

	protected void Awake()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_010c: Expected Obj, but got I
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		ICurrencyService currencyService = this.currencyService;
		nint num = (nint)currencyService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ r8_v8+v137 @ rax_v14*8]");
			if (0 == (nint)typeof(ICurrencyService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ r8_v8+8+v195 @ rcx_v14*8]");
		object obj6 = (nint)0 + (nint)2;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v192 @ rax_v4] (should have been resolved before IL gen)");
		Currency currency = default;
		Currency__BackingField = currency;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ConfigsContainerDictionary<CurrencyConfig, CurrencyId> configsContainerDictionary = default;
		CurrencyConfig config = configsContainerDictionary.GetConfig(currencyId);
		icon.sprite = config.Icon__BackingField;
	}

	private void Initialize()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_010c: Expected Obj, but got I
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		ICurrencyService currencyService = this.currencyService;
		nint num = (nint)currencyService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ r8_v8+v137 @ rax_v14*8]");
			if (0 == (nint)typeof(ICurrencyService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v2 (Il2CppClass<GameScripts.Services.CurrencyService.ICurrencyService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ r8_v8+8+v195 @ rcx_v14*8]");
		object obj6 = (nint)0 + (nint)2;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v192 @ rax_v4] (should have been resolved before IL gen)");
		Currency currency = default;
		Currency__BackingField = currency;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ConfigsContainerDictionary<CurrencyConfig, CurrencyId> configsContainerDictionary = default;
		CurrencyConfig config = configsContainerDictionary.GetConfig(currencyId);
		icon.sprite = config.Icon__BackingField;
	}

	protected virtual void OnEnable()
	{
		//IL_002f: Expected I8, but got Obj
		//IL_004c: Expected I, but got Obj
		//IL_006a: Expected I, but got Obj
		//IL_0353: Expected I8, but got I
		//IL_0012: Expected I, but got Obj
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected Obj, but got Unknown
		//IL_0103: Expected I8, but got I
		//IL_014a: Expected I, but got Obj
		//IL_00e9: Expected I8, but got I
		//IL_0183: Expected I8, but got Obj
		//IL_01a0: Expected I, but got Obj
		//IL_01be: Expected I, but got Obj
		//IL_03c2: Expected I8, but got I
		//IL_0166: Expected I, but got Obj
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Expected Obj, but got Unknown
		//IL_0257: Expected I8, but got I
		//IL_0288: Expected I, but got Obj
		//IL_023d: Expected I8, but got I
		//IL_02ce: Expected I, but got Obj
		Currency currency = Currency__BackingField;
		Action<ulong> action = UpdateText;
		if (Currency__BackingField != null)
		{
			Delegate obj = currency.OnChanged;
			Action<ulong> action2 = default;
			Action<ulong> action4 = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, action);
				nint num;
				Action<ulong> onChanged;
				Delegate obj3;
				nint num2;
				if ((object)obj2 == null)
				{
					num = (nint)action;
					onChanged = null;
				}
				else
				{
					((CurrencyViewMono)(object)obj2).UpdateText((ulong)(long)typeof(Action<ulong>));
					bool flag = action2 == null;
					num = (nint)typeof(Action<ulong>);
					onChanged = action2;
					obj3 = obj2;
					num2 = (nint)typeof(Action<ulong>);
					if (flag)
					{
						goto IL_0346;
					}
				}
				bool flag2 = (object)obj == currency.OnChanged;
				Delegate obj4;
				if ((object)obj == currency.OnChanged)
				{
					currency.OnChanged = onChanged;
					obj4 = obj;
				}
				else
				{
					obj4 = currency.OnChanged;
				}
				CurrencyViewMono currencyViewMono = (CurrencyViewMono)(Currency__BackingField + 24);
				if (!flag2)
				{
					currencyViewMono.UpdateText((ulong)num);
					obj = obj4;
					continue;
				}
				currencyViewMono.UpdateText((ulong)num);
				Currency currency2 = Currency__BackingField;
				Action<ulong> action3 = PlaySpendAnimation;
				bool flag3 = Currency__BackingField == null;
				obj3 = obj2;
				num2 = (nint)typeof(Action<ulong>);
				if (flag3)
				{
					break;
				}
				Delegate obj5 = currency2.OnDecrease;
				Delegate obj6;
				nint num3;
				CurrencyViewMono currencyViewMono2;
				while (true)
				{
					obj6 = Delegate.Combine(obj5, action3);
					Action<ulong> onDecrease;
					if ((object)obj6 == null)
					{
						num3 = (nint)action3;
						onDecrease = null;
					}
					else
					{
						((CurrencyViewMono)(object)obj6).UpdateText((ulong)(long)typeof(Action<ulong>));
						bool flag4 = action4 == null;
						num3 = (nint)typeof(Action<ulong>);
						onDecrease = action4;
						obj3 = obj6;
						num2 = (nint)typeof(Action<ulong>);
						if (flag4)
						{
							break;
						}
					}
					bool flag5 = (object)obj5 == currency2.OnDecrease;
					Delegate obj7;
					if ((object)obj5 == currency2.OnDecrease)
					{
						currency2.OnDecrease = onDecrease;
						obj7 = obj5;
					}
					else
					{
						obj7 = currency2.OnDecrease;
					}
					currencyViewMono2 = (CurrencyViewMono)(Currency__BackingField + 40);
					if (!flag5)
					{
						currencyViewMono2.UpdateText((ulong)num3);
						obj5 = obj7;
						continue;
					}
					goto IL_024a;
				}
				((CurrencyViewMono)(object)obj3).UpdateText((ulong)num2);
				goto IL_0346;
				IL_024a:
				currencyViewMono2.UpdateText((ulong)num3);
				Currency currency3 = Currency__BackingField;
				bool flag6 = Currency__BackingField == null;
				obj3 = obj6;
				num2 = (nint)typeof(Action<ulong>);
				if (flag6)
				{
					break;
				}
				CurrencyData currencyData = currency3.Data__BackingField;
				bool flag7 = currency3.Data__BackingField == null;
				obj3 = obj6;
				num2 = (nint)typeof(Action<ulong>);
				if (flag7)
				{
					break;
				}
				SetText(currencyData.Amount__BackingField);
				return;
				IL_0346:
				((CurrencyViewMono)(object)obj3).UpdateText((ulong)num2);
				return;
			}
		}
		throw new NullReferenceException();
	}

	protected virtual void OnDisable()
	{
		//IL_0063: Expected I, but got Obj
		//IL_0248: Expected I, but got Obj
		//IL_0251: Expected Obj, but got I4
		//IL_025a: Expected Obj, but got I4
		//IL_0032: Expected I, but got Obj
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected Obj, but got Unknown
		//IL_0160: Expected I, but got Obj
		//IL_017e: Expected I, but got Obj
		//IL_0187: Expected Obj, but got I4
		//IL_0190: Expected Obj, but got I4
		//IL_012f: Expected I, but got Obj
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected Obj, but got Unknown
		if ((nint)Currency__BackingField <= 0)
		{
			return;
		}
		Currency currency = Currency__BackingField;
		Action<ulong> action = UpdateText;
		Delegate obj = currency.OnChanged;
		Action<ulong> action2 = default;
		Action<ulong> action4 = default;
		while (true)
		{
			Delegate obj2 = Delegate.Remove(obj, action);
			Action<ulong> onChanged;
			if ((object)obj2 == null)
			{
				nint num = (nint)action;
				onChanged = null;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				bool flag = action2 == null;
				nint num = (nint)typeof(Action<ulong>);
				onChanged = action2;
				if (flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					Delegate obj3 = obj2;
					nint num2 = (nint)typeof(Action<ulong>);
					object obj4 = 0;
					object obj5 = 0;
					break;
				}
			}
			bool flag2 = (object)obj == currency.OnChanged;
			Delegate obj6;
			if ((object)obj == currency.OnChanged)
			{
				currency.OnChanged = onChanged;
				obj6 = obj;
			}
			else
			{
				obj6 = currency.OnChanged;
			}
			object obj7 = currency + 24;
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj = obj6;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			Currency currency2 = Currency__BackingField;
			Action<ulong> action3 = PlaySpendAnimation;
			Delegate obj8 = currency2.OnDecrease;
			while (true)
			{
				Delegate obj9 = Delegate.Remove(obj8, action3);
				Action<ulong> onDecrease;
				if ((object)obj9 == null)
				{
					nint num3 = (nint)action3;
					onDecrease = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag3 = action4 == null;
					nint num3 = (nint)typeof(Action<ulong>);
					onDecrease = action4;
					Delegate obj3 = obj9;
					nint num2 = (nint)typeof(Action<ulong>);
					object obj4 = 0;
					object obj5 = 0;
					if (flag3)
					{
						break;
					}
				}
				bool flag4 = (object)obj8 == currency2.OnDecrease;
				Delegate obj10;
				if ((object)obj8 == currency2.OnDecrease)
				{
					currency2.OnDecrease = onDecrease;
					obj10 = obj8;
				}
				else
				{
					obj10 = currency2.OnDecrease;
				}
				object obj11 = currency2 + 40;
				if (!flag4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj8 = obj10;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			break;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		throw new NullReferenceException();
	}

	private void UpdateText(ulong amount)
	{
		bool flag = textField.isActiveAndEnabled;
		Currency currency = Currency__BackingField;
		if (!flag)
		{
			CurrencyData currencyData = currency.Data__BackingField;
			SetText(currencyData.Amount__BackingField);
			return;
		}
		CurrencyData currencyData2 = currency.Data__BackingField;
		if (base.textAnimation != null)
		{
			StopCoroutine(base.textAnimation);
			base.textAnimation = null;
		}
		CurrencyView._003CTextAnimation_003Ed__24 obj = new CurrencyView._003CTextAnimation_003Ed__24(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		obj.duration = base.AnimationTime__BackingField;
		obj.value = currencyData2.Amount__BackingField;
		obj.onComplete = null;
		Coroutine coroutine = StartCoroutine(obj);
		base.textAnimation = coroutine;
		base.currentAmount = currencyData2.Amount__BackingField;
	}

	private void PlaySpendAnimation(ulong amount)
	{
		GameObject gameObject = base.gameObject;
		if (gameObject.activeInHierarchy)
		{
			if (base.popupAnimation != null)
			{
				TweenExtensions.Kill(base.popupAnimation);
			}
			Transform transform = icon.transform;
			Sequence sequence = DOTweenExtensions.DOPopupAnimation(transform, 0.2f, 1.35f);
			base.popupAnimation = sequence;
			if ((object)effect != null)
			{
				effect.Play();
			}
		}
	}

	public CurrencyViewMono()
	{
		base.AnimationTime__BackingField = 0.5f;
		base.iconCatchScale = 1.25f;
		base.iconCatchDuration = 0.5f;
		((MonoBehaviour)this)._002Ector();
	}
}
