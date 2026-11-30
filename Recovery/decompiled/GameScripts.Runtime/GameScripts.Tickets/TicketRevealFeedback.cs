using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Core.Common;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.EffectsFactory;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets;

public class TicketRevealFeedback : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public Vector3 point;

		public Quaternion rotation;

		internal unsafe void _003CPlayRevealEffect_003Eb__0(ParticlesEffect effect)
		{
			//IL_0011: Expected VT, but got Ref
			//IL_0011: Expected VT, but got Ref
			object obj = default;
			object obj2 = default;
			effect.Play((Vector3)(&obj), (Quaternion)(&obj2));
		}
	}

	private ShineSweep shine;

	private AttractAnimation pop;

	private ParticleSystem sparkles;

	private float sparkleIntensity = 2.5f;

	private IAudioService audioService;

	private ICameraService cameraService;

	private IEffectsFactory effectsFactory;

	private TicketTiersConfig tiersConfig;

	private Ticket ticket;

	private void Construct(IAudioService audioService, ICameraService cameraService, IEffectsFactory effectsFactory, IConfigsProvider configsProvider)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
		this.effectsFactory = effectsFactory;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		TicketTiersConfig ticketTiersConfig = default;
		tiersConfig = ticketTiersConfig;
	}

	private void Awake()
	{
		Ticket component = GetComponent<Ticket>();
		ticket = component;
	}

	private void OnEnable()
	{
		Ticket ticket = this.ticket;
		Action value = PlayRevealFeedback;
		ticket.ScratchSurface__BackingField.OnRevealed += value;
	}

	private void OnDisable()
	{
		Ticket ticket = this.ticket;
		Action value = PlayRevealFeedback;
		ticket.ScratchSurface__BackingField.OnRevealed -= value;
	}

	private unsafe void PlayRevealFeedback()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_002f: Expected I, but got Obj
		//IL_00c2: Expected Obj, but got I4
		//IL_04bd: Expected I, but got Obj
		//IL_0552: Expected Obj, but got Ref
		//IL_04f5: Expected Obj, but got I
		//IL_04fe: Expected Obj, but got I4
		//IL_026c: Expected VT, but got Ref
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Expected Obj, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected Obj, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected Obj, but got Unknown
		//IL_016d: Expected Obj, but got I4
		//IL_02ef: Expected VT, but got Ref
		//IL_02fd: Expected VT, but got Ref
		//IL_0338: Expected Ref, but got VT
		//IL_010f: Expected Obj, but got I4
		//IL_0598: Expected Obj, but got I
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Expected Obj, but got Unknown
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Expected Obj, but got Unknown
		//IL_035a: Expected Obj, but got I4
		//IL_015f: Expected Obj, but got I4
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Expected Obj, but got Unknown
		//IL_018c: Expected I, but got Obj
		//IL_0397: Expected VT, but got F4
		//IL_0151: Expected Obj, but got I4
		//IL_03cf: Expected VT, but got F4
		//IL_0221: Expected Obj, but got Ref
		//IL_0231: Expected Obj, but got I
		//IL_01c4: Expected Obj, but got I
		//IL_01cd: Expected Obj, but got I4
		//IL_0143: Expected Obj, but got I4
		//IL_0420: Expected Obj, but got I
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Expected Obj, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Expected Obj, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		shine.Play();
		AttractAnimation attractAnimation = pop;
		nint num = (nint)attractAnimation;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v311 @ rdx_v4 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180] (should have been resolved before IL gen)");
		TicketTiersConfig.TicketTierConfig config;
		Vector3 position;
		object obj6;
		object obj3;
		if (!this.ticket.IsCodeTicket)
		{
			Ticket ticket = this.ticket;
			config = tiersConfig.GetConfig(ticket.Tier__BackingField);
			PlayCueInHands(config.RevealSound__BackingField);
			Ticket ticket2 = this.ticket;
			bool flag = !ticket2.IsHeld__BackingField;
			obj3 = 0;
			if (!flag)
			{
				ICameraService cameraService = this.cameraService;
				bool flag2 = ticket2.Tier__BackingField == TicketTierId.Common;
				if (!flag2)
				{
					object obj4 = ticket2.Tier__BackingField - 1;
					if (!flag2)
					{
						if ((nint)obj4 != 1)
						{
							object obj5 = 19;
						}
						else
						{
							object obj5 = 18;
						}
					}
					else
					{
						object obj5 = 17;
					}
				}
				else
				{
					object obj5 = 16;
				}
				Transform transform = base.transform;
				position = transform.position;
				nint num2 = (nint)cameraService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v728 @ r10_v6 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0204;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v728 @ r10_v6 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
				obj6 = 0;
				object obj7 = 0;
				while (true)
				{
					object obj8 = obj7 + obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v745 @ r9_v11+v747 @ rax_v59*8]");
					if (0 == (nint)typeof(ICameraService))
					{
						break;
					}
					obj7++;
					object obj9 = obj7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v728 @ r10_v6 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
					if ((nint)obj9 < 0)
					{
						continue;
					}
					goto IL_0204;
				}
				object obj10 = obj7 + obj7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v745 @ r9_v11+8+v805 @ rcx_v49*8]");
				object obj11 = (nint)0 + (nint)10;
				object obj12 = obj11 + 19;
				object obj13 = obj12 << 4;
				object obj14 = obj13 + num2;
				goto IL_0213;
			}
			goto IL_05c6;
		}
		PlayCueInHands(SoundId.CodeTicketRevealed);
		Ticket ticket3 = this.ticket;
		if (!ticket3.IsHeld__BackingField)
		{
			return;
		}
		ICameraService cameraService2 = this.cameraService;
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		nint num3 = (nint)cameraService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v567 @ r9_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0535;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v567 @ r9_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj15 = 0;
		object obj16 = 0;
		while (true)
		{
			object obj17 = obj16 + obj16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v610 @ r8_v9+v615 @ rax_v20*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj16++;
			object obj18 = obj16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v567 @ r9_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj18 < 0)
			{
				continue;
			}
			goto IL_0535;
		}
		object obj19 = obj16 + obj16;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v610 @ r8_v9+8+v703 @ rcx_v15*8]");
		object obj20 = (nint)0 + (nint)10;
		object obj21 = obj20 + 19;
		object obj22 = obj21 << 4;
		object obj23 = obj22 + num3;
		goto IL_0544;
		IL_0535:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0544;
		IL_0204:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0213;
		IL_0213:
		obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 105));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v802 @ rax_v53+8]");
		obj6 = 0;
		_ = position.x;
		_ = position.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v802 @ rax_v53] (should have been resolved before IL gen)");
		goto IL_05c6;
		IL_05c6:
		_ = 0;
		if (config.RevealSparkles__BackingField != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
			Color color = (Color)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 105));
			object obj24 = config.Color__BackingField * sparkleIntensity;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rax_v28 (GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig)+24]");
			object obj25 = 0 * sparkleIntensity;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rax_v28 (GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig)+28]");
			object obj26 = 0 * sparkleIntensity;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rax_v28 (GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig)+2C]");
			_ = 0;
			ParticleSystem.MinMaxGradient minMaxGradient = color;
			ParticleSystem.MinMaxGradient startColor = (ParticleSystem.MinMaxGradient)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 89));
			ParticleSystem.MainModule mainModule = (ParticleSystem.MainModule)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 103));
			_ = minMaxGradient.m_Mode;
			_ = minMaxGradient.m_GradientMax;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v712 @ rax_v48 (UnityEngine.ParticleSystem+MinMaxGradient)+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v712 @ rax_v48 (UnityEngine.ParticleSystem+MinMaxGradient)+30]");
			_ = 0;
			((ParticleSystem.MainModule*)mainModule)->startColor = startColor;
			sparkles.Emit(config.RevealSparkles__BackingField);
			obj3 = 0;
		}
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass16_0();
		if (config.RevealEffect__BackingField != EffectId.None)
		{
			Transform transform3 = base.transform;
			Vector3 position3 = transform3.position;
			CS_0024_003C_003E8__locals2.point = (Vector3)position3.x;
			_ = position3.z;
			Transform transform4 = base.transform;
			CS_0024_003C_003E8__locals2.rotation = (Quaternion)transform4.rotation.x;
			Action<ParticlesEffect> action = (ParticlesEffect effect) =>
			{
				//IL_0011: Expected VT, but got Ref
				//IL_0011: Expected VT, but got Ref
				object obj28 = default;
				object obj29 = default;
				effect.Play((Vector3)(&obj28), (Quaternion)(&obj29));
			};
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016C90");
		}
		return;
		IL_0544:
		object obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 105));
		_ = position2.x;
		_ = position2.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v700 @ rax_v14] (should have been resolved before IL gen)");
	}

	private void PlayCueInHands(SoundId cue)
	{
		//IL_005a: Expected I, but got Obj
		//IL_0092: Expected Obj, but got I
		//IL_009b: Expected Obj, but got I4
		//IL_0113: Expected Obj, but got I
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		Ticket ticket = this.ticket;
		if (!ticket.IsHeld__BackingField)
		{
			return;
		}
		IAudioService audioService = this.audioService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00d2;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r8_v8+v204 @ rax_v15*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00d2;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ r8_v8+8+v260 @ rcx_v13*8]");
		object obj6 = (nint)0 + (nint)7;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00e1;
		IL_00e1:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v257 @ rax_v8] (should have been resolved before IL gen)");
		return;
		IL_00d2:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00e1;
	}

	private unsafe void BurstSparkles(TicketTiersConfig.TicketTierConfig tier)
	{
		//IL_0035: Expected VT, but got Ref
		//IL_004b: Expected VT, but got Ref
		if (tier.RevealSparkles__BackingField != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
			object obj = default;
			ParticleSystem.MinMaxGradient minMaxGradient = (Color)(&obj);
			ParticleSystem.MainModule mainModule = default;
			object obj2 = default;
			mainModule.startColor = (ParticleSystem.MinMaxGradient)(&obj2);
			sparkles.Emit(tier.RevealSparkles__BackingField);
		}
	}

	private unsafe void PlayRevealEffect(TicketTiersConfig.TicketTierConfig tier)
	{
		//IL_005a: Expected VT, but got F4
		//IL_0092: Expected VT, but got F4
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass16_0();
		if (tier.RevealEffect__BackingField != EffectId.None)
		{
			Transform transform = base.transform;
			Vector3 position = transform.position;
			CS_0024_003C_003E8__locals2.point = (Vector3)position.x;
			_ = position.z;
			Transform transform2 = base.transform;
			CS_0024_003C_003E8__locals2.rotation = (Quaternion)transform2.rotation.x;
			Action<ParticlesEffect> action = (ParticlesEffect effect) =>
			{
				//IL_0011: Expected VT, but got Ref
				//IL_0011: Expected VT, but got Ref
				object obj = default;
				object obj2 = default;
				effect.Play((Vector3)(&obj), (Quaternion)(&obj2));
			};
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180016C90");
		}
	}
}
