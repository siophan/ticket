using System;
using System.Collections.Generic;
using System.Linq;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.FlyingItemsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.UI.AttractableParticlesUI;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Services.CurrencyService;

public class CurrencyService : ICurrencyService, IService, IInjectable
{
	private readonly Dictionary<CurrencyId, GameScripts.Currency.Common.Currency> currencies;

	private IPlayerProgressService playerProgressService;

	private IConfigsProvider configsProvider;

	private IUIService uiService;

	private IFlyingItemsFactory flyingItemsFactory;

	public unsafe GameScripts.Currency.Common.Currency GetCurrency(CurrencyId id)
	{
		CurrencyId key = default;
		if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)currencies).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)key, out System.__Canon value))
		{
			return (GameScripts.Currency.Common.Currency)(object)value;
		}
		IntPtr intPtr = default;
		bool flag = ((Dictionary<CurrencyId, GameScripts.Currency.Common.Currency>)(object)typeof(CurrencyId)).TryGetValue(key, out *(GameScripts.Currency.Common.Currency*)intPtr);
		Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_value_box\"");
		CurrencyId currencyId = default;
		bool flag2 = ((Dictionary<CurrencyId, GameScripts.Currency.Common.Currency>)(object)typeof(ArgumentOutOfRangeException)).TryGetValue((CurrencyId)(int)(&currencyId), out *(GameScripts.Currency.Common.Currency*)intPtr);
		object actualValue = default;
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException("id", actualValue, null);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		throw ex;
	}

	public unsafe bool TryGetCurrency(CurrencyId id, out GameScripts.Currency.Common.Currency currency)
	{
		//IL_0055: Expected I4, but got Obj
		if (currencies != null)
		{
			ref GameScripts.Currency.Common.Currency reference;
			if (!((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)currencies).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id, out System.__Canon value))
			{
				reference = ref *(GameScripts.Currency.Common.Currency*)null;
				return false;
			}
			reference = ref *(GameScripts.Currency.Common.Currency*)value;
			return true;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public Price GetBalance()
	{
		if (currencies != null)
		{
			Dictionary<CurrencyId, GameScripts.Currency.Common.Currency>.ValueCollection values = currencies.Values;
			System.__Canon[] array = Enumerable.ToArray((IEnumerable<System.__Canon>)(object)values);
			return new Price((GameScripts.Currency.Common.Currency[])(object)array);
		}
		return (Price)(object)new NullReferenceException();
	}

	private void Construct(IPlayerProgressService playerProgressService, IUIService uiFactory, IConfigsProvider configsProvider, IFlyingItemsFactory flyingItemsFactory)
	{
		this.configsProvider = configsProvider;
		uiService = uiFactory;
		this.playerProgressService = playerProgressService;
		IFlyingItemsFactory flyingItemsFactory2 = default;
		this.flyingItemsFactory = flyingItemsFactory2;
	}

	public void Initialize()
	{
		//IL_0024: Expected Obj, but got I
		//IL_002d: Expected Obj, but got I4
		//IL_0036: Expected Obj, but got I4
		//IL_004b: Expected Obj, but got I
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v4+20]");
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		CurrencyData currencyData = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rsi_v2+10]");
			object obj4 = 0;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v6+18]");
			if ((nint)obj5 >= 0)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			GameScripts.Currency.Common.Currency value = new GameScripts.Currency.Common.Currency(currencyData);
			((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)currencies).Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)currencyData.Id__BackingField, (System.__Canon)(object)value);
			obj2++;
			obj3 = obj2;
		}
		_003CInitialize_003Eg__TryAddInitialMoney_007C9_1();
	}

	public unsafe void ResetBalancesToInitial()
	{
		//IL_0016: Expected I4, but got Obj
		//IL_0016: Expected Obj, but got I
		//IL_006b: Expected Obj, but got I
		//IL_00a0: Expected Obj, but got I4
		//IL_00bc: Expected Obj, but got Ref
		//IL_017e: Expected I4, but got Obj
		//IL_017e: Expected Obj, but got I4
		//IL_010a: Expected Obj, but got Ref
		//IL_0141: Expected I8, but got I
		//IL_0150: Expected Obj, but got I4
		ref GameScripts.Currency.Common.Currency value = default;
		if (configsProvider != null && ((Dictionary<CurrencyId, GameScripts.Currency.Common.Currency>)0).TryGetValue((CurrencyId)configsProvider, out value))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v13 (System.Boolean)+18]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v13 (System.Boolean)+18]");
				Dictionary<CurrencyId, CurrencyConfig>.ValueCollection values = ((Dictionary<CurrencyId, CurrencyConfig>)0).Values;
				if (values != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
					object obj = 0;
					object obj2 = default;
					object obj3 = default;
					object obj4 = default;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
						if (obj2 == null)
						{
							break;
						}
						bool flag = obj3 == null;
						Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon> dictionary = (Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(&obj4);
						if (flag)
						{
							throw new NullReferenceException();
						}
						if (currencies != null)
						{
							Dictionary<CurrencyId, GameScripts.Currency.Common.Currency> dictionary2 = currencies;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ stack_-50+10]");
							if (!((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)dictionary2).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0, out System.__Canon value2))
							{
								nint num = 0;
								obj = (object)(&value2);
								continue;
							}
							if (value2 != null)
							{
								System.__Canon _Canon = value2;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ stack_-50+18]");
								((GameScripts.Currency.Common.Currency)(object)_Canon).Set(0uL);
								nint num = 0;
								obj = 0;
								continue;
							}
							throw new NullReferenceException();
						}
						throw new NullReferenceException();
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					if (playerProgressService != null)
					{
						bool flag2 = ((Dictionary<CurrencyId, GameScripts.Currency.Common.Currency>)1).TryGetValue((CurrencyId)typeof(ISaveable), out *(GameScripts.Currency.Common.Currency*)playerProgressService);
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	public void IncreaseBalance(Price reward)
	{
		//IL_0009: Expected Obj, but got I4
		//IL_0012: Expected Obj, but got I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		object obj = 0;
		object obj2 = 0;
		CurrencyId id = default;
		ulong amount = default;
		while (true)
		{
			List<GameScripts.Currency.Common.Currency> list = reward.Currencies__BackingField;
			if ((nint)obj < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D9A00");
				GameScripts.Currency.Common.Currency currency = GetCurrency(id);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
				currency.Add(amount);
				obj2++;
				obj = obj2;
				continue;
			}
			break;
		}
	}

	public unsafe void IncreaseBalance(Price reward, Vector3 particlesFromWorldPosition)
	{
		//IL_0009: Expected Obj, but got I4
		//IL_0012: Expected Obj, but got I4
		//IL_0075: Expected VT, but got Ref
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_00b9: Expected I, but got Obj
		//IL_00f1: Expected Obj, but got I
		//IL_00fa: Expected Obj, but got I4
		//IL_0172: Expected Obj, but got I
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		object obj = 0;
		object obj2 = 0;
		CurrencyId currencyId = default;
		ulong amount = default;
		float x = default;
		while (true)
		{
			List<GameScripts.Currency.Common.Currency> list = reward.Currencies__BackingField;
			if ((nint)obj < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D9A00");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
				IncreaseBalance(currencyId, amount, (Vector3)(&x));
				obj2++;
				x = particlesFromWorldPosition.x;
				obj = obj2;
				continue;
			}
			break;
		}
		if (reward.IsEmpty)
		{
			return;
		}
		IFlyingItemsFactory flyingItemsFactory = this.flyingItemsFactory;
		nint num = (nint)flyingItemsFactory;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ r9_v3 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0131;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ r9_v3 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v282 @ r8_v7+v284 @ rax_v13*8]");
			if (0 == (nint)typeof(IFlyingItemsFactory))
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ r9_v3 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_0131;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v282 @ r8_v7+8+v340 @ rcx_v10*8]");
		object obj8 = (nint)0 + (nint)2;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + num;
		goto IL_0140;
		IL_0140:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v337 @ rax_v6] (should have been resolved before IL gen)");
		return;
		IL_0131:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0140;
	}

	public unsafe void IncreaseBalance(GameScripts.Currency.Common.Currency currency, Vector3 fromWorldPosition)
	{
		//IL_0031: Expected VT, but got Ref
		CurrencyId id = currency.Id;
		ulong amount = currency.Amount;
		object obj = default;
		IncreaseBalance(id, amount, (Vector3)(&obj));
	}

	public unsafe void IncreaseBalance(CurrencyId currencyId, ulong amount, Vector3 fromWorldPosition)
	{
		//IL_002d: Expected I, but got Obj
		//IL_00c5: Expected Obj, but got I
		//IL_006b: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I4
		//IL_0188: Expected Obj, but got I
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_0158: Expected I4, but got I8
		//IL_0158: Expected VT, but got Ref
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_0141: Expected I8, but got I4
		GameScripts.Currency.Common.Currency currency = GetCurrency(currencyId);
		currency.Add(amount);
		IUIService iUIService = uiService;
		nint num = (nint)iUIService;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00ab;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ r8_v4+v231 @ rax_v19*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00ab;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ r8_v4+8+v264 @ rdx_v13*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00ca;
		IL_00ab:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ rsi_v2 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_00ca;
		IL_00ca:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rax_v7+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj10 = default;
		if (obj10 != null)
		{
			AttractableParticlesSystemUI attractableParticlesSystem = ((CurrencyAttractableParticlesPlayer)obj10).GetAttractableParticlesSystem(currencyId);
			bool flag = (long)amount <= 25L;
			ulong num4 = amount;
			if (!flag)
			{
				num4 = 25uL;
			}
			object obj11 = default;
			attractableParticlesSystem.Play((Vector3)(&obj11), (int)num4);
		}
	}

	public void IncreaseBalance(GameScripts.Currency.Common.Currency currency)
	{
		CurrencyId id = currency.Id;
		GameScripts.Currency.Common.Currency currency2 = GetCurrency(id);
		ulong amount = currency.Amount;
		currency2.Add(amount);
	}

	public void IncreaseBalance(CurrencyId currencyId, ulong amount)
	{
		GameScripts.Currency.Common.Currency currency = GetCurrency(currencyId);
		currency.Add(amount);
	}

	public void ApplyOperations(PriceOperations priceOperations)
	{
		//IL_0009: Expected I8, but got I4
		//IL_0012: Expected I8, but got I4
		//IL_0092: Expected Obj, but got I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_015d: Expected Obj, but got I4
		//IL_0116: Expected Obj, but got I4
		ulong num = 0uL;
		ulong num2 = 0uL;
		PriceOperations.PriceOperation priceOperation = default;
		while (true)
		{
			List<PriceOperations.PriceOperation> list = priceOperations.Operations__BackingField;
			if ((long)num >= (long)list._size)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			GameScripts.Currency.Common.Currency currency = GetCurrency(priceOperation.Id__BackingField);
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
						currency.Divide(value, out increase);
						num2++;
						object obj3 = 0;
						num = num2;
					}
					else
					{
						ulong value2 = priceOperation.Value;
						currency.Multiply(value2, out increase);
						num2++;
						object obj3 = 0;
						num = num2;
					}
				}
				else
				{
					ulong value3 = priceOperation.Value;
					currency.Reduce(value3);
					num2++;
					num = num2;
				}
			}
			else
			{
				ulong value4 = priceOperation.Value;
				currency.Add(value4);
				num2++;
				num = num2;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		throw ex;
	}

	public unsafe void ApplyOperations(PriceOperations priceOperations, Vector3 fromWorldPosition)
	{
		//IL_0009: Expected Obj, but got I4
		//IL_0012: Expected Obj, but got I4
		//IL_00a6: Expected VT, but got Ref
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		object obj = 0;
		object obj2 = 0;
		PriceOperations.PriceOperation priceOperation = default;
		float x = default;
		while (true)
		{
			List<PriceOperations.PriceOperation> list = priceOperations.Operations__BackingField;
			if ((nint)obj >= list._size)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			GameScripts.Currency.Common.Currency currency = GetCurrency(priceOperation.Id__BackingField);
			if (priceOperation.Operation__BackingField == PriceOperations.PriceOperation.OperationType.Add)
			{
				ulong value = priceOperation.Value;
				IncreaseBalance(priceOperation.Id__BackingField, value, (Vector3)(&x));
				obj2++;
				x = fromWorldPosition.x;
				obj = obj2;
				continue;
			}
			if (priceOperation.Operation__BackingField != PriceOperations.PriceOperation.OperationType.Subtract)
			{
				break;
			}
			ulong value2 = priceOperation.Value;
			currency.Reduce(value2);
			obj2++;
			obj = obj2;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
		throw ex;
	}

	public void ReduceBalance(Price price)
	{
		//IL_0009: Expected Obj, but got I4
		//IL_0012: Expected Obj, but got I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		object obj = 0;
		object obj2 = 0;
		CurrencyId id = default;
		ulong amount = default;
		while (true)
		{
			List<GameScripts.Currency.Common.Currency> list = price.Currencies__BackingField;
			if ((nint)obj < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D9A00");
				GameScripts.Currency.Common.Currency currency = GetCurrency(id);
				if (currency != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805D99E0");
					currency.Reduce(amount);
				}
				obj2++;
				obj = obj2;
				continue;
			}
			break;
		}
	}

	public void ReduceBalance(GameScripts.Currency.Common.Currency currency)
	{
		CurrencyId id = currency.Id;
		GameScripts.Currency.Common.Currency currency2 = GetCurrency(id);
		if (currency2 != null)
		{
			ulong amount = currency.Amount;
			currency2.Reduce(amount);
		}
	}

	public bool CanBuy(Price price)
	{
		//IL_005d: Expected I4, but got Obj
		if (currencies != null)
		{
			Dictionary<CurrencyId, GameScripts.Currency.Common.Currency>.ValueCollection values = currencies.Values;
			System.__Canon[] array = Enumerable.ToArray((IEnumerable<System.__Canon>)(object)values);
			Price price2 = new Price((GameScripts.Currency.Common.Currency[])(object)array);
			return price2 >= price;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void SpawnRewardFlyingItem(Price reward, Vector3 fromWorldPosition)
	{
		//IL_0037: Expected I, but got Obj
		//IL_006f: Expected Obj, but got I
		//IL_0078: Expected Obj, but got I4
		//IL_00f0: Expected Obj, but got I
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		if (reward.IsEmpty)
		{
			return;
		}
		IFlyingItemsFactory flyingItemsFactory = this.flyingItemsFactory;
		nint num = (nint)flyingItemsFactory;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r10_v2 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00af;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r10_v2 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ r8_v6+v176 @ rax_v13*8]");
			if (0 == (nint)typeof(IFlyingItemsFactory))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r10_v2 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.IFlyingItemsFactory>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00af;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ r8_v6+8+v234 @ rcx_v12*8]");
		object obj6 = (nint)0 + (nint)2;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00be;
		IL_00be:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v231 @ rax_v6] (should have been resolved before IL gen)");
		return;
		IL_00af:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00be;
	}

	private unsafe void PlayAttractableParticles(CurrencyId currencyId, ulong amount, Vector3 fromWorldPosition)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00a5: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_0168: Expected Obj, but got I
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected Obj, but got Unknown
		//IL_0138: Expected I4, but got I8
		//IL_0138: Expected VT, but got Ref
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0121: Expected I8, but got I4
		IUIService iUIService = uiService;
		nint num = (nint)iUIService;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ r8_v2+v135 @ rax_v17*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r10_v2 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v188 @ r8_v2+8+v190 @ rdx_v12*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rbp_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00aa;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rbp_v2 (Il2CppMethodInfo)+50]");
		obj = 0;
		goto IL_00aa;
		IL_00aa:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD40");
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v207 @ rax_v5+8] (should have been resolved before IL gen)");
		UnityEngine.Object obj10 = default;
		if (obj10 != null)
		{
			AttractableParticlesSystemUI attractableParticlesSystem = ((CurrencyAttractableParticlesPlayer)obj10).GetAttractableParticlesSystem(currencyId);
			bool flag = (long)amount <= 25L;
			ulong num4 = amount;
			if (!flag)
			{
				num4 = 25uL;
			}
			object obj11 = default;
			attractableParticlesSystem.Play((Vector3)(&obj11), (int)num4);
		}
	}

	private int GetAttractableParticlesAmount(ulong amount)
	{
		ulong num = default;
		if ((long)num > 25L)
		{
		}
		return 25;
	}

	public CurrencyService()
	{
		Dictionary<CurrencyId, GameScripts.Currency.Common.Currency> dictionary = new Dictionary<CurrencyId, GameScripts.Currency.Common.Currency>();
		currencies = dictionary;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private void _003CInitialize_003Eg__InitializeCurrencies_007C9_0()
	{
		//IL_0024: Expected Obj, but got I
		//IL_002d: Expected Obj, but got I4
		//IL_0036: Expected Obj, but got I4
		//IL_004b: Expected Obj, but got I
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v4+20]");
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		CurrencyData currencyData = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rsi_v2+10]");
			object obj4 = 0;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v6+18]");
			if ((nint)obj5 < 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				GameScripts.Currency.Common.Currency value = new GameScripts.Currency.Common.Currency(currencyData);
				((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)currencies).Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)currencyData.Id__BackingField, (System.__Canon)(object)value);
				obj2++;
				obj3 = obj2;
				continue;
			}
			break;
		}
	}

	private unsafe void _003CInitialize_003Eg__TryAddInitialMoney_007C9_1()
	{
		//IL_0024: Expected Obj, but got I
		//IL_0070: Expected Obj, but got I
		//IL_00a0: Expected Obj, but got I
		//IL_00bc: Expected Obj, but got I4
		//IL_00d8: Expected Obj, but got Ref
		//IL_0116: Expected I8, but got I
		//IL_011f: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v5+20]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rax_v6+18]");
		if ((nint)0 != 0)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v8+20]");
		object obj2 = 0;
		_ = 1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v10+18]");
		Dictionary<CurrencyId, CurrencyConfig>.ValueCollection values = ((Dictionary<CurrencyId, CurrencyConfig>)0).Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		object obj3 = 0;
		object obj4 = default;
		object obj5 = default;
		object obj6 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj4 != null)
			{
				bool flag = obj5 == null;
				CurrencyService currencyService = (CurrencyService)(&obj6);
				if (flag)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ stack_-30+10]");
				GameScripts.Currency.Common.Currency currency = GetCurrency(CurrencyId.Bills);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ stack_-30+18]");
				currency.Add(0uL);
				obj3 = 0;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}
}
