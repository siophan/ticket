using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using Unity.IL2CPP.Metadata;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.AttractableParticlesUI;

public class CurrencyAttractableParticlesPlayer : MonoBehaviour, IInjectable
{
	private AttractableParticlesSystemUI attractableParticlesSystemPrefab;

	private IUIService uiFactory;

	private CurrenciesConfig currenciesConfig;

	private readonly Dictionary<CurrencyId, AttractableParticlesSystemUI> attractableParticlesSystems;

	public AttractableParticlesSystemUI GetAttractableParticlesSystem(CurrencyId currencyId)
	{
		AttractableParticlesSystemUI attractableParticlesSystemUI;
		if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)attractableParticlesSystems).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)currencyId, out System.__Canon value))
		{
			attractableParticlesSystemUI = (AttractableParticlesSystemUI)(object)value;
		}
		else
		{
			Transform parent = transform;
			attractableParticlesSystemUI = AssetsProvider.Instantiate(attractableParticlesSystemPrefab, parent);
			Sprite[] array = new Sprite[1];
			CurrencyConfig config = currenciesConfig.GetConfig(currencyId);
			if (array.Length <= 0)
			{
				return (AttractableParticlesSystemUI)(object)new IndexOutOfRangeException();
			}
			array[0] = config.Icon__BackingField;
			attractableParticlesSystemUI.sprites = array;
			attractableParticlesSystemUI.useVibrations = true;
			AttractToCurrencyView(attractableParticlesSystemUI, currencyId);
			((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)attractableParticlesSystems).Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)currencyId, (System.__Canon)(object)attractableParticlesSystemUI);
		}
		return attractableParticlesSystemUI;
	}

	private void Construct(IConfigsProvider configsProvider, IUIService uiFactory)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.uiFactory = uiFactory;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v122 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v4+8]");
		CurrenciesConfig config = ((IConfigsProvider)0).GetConfig<CurrenciesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rax_v5 (GameScripts.Currency.Common.CurrenciesConfig)+8] (should have been resolved before IL gen)");
		CurrenciesConfig currenciesConfig = default;
		this.currenciesConfig = currenciesConfig;
	}

	private void Start()
	{
		PrewarmParticlesSystems();
	}

	private unsafe void PrewarmParticlesSystems()
	{
		//IL_001f: Expected I4, but got Obj
		//IL_001f: Expected Obj, but got I4
		//IL_0031: Expected Obj, but got I4
		//IL_0064: Expected VT, but got I
		//IL_0094: Expected Obj, but got Ref
		//IL_009c: Expected Obj, but got Ref
		//IL_00b5: Expected I4, but got Obj
		//IL_03dd: Expected I4, but got Obj
		//IL_03e9: Expected Obj, but got I4
		//IL_0416: Expected I4, but got Obj
		//IL_0181: Expected Obj, but got I4
		//IL_057d: Expected I, but got Obj
		//IL_0196: Expected I, but got Obj
		//IL_01c5: Expected I, but got Obj
		//IL_01d3: Expected I, but got Obj
		//IL_02d6: Expected Obj, but got I
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected Obj, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		//IL_04f7: Expected I, but got Obj
		//IL_0505: Expected I, but got Obj
		//IL_01fe: Expected I4, but got Obj
		//IL_0258: Expected I4, but got Obj
		//IL_0372: Expected I4, but got Obj
		//IL_0395: Expected I, but got Obj
		//IL_039a: Expected I, but got Obj
		//IL_03c0: Expected I4, but got Obj
		bool flag = ((Dictionary<CurrencyId, AttractableParticlesSystemUI>)7).TryGetValue((CurrencyId)typeof(IUIService), out *(AttractableParticlesSystemUI*)uiFactory);
		if (!(UnityEngine.Object)flag)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183658D08]");
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		Array values = Enum.GetValues(typeFromHandle);
		IEnumerator enumerator = values.GetEnumerator();
		ref AttractableParticlesSystemUI reference = default;
		object obj = (object)(&(ref reference));
		System.__Canon _Canon = default;
		object obj2 = (object)(&_Canon);
		object obj9 = default;
		NullReferenceException ex = default;
		while (true)
		{
			Action onCompleted;
			object obj8;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				if (((Dictionary<CurrencyId, AttractableParticlesSystemUI>)null).TryGetValue((CurrencyId)typeof(IEnumerator), out reference))
				{
					bool flag2 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) == null;
					Array array = null;
					if (!flag2)
					{
						AttractableParticlesSystemUI attractableParticlesSystemUI = reference;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ r10_v6 (GameScripts.UI.AttractableParticlesUI.AttractableParticlesSystemUI)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_016e;
						}
						onCompleted = attractableParticlesSystemUI.OnCompleted;
						System.__Canon _Canon2 = null;
						while (true)
						{
							object obj3 = (object)_Canon2 + (object)_Canon2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v509 @ r8_v10 (System.Action)+v442 @ rax_v64*8]");
							if (0 == (nint)typeof(IEnumerator))
							{
								break;
							}
							_Canon2 = (System.__Canon)(_Canon2 + 1);
							System.__Canon _Canon3 = _Canon2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ r10_v6 (GameScripts.UI.AttractableParticlesUI.AttractableParticlesSystemUI)+126]");
							if ((nint)_Canon3 < 0)
							{
								continue;
							}
							goto IL_016e;
						}
						object obj4 = (object)_Canon2 + (object)_Canon2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v509 @ r8_v10 (System.Action)+8+v502 @ rcx_v52*8]");
						object obj5 = (nint)0 + (nint)1;
						object obj6 = obj5 + 19;
						object obj7 = obj6 << 4;
						obj8 = obj7 + (object)attractableParticlesSystemUI;
						goto IL_0565;
					}
					throw new NullReferenceException();
				}
				bool flag3 = ((Dictionary<CurrencyId, AttractableParticlesSystemUI>)obj).TryGetValue((CurrencyId)typeof(IDisposable), out reference);
				obj2 = flag3;
				if (flag3)
				{
					bool flag4 = ((Dictionary<CurrencyId, AttractableParticlesSystemUI>)null).TryGetValue((CurrencyId)typeof(IDisposable), out *(flag3 ? ((AttractableParticlesSystemUI*)1) : ((AttractableParticlesSystemUI*)null)));
				}
				return;
			}
			throw new NullReferenceException();
			IL_016e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			onCompleted = (Action)1;
			obj8 = obj9;
			goto IL_0565;
			IL_0565:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v510 @ rdx_v16] (should have been resolved before IL gen)");
			nint num = (nint)typeof(CurrencyId);
			if (ex != null)
			{
				nint num2 = (nint)ex;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ rdx_v19 (Il2CppClass<System.NullReferenceException>)+40]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v528 @ r8_v11 (Il2CppClass<GameScripts.Currency.Common.CurrencyId>)+40]");
				bool flag5 = num3 != 0;
				nint num4 = (nint)typeof(CurrencyId);
				nint num5 = (nint)typeof(IEnumerator);
				if (!flag5)
				{
					bool flag6 = attractableParticlesSystems == null;
					num4 = (nint)typeof(CurrencyId);
					num5 = (nint)typeof(IEnumerator);
					if (!flag6)
					{
						if (!((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)attractableParticlesSystems).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)((Exception)ex)._className, out System.__Canon _))
						{
							Transform parent = transform;
							AttractableParticlesSystemUI attractableParticlesSystemUI2 = AssetsProvider.Instantiate(attractableParticlesSystemPrefab, parent);
							Sprite[] array2 = new Sprite[1];
							bool flag7 = (object)currenciesConfig == null;
							num4 = 5;
							num5 = 0;
							if (flag7)
							{
								throw new NullReferenceException();
							}
							CurrencyConfig config = currenciesConfig.GetConfig((CurrencyId)((Exception)ex)._className);
							bool flag8 = config == null;
							num4 = 0;
							num5 = 0;
							if (flag8)
							{
								throw new NullReferenceException();
							}
							bool flag9 = array2 == null;
							num4 = 0;
							num5 = 0;
							if (flag9)
							{
								throw new NullReferenceException();
							}
							array2[0] = config.Icon__BackingField;
							bool flag10 = (object)attractableParticlesSystemUI2 == null;
							num4 = 0;
							num5 = 0;
							if (flag10)
							{
								throw new NullReferenceException();
							}
							attractableParticlesSystemUI2.sprites = array2;
							attractableParticlesSystemUI2.useVibrations = true;
							AttractToCurrencyView(attractableParticlesSystemUI2, (CurrencyId)((Exception)ex)._className);
							bool flag11 = attractableParticlesSystems == null;
							num4 = (nint)((Exception)ex)._className;
							num5 = unchecked((nint)null);
							if (flag11)
							{
								break;
							}
							((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)attractableParticlesSystems).Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)((Exception)ex)._className, (System.__Canon)(object)attractableParticlesSystemUI2);
						}
						continue;
					}
					ex = new NullReferenceException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private AttractableParticlesSystemUI SpawnParticlesSystem(CurrencyId currencyId)
	{
		Transform parent = transform;
		AttractableParticlesSystemUI attractableParticlesSystemUI = AssetsProvider.Instantiate(attractableParticlesSystemPrefab, parent);
		Sprite[] array = new Sprite[1];
		CurrencyConfig config = currenciesConfig.GetConfig(currencyId);
		if (array.Length > 0)
		{
			array[0] = config.Icon__BackingField;
			attractableParticlesSystemUI.sprites = array;
			attractableParticlesSystemUI.useVibrations = true;
			AttractToCurrencyView(attractableParticlesSystemUI, currencyId);
			((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)attractableParticlesSystems).Add((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)currencyId, (System.__Canon)(object)attractableParticlesSystemUI);
			return attractableParticlesSystemUI;
		}
		return (AttractableParticlesSystemUI)(object)new IndexOutOfRangeException();
	}

	private void AttractToCurrencyView(AttractableParticlesSystemUI particlesSystem, CurrencyId currencyId)
	{
		//IL_0305: Expected I, but got Obj
		//IL_005a: Expected I, but got Obj
		//IL_0255: Expected I, but got Obj
		//IL_00d7: Expected I, but got Obj
		//IL_008f: Expected I, but got Obj
		//IL_0101: Expected I, but got Obj
		//IL_03ef: Expected I, but got Obj
		//IL_0120: Expected Obj, but got I
		//IL_0138: Expected I, but got Obj
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Expected Obj, but got Unknown
		//IL_036d: Expected I, but got Obj
		IUIService iUIService = uiFactory;
		bool flag = uiFactory == null;
		nint num = (nint)particlesSystem;
		UnityEngine.Object obj2;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj = default;
			if (!obj)
			{
				obj2 = null;
				goto IL_0313;
			}
			iUIService = uiFactory;
			bool flag2 = uiFactory == null;
			num = unchecked((nint)null);
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj3 = default;
				bool flag3 = obj3 == null;
				num = (nint)typeof(IUIService);
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180541340");
					iUIService = null;
					UnityEngine.Object obj4 = default;
					obj2 = obj4;
					goto IL_0313;
				}
			}
		}
		goto IL_02d3;
		IL_040d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_03fd:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_040d;
		IL_0313:
		NullReferenceException ex;
		if ((bool)obj2)
		{
			bool flag4 = (object)obj2 == null;
			num = unchecked((nint)null);
			if (!flag4)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rsi_v5 (UnityEngine.Object)+28]");
				bool flag5 = (nint)0 == 0;
				num = unchecked((nint)null);
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rsi_v5 (UnityEngine.Object)+28]");
					RectTransform rectTransform = ((Graphic)0).rectTransform;
					bool flag6 = (object)particlesSystem == null;
					num = unchecked((nint)null);
					if (!flag6)
					{
						particlesSystem.attractor = rectTransform;
						Action b = ((CurrencyView)obj2).PlayIconCatchAnimation;
						Delegate obj5 = particlesSystem.OnParticleAttracted;
						while (true)
						{
							Delegate obj6 = Delegate.Combine(obj5, b);
							bool flag7 = (object)obj6 == null;
							Transform transform = null;
							if (!flag7)
							{
								bool flag8 = (object)obj6.GetType() != typeof(Action);
								transform = null;
								if (!flag8)
								{
									transform = (Transform)(object)obj6;
								}
								bool flag9 = (object)transform == null;
								iUIService = null;
								num = (nint)typeof(Action);
								ex = (NullReferenceException)(object)obj6;
								if (flag9)
								{
									break;
								}
							}
							bool flag10 = (object)obj5 == particlesSystem.OnParticleAttracted;
							Delegate obj7;
							if ((object)obj5 == particlesSystem.OnParticleAttracted)
							{
								particlesSystem.OnParticleAttracted = (Action)(object)transform;
								obj7 = obj5;
							}
							else
							{
								obj7 = particlesSystem.OnParticleAttracted;
							}
							object obj8 = particlesSystem + 152;
							if (!flag10)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
								obj5 = obj7;
								continue;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
							return;
						}
						goto IL_03fd;
					}
				}
			}
		}
		else
		{
			Transform transform2 = base.transform;
			bool flag11 = (object)particlesSystem == null;
			num = unchecked((nint)null);
			if (!flag11)
			{
				bool flag12 = (object)transform2 == null;
				Transform transform3 = null;
				if (!flag12)
				{
					bool flag13 = (object)transform2.GetType() != typeof(RectTransform);
					transform3 = null;
					if (!flag13)
					{
						transform3 = transform2;
					}
					bool flag14 = (object)transform3 == null;
					num = (nint)typeof(RectTransform);
					if (flag14)
					{
						goto IL_040d;
					}
				}
				particlesSystem.attractor = (RectTransform)transform3;
				return;
			}
		}
		goto IL_02d3;
		IL_02d3:
		ex = new NullReferenceException();
		goto IL_03fd;
	}

	public CurrencyAttractableParticlesPlayer()
	{
		Dictionary<CurrencyId, AttractableParticlesSystemUI> dictionary = new Dictionary<CurrencyId, AttractableParticlesSystemUI>();
		attractableParticlesSystems = dictionary;
		base._002Ector();
	}
}
