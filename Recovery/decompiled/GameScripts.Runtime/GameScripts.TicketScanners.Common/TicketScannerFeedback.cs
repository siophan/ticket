using System;
using Cpp2ILInjected;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.EffectsFactory;
using GameScripts.TicketTiers;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.TicketScanners.Common;

public class TicketScannerFeedback : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public Vector3 burstPosition;

		public Quaternion burstRotation;

		internal unsafe void _003CPlayScanStarted_003Eb__0(ParticlesEffect effect)
		{
			//IL_0011: Expected VT, but got Ref
			//IL_0011: Expected VT, but got Ref
			object obj = default;
			object obj2 = default;
			effect.Play((Vector3)(&obj), (Quaternion)(&obj2));
		}
	}

	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public Vector3 burstPosition;

		internal unsafe void _003CPlayPaidOutFeedback_003Eb__0(ParticlesEffect effect)
		{
			//IL_000d: Expected VT, but got Ref
			object obj = default;
			effect.Play((Vector3)(&obj));
		}
	}

	private TicketScannerSlotGlow slotGlow;

	private Transform scanBurstPoint;

	private Transform winBurstPoint;

	private IAudioService audioService;

	private ICameraService cameraService;

	private IEffectsFactory effectsFactory;

	private TicketTiersConfig tiersConfig;

	private TicketScannerConfig scannerConfig;

	private SoundsConfig.SoundConfig idleSound;

	private SoundsConfig.SoundConfig scanningSound;

	private SoundsConfig.SoundConfig loopConfig;

	private TicketScanner ticketScanner;

	private TicketScannerArrival arrival;

	private SoundHandle arrivalPlayback;

	private SoundHandle loopPlayback;

	private void Construct(IAudioService audioService, ICameraService cameraService, IEffectsFactory effectsFactory, IConfigsProvider configsProvider)
	{
		//IL_00dd: Expected Obj, but got I
		//IL_007d: Expected Obj, but got I
		//IL_0086: Expected Obj, but got I4
		//IL_015d: Expected Obj, but got I
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		this.audioService = audioService;
		this.cameraService = cameraService;
		this.effectsFactory = effectsFactory;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketTiersConfig ticketTiersConfig = default;
		tiersConfig = ticketTiersConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketScannerConfig ticketScannerConfig = default;
		scannerConfig = ticketScannerConfig;
		nint num = 0;
		object obj2 = default;
		object obj = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v2+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00bd;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v2+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ r8_v8+v162 @ rcx_v21*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v2+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_00bd;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ r8_v8+8+v214 @ rdx_v18*8]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rsi_v3 (Il2CppMethodInfo)+50]");
		object obj8 = num2 + 0;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + obj;
		goto IL_00cc;
		IL_00bd:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00cc;
		IL_00cc:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v215 @ rax_v12+8]");
		SoundsConfig config = ((IConfigsProvider)0).GetConfig<SoundsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v230 @ rax_v13 (GameScripts.Services.AudioService.SoundsConfig)+8] (should have been resolved before IL gen)");
		ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary = default;
		SoundsConfig.SoundConfig config2 = configsContainerDictionary.GetConfig(SoundId.TicketScannerIdle);
		idleSound = config2;
		SoundsConfig.SoundConfig config3 = configsContainerDictionary.GetConfig(SoundId.TicketScanStarted);
		scanningSound = config3;
	}

	private void Awake()
	{
		TicketScanner component = GetComponent<TicketScanner>();
		ticketScanner = component;
		TicketScannerArrival component2 = GetComponent<TicketScannerArrival>();
		arrival = component2;
	}

	private void OnEnable()
	{
		//IL_04f8: Expected Obj, but got I4
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Expected Obj, but got Unknown
		//IL_0544: Expected Obj, but got I4
		//IL_0549: Expected I, but got Obj
		//IL_0111: Expected Obj, but got I4
		//IL_0163: Expected I, but got Obj
		//IL_018a: Expected Obj, but got I4
		//IL_018f: Expected I, but got Obj
		//IL_0132: Expected I, but got Obj
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Expected Obj, but got Unknown
		//IL_0276: Expected Obj, but got I4
		//IL_02c8: Expected I, but got Obj
		//IL_02ef: Expected Obj, but got I4
		//IL_02f4: Expected I, but got Obj
		//IL_0297: Expected I, but got Obj
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Expected Obj, but got Unknown
		//IL_03cd: Expected Obj, but got I4
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Expected Obj, but got Unknown
		//IL_06d0: Expected Obj, but got I4
		//IL_06d5: Expected I, but got Obj
		TicketScanner ticketScanner = this.ticketScanner;
		Action action = PlayInsertedFeedback;
		bool flag = (object)this.ticketScanner == null;
		Action action2 = action;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_04a7;
		}
		Delegate obj3 = ticketScanner.OnTicketInserted;
		Action typeFromHandle;
		while (true)
		{
			Delegate obj4 = Delegate.Combine(obj3, action);
			bool flag2 = (object)obj4 == null;
			Delegate obj5 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj4.GetType() != typeof(Action);
				obj5 = null;
				if (!flag3)
				{
					obj5 = obj4;
				}
				bool flag4 = (object)obj5 == null;
				typeFromHandle = (Action)(object)typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == ticketScanner.OnTicketInserted;
			Delegate obj6;
			if ((object)obj3 == ticketScanner.OnTicketInserted)
			{
				ticketScanner.OnTicketInserted = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = ticketScanner.OnTicketInserted;
			}
			object obj7 = ticketScanner + 168;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_073a;
		IL_0745:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_0631;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		TicketScanner ticketScanner2 = this.ticketScanner;
		Action<TicketTierId> action3 = PlayScanStarted;
		bool flag6 = (object)this.ticketScanner == null;
		action2 = action;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag6)
		{
			goto IL_04a7;
		}
		Delegate obj8 = ticketScanner2.OnScanStarted;
		Delegate obj9;
		Action<TicketTierId> action4 = default;
		while (true)
		{
			obj9 = Delegate.Combine(obj8, action3);
			Action<TicketTierId> onScanStarted;
			if ((object)obj9 == null)
			{
				nint num2 = (nint)action3;
				onScanStarted = null;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				bool flag7 = action4 == null;
				nint num2 = (nint)typeof(Action<TicketTierId>);
				onScanStarted = action4;
				ticketScanner = (TicketScanner)(object)obj9;
				action2 = (Action)(object)typeof(Action<TicketTierId>);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag7)
				{
					break;
				}
			}
			bool flag8 = (object)obj8 == ticketScanner2.OnScanStarted;
			Delegate obj10;
			if ((object)obj8 == ticketScanner2.OnScanStarted)
			{
				ticketScanner2.OnScanStarted = onScanStarted;
				obj10 = obj8;
			}
			else
			{
				obj10 = ticketScanner2.OnScanStarted;
			}
			object obj11 = this.ticketScanner + 176;
			if (!flag8)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj8 = obj10;
				continue;
			}
			goto IL_0217;
		}
		goto IL_05b8;
		IL_0631:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_05b8;
		IL_073a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_05b8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		typeFromHandle = action2;
		goto IL_073a;
		IL_037c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		ticketScanner = (TicketScanner)(object)arrival;
		Action action5 = PlayArrival;
		bool flag9 = (object)arrival == null;
		action2 = action5;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag9)
		{
			goto IL_04a7;
		}
		Delegate obj12 = (Delegate)ticketScanner.currencyService;
		NullReferenceException ex;
		while (true)
		{
			Delegate obj13 = Delegate.Combine(obj12, action5);
			bool flag10 = (object)obj13 == null;
			Delegate obj14 = null;
			if (!flag10)
			{
				bool flag11 = (object)obj13.GetType() != typeof(Action);
				obj14 = null;
				if (!flag11)
				{
					obj14 = obj13;
				}
				bool flag12 = (object)obj14 == null;
				action2 = action5;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj13;
				if (flag12)
				{
					break;
				}
			}
			bool flag13 = obj12 == ticketScanner.currencyService;
			Delegate obj15;
			if (obj12 == ticketScanner.currencyService)
			{
				ticketScanner.currencyService = (ICurrencyService)obj14;
				obj15 = obj12;
			}
			else
			{
				obj15 = (Delegate)ticketScanner.currencyService;
			}
			object obj16 = ticketScanner + 120;
			if (!flag13)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj12 = obj15;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			return;
		}
		goto IL_0745;
		IL_0217:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		TicketScanner ticketScanner3 = this.ticketScanner;
		Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> action6 = PlayPaidOutFeedback;
		bool flag14 = (object)this.ticketScanner == null;
		ticketScanner = (TicketScanner)(object)obj9;
		action2 = (Action)(object)typeof(Action<TicketTierId>);
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag14)
		{
			goto IL_04a7;
		}
		Delegate obj17 = ticketScanner3.OnScanPaidOut;
		Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> action7 = default;
		while (true)
		{
			Delegate obj18 = Delegate.Combine(obj17, action6);
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> onScanPaidOut;
			if ((object)obj18 == null)
			{
				nint num3 = (nint)action6;
				onScanPaidOut = null;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				bool flag15 = action7 == null;
				nint num3 = (nint)typeof(Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price>);
				onScanPaidOut = action7;
				ticketScanner = (TicketScanner)(object)obj18;
				action2 = (Action)(object)typeof(Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price>);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag15)
				{
					break;
				}
			}
			bool flag16 = (object)obj17 == ticketScanner3.OnScanPaidOut;
			Delegate obj19;
			if ((object)obj17 == ticketScanner3.OnScanPaidOut)
			{
				ticketScanner3.OnScanPaidOut = onScanPaidOut;
				obj19 = obj17;
			}
			else
			{
				obj19 = ticketScanner3.OnScanPaidOut;
			}
			object obj20 = this.ticketScanner + 192;
			if (!flag16)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj17 = obj19;
				continue;
			}
			goto IL_037c;
		}
		goto IL_0631;
		IL_04a7:
		ex = new NullReferenceException();
		goto IL_0745;
	}

	private unsafe void OnDisable()
	{
		//IL_052f: Expected Obj, but got I4
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Expected Obj, but got Unknown
		//IL_057b: Expected Obj, but got I4
		//IL_0580: Expected I, but got Obj
		//IL_0111: Expected Obj, but got I4
		//IL_0163: Expected I, but got Obj
		//IL_018a: Expected Obj, but got I4
		//IL_018f: Expected I, but got Obj
		//IL_0132: Expected I, but got Obj
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Expected Obj, but got Unknown
		//IL_0276: Expected Obj, but got I4
		//IL_02c8: Expected I, but got Obj
		//IL_02ef: Expected Obj, but got I4
		//IL_02f4: Expected I, but got Obj
		//IL_0297: Expected I, but got Obj
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Expected Obj, but got Unknown
		//IL_03cd: Expected Obj, but got I4
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Expected Obj, but got Unknown
		//IL_0707: Expected Obj, but got I4
		//IL_070c: Expected I, but got Obj
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected VT, but got Unknown
		//IL_04bf: Expected Ref, but got VT
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Expected VT, but got Unknown
		//IL_04dd: Expected Ref, but got VT
		TicketScanner ticketScanner = this.ticketScanner;
		Action action = PlayInsertedFeedback;
		bool flag = (object)this.ticketScanner == null;
		Action action2 = action;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_04de;
		}
		Delegate obj3 = ticketScanner.OnTicketInserted;
		Action typeFromHandle;
		while (true)
		{
			Delegate obj4 = Delegate.Remove(obj3, action);
			bool flag2 = (object)obj4 == null;
			Delegate obj5 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj4.GetType() != typeof(Action);
				obj5 = null;
				if (!flag3)
				{
					obj5 = obj4;
				}
				bool flag4 = (object)obj5 == null;
				typeFromHandle = (Action)(object)typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == ticketScanner.OnTicketInserted;
			Delegate obj6;
			if ((object)obj3 == ticketScanner.OnTicketInserted)
			{
				ticketScanner.OnTicketInserted = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = ticketScanner.OnTicketInserted;
			}
			object obj7 = ticketScanner + 168;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_0771;
		IL_077c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_0668;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		TicketScanner ticketScanner2 = this.ticketScanner;
		Action<TicketTierId> action3 = PlayScanStarted;
		bool flag6 = (object)this.ticketScanner == null;
		action2 = action;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag6)
		{
			goto IL_04de;
		}
		Delegate obj8 = ticketScanner2.OnScanStarted;
		Delegate obj9;
		Action<TicketTierId> action4 = default;
		while (true)
		{
			obj9 = Delegate.Remove(obj8, action3);
			Action<TicketTierId> onScanStarted;
			if ((object)obj9 == null)
			{
				nint num2 = (nint)action3;
				onScanStarted = null;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				bool flag7 = action4 == null;
				nint num2 = (nint)typeof(Action<TicketTierId>);
				onScanStarted = action4;
				ticketScanner = (TicketScanner)(object)obj9;
				action2 = (Action)(object)typeof(Action<TicketTierId>);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag7)
				{
					break;
				}
			}
			bool flag8 = (object)obj8 == ticketScanner2.OnScanStarted;
			Delegate obj10;
			if ((object)obj8 == ticketScanner2.OnScanStarted)
			{
				ticketScanner2.OnScanStarted = onScanStarted;
				obj10 = obj8;
			}
			else
			{
				obj10 = ticketScanner2.OnScanStarted;
			}
			object obj11 = this.ticketScanner + 176;
			if (!flag8)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj8 = obj10;
				continue;
			}
			goto IL_0217;
		}
		goto IL_05ef;
		IL_0668:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_05ef;
		IL_0771:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_05ef:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		typeFromHandle = action2;
		goto IL_0771;
		IL_037c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		ticketScanner = (TicketScanner)(object)arrival;
		Action action5 = PlayArrival;
		bool flag9 = (object)arrival == null;
		action2 = action5;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag9)
		{
			goto IL_04de;
		}
		Delegate obj12 = (Delegate)ticketScanner.currencyService;
		NullReferenceException ex;
		while (true)
		{
			Delegate obj13 = Delegate.Remove(obj12, action5);
			bool flag10 = (object)obj13 == null;
			Delegate obj14 = null;
			if (!flag10)
			{
				bool flag11 = (object)obj13.GetType() != typeof(Action);
				obj14 = null;
				if (!flag11)
				{
					obj14 = obj13;
				}
				bool flag12 = (object)obj14 == null;
				action2 = action5;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj13;
				if (flag12)
				{
					break;
				}
			}
			bool flag13 = obj12 == ticketScanner.currencyService;
			Delegate obj15;
			if (obj12 == ticketScanner.currencyService)
			{
				ticketScanner.currencyService = (ICurrencyService)obj14;
				obj15 = obj12;
			}
			else
			{
				obj15 = (Delegate)ticketScanner.currencyService;
			}
			object obj16 = ticketScanner + 120;
			if (!flag13)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj12 = obj15;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			SoundHandle soundHandle = (SoundHandle)(this + 136);
			((SoundHandle*)soundHandle)->Stop();
			SoundHandle soundHandle2 = (SoundHandle)(this + 152);
			((SoundHandle*)soundHandle2)->Stop();
			return;
		}
		goto IL_077c;
		IL_0217:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		TicketScanner ticketScanner3 = this.ticketScanner;
		Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> action6 = PlayPaidOutFeedback;
		bool flag14 = (object)this.ticketScanner == null;
		ticketScanner = (TicketScanner)(object)obj9;
		action2 = (Action)(object)typeof(Action<TicketTierId>);
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag14)
		{
			goto IL_04de;
		}
		Delegate obj17 = ticketScanner3.OnScanPaidOut;
		Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> action7 = default;
		while (true)
		{
			Delegate obj18 = Delegate.Remove(obj17, action6);
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> onScanPaidOut;
			if ((object)obj18 == null)
			{
				nint num3 = (nint)action6;
				onScanPaidOut = null;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				bool flag15 = action7 == null;
				nint num3 = (nint)typeof(Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price>);
				onScanPaidOut = action7;
				ticketScanner = (TicketScanner)(object)obj18;
				action2 = (Action)(object)typeof(Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price>);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag15)
				{
					break;
				}
			}
			bool flag16 = (object)obj17 == ticketScanner3.OnScanPaidOut;
			Delegate obj19;
			if ((object)obj17 == ticketScanner3.OnScanPaidOut)
			{
				ticketScanner3.OnScanPaidOut = onScanPaidOut;
				obj19 = obj17;
			}
			else
			{
				obj19 = ticketScanner3.OnScanPaidOut;
			}
			object obj20 = this.ticketScanner + 192;
			if (!flag16)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj17 = obj19;
				continue;
			}
			goto IL_037c;
		}
		goto IL_0668;
		IL_04de:
		ex = new NullReferenceException();
		goto IL_077c;
	}

	private void Update()
	{
		FollowLoop();
	}

	private unsafe void FollowLoop()
	{
		//IL_005b: Expected Obj, but got I4
		//IL_0072: Expected Obj, but got I4
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected VT, but got Unknown
		//IL_021e: Expected Ref, but got VT
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected VT, but got Unknown
		//IL_0090: Expected Ref, but got VT
		//IL_00a2: Expected Obj, but got I
		//IL_0139: Invalid comparison between I4 and F4
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected VT, but got Unknown
		//IL_01a4: Expected Ref, but got VT
		//IL_0200: Expected VT, but got Obj
		if (audioService == null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		TicketScanner ticketScanner = this.ticketScanner;
		bool isScanning = ticketScanner.isScanning;
		object obj2 = 104;
		if (!isScanning)
		{
			obj2 = 96;
		}
		SoundsConfig.SoundConfig soundConfig = loopConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v300 @ rax_v7+this @ rcx (GameScripts.TicketScanners.Common.TicketScannerFeedback)]");
		if (soundConfig != null)
		{
			SoundHandle soundHandle = (SoundHandle)(this + 152);
			((SoundHandle*)soundHandle)->Stop();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v300 @ rax_v7+this @ rcx (GameScripts.TicketScanners.Common.TicketScannerFeedback)]");
			loopConfig = (SoundsConfig.SoundConfig)0;
		}
		if (this.ticketScanner.IsBought)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj3 = default;
			if (obj3 != null)
			{
				TicketScanner ticketScanner2 = this.ticketScanner;
				if (ticketScanner2.isScanning)
				{
					float timeScale = Time.timeScale;
					if (!(0f < timeScale))
					{
						goto IL_0205;
					}
				}
				SoundsConfig.SoundConfig soundConfig2 = loopConfig;
				AssetReference[] array = soundConfig2.Clips__BackingField;
				if (array.Length == 0)
				{
					return;
				}
				SoundHandle soundHandle2 = (SoundHandle)(this + 152);
				if (!((SoundHandle*)soundHandle2)->IsActive)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj4 = default;
					if (obj4 != null)
					{
						Transform transform = base.transform;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014FA0");
						object obj5 = default;
						loopPlayback = (SoundHandle)obj5;
					}
				}
				return;
			}
		}
		goto IL_0205;
		IL_0205:
		SoundHandle soundHandle3 = (SoundHandle)(this + 152);
		((SoundHandle*)soundHandle3)->Stop();
	}

	private void PlayArrival()
	{
		//IL_000d: Expected I, but got Obj
		//IL_00a8: Expected VT, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00db: Expected I, but got Obj
		//IL_0190: Expected Obj, but got I
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0113: Expected Obj, but got I
		//IL_011c: Expected Obj, but got I4
		//IL_01e1: Expected Obj, but got I
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected Obj, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		Transform transform = base.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r8_v12+v130 @ rax_v28*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r8_v12+8+v188 @ rcx_v20*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v185 @ rax_v5] (should have been resolved before IL gen)");
		object obj10 = default;
		arrivalPlayback = (SoundHandle)obj10;
		ICameraService cameraService = this.cameraService;
		Transform transform2 = base.transform;
		Vector3 position = transform2.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v270 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0153;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v270 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj11 = 0;
		object obj12 = 0;
		while (true)
		{
			object obj13 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ r8_v9+v291 @ rax_v17*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj12++;
			object obj14 = obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v270 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj14 < 0)
			{
				continue;
			}
			goto IL_0153;
		}
		object obj15 = obj12 + obj12;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ r8_v9+8+v346 @ rcx_v15*8]");
		object obj16 = (nint)0 + (nint)10;
		object obj17 = obj16 + 19;
		object obj18 = obj17 << 4;
		object obj19 = obj18 + num2;
		goto IL_0162;
		IL_0162:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v343 @ rax_v11] (should have been resolved before IL gen)");
		return;
		IL_0153:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0162;
	}

	private unsafe void PlayScanStarted(TicketTierId tierId)
	{
		//IL_0038: Expected I, but got Obj
		//IL_0070: Expected Obj, but got I
		//IL_0079: Expected Obj, but got I4
		//IL_01a0: Expected Obj, but got I
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_011f: Expected VT, but got F4
		//IL_014f: Expected VT, but got F4
		_003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass22_0();
		FollowLoop();
		ICameraService cameraService = this.cameraService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00b0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ r9_v7+v274 @ rax_v22*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00b0;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ r9_v7+8+v329 @ rcx_v23*8]");
		object obj6 = (nint)0 + (nint)10;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_021a;
		IL_00b0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_021a;
		IL_021a:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v338 @ rax_v9] (should have been resolved before IL gen)");
		TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(tierId);
		if (config.ScanStartedEffect__BackingField != EffectId.None)
		{
			Vector3 position2 = scanBurstPoint.position;
			CS_0024_003C_003E8__locals2.burstPosition = (Vector3)position2.x;
			_ = position2.z;
			CS_0024_003C_003E8__locals2.burstRotation = (Quaternion)scanBurstPoint.rotation.x;
			Action<ParticlesEffect> action = (ParticlesEffect effect) =>
			{
				//IL_0011: Expected VT, but got Ref
				//IL_0011: Expected VT, but got Ref
				object obj10 = default;
				object obj11 = default;
				effect.Play((Vector3)(&obj10), (Quaternion)(&obj11));
			};
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016C90");
		}
	}

	private unsafe void PlayInsertedFeedback()
	{
		//IL_0013: Expected VT, but got Ref
		//IL_027e: Expected VT, but got Ref
		//IL_0061: Expected I, but got Obj
		//IL_0099: Expected Obj, but got I
		//IL_00a2: Expected Obj, but got I4
		//IL_0125: Expected I, but got Obj
		//IL_01da: Expected Obj, but got I
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_015d: Expected Obj, but got I
		//IL_0166: Expected Obj, but got I4
		//IL_022b: Expected Obj, but got I
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected Obj, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected Obj, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		TicketScannerSlotGlow ticketScannerSlotGlow = slotGlow;
		Color color = default;
		ticketScannerSlotGlow.ApplyColor((Color)(&color));
		if (ticketScannerSlotGlow.IsOpen__BackingField)
		{
			Color openColor = ticketScannerSlotGlow.openColor;
		}
		else
		{
			Color openColor = ticketScannerSlotGlow.closedColor;
		}
		ticketScannerSlotGlow.FadeTo((Color)(&color), ticketScannerSlotGlow.flareDuration);
		IAudioService audioService = this.audioService;
		Transform transform = base.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00d9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r8_v13+v225 @ rax_v29*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00d9;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r8_v13+8+v283 @ rcx_v21*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00e8;
		IL_019d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01ac;
		IL_01ac:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v378 @ rax_v12] (should have been resolved before IL gen)");
		return;
		IL_00e8:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v280 @ rax_v7] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Transform transform2 = base.transform;
		Vector3 position = transform2.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v305 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_019d;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v305 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ r8_v10+v326 @ rax_v18*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v305 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_019d;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v321 @ r8_v10+8+v381 @ rcx_v16*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_01ac;
		IL_00d9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00e8;
	}

	private unsafe void PlayPaidOutFeedback(TicketTierId tierId, TicketScannerConfig.ScanMultiplier face, Price payout)
	{
		//IL_00c1: Expected Obj, but got I4
		//IL_00e2: Expected I, but got Obj
		//IL_00b3: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_011b: Expected Obj, but got I
		//IL_0124: Expected Obj, but got I4
		//IL_00a5: Expected Obj, but got I4
		//IL_01d6: Expected Obj, but got I
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected Obj, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_0097: Expected Obj, but got I4
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		//IL_0089: Expected Obj, but got I4
		//IL_0289: Expected VT, but got F4
		_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals1 = new _003C_003Ec__DisplayClass24_0();
		ICameraService cameraService = this.cameraService;
		if (!face.IsJackpot__BackingField)
		{
			bool flag = tierId == TicketTierId.Common;
			if (!flag)
			{
				object obj = tierId - 1;
				if (!flag)
				{
					if ((nint)obj != 1)
					{
						object obj2 = 29;
					}
					else
					{
						object obj2 = 28;
					}
				}
				else
				{
					object obj2 = 27;
				}
			}
			else
			{
				object obj2 = 26;
			}
		}
		else
		{
			object obj2 = 30;
		}
		Vector3 position = winBurstPoint.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_015b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ r8_v13+v399 @ rax_v23*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_015b;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ r8_v13+8+v455 @ rcx_v22*8]");
		object obj8 = (nint)0 + (nint)10;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + num;
		goto IL_016a;
		IL_016a:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v452 @ rax_v7] (should have been resolved before IL gen)");
		TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(tierId);
		if (face.IsJackpot__BackingField)
		{
		}
		Transform transform = base.transform;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014FA0");
		EffectId effectId;
		if (face.IsJackpot__BackingField)
		{
			TicketScannerConfig ticketScannerConfig = scannerConfig;
			effectId = ticketScannerConfig.JackpotPaidOutEffect__BackingField;
		}
		else
		{
			effectId = config.PaidOutEffect__BackingField;
		}
		if (effectId != EffectId.None)
		{
			Vector3 position2 = winBurstPoint.position;
			CS_0024_003C_003E8__locals1.burstPosition = (Vector3)position2.x;
			_ = position2.z;
			Action<ParticlesEffect> action = (ParticlesEffect effect) =>
			{
				//IL_000d: Expected VT, but got Ref
				object obj12 = default;
				effect.Play((Vector3)(&obj12));
			};
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016C90");
		}
		return;
		IL_015b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_016a;
	}
}
