using System;
using Cpp2ILInjected;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.VibrationsService;
using UnityEngine;

namespace GameScripts.Tools;

public class ScratchToolFeedback : MonoBehaviour, IInjectable
{
	private ParticleSystem glints;

	private ParticlesBoxCollision glintsCollision;

	private SoundId scrapeSound = SoundId.CoinScrape;

	private SoundId textureSound = SoundId.CoinScrapeTexture;

	private SoundId cuttingStrokeSound;

	private float fullRemovalRate = 0.35f;

	private float levelSmoothTime = 0.06f;

	private float glintsPerSecond = 35f;

	private IAudioService audioService;

	private ICameraService cameraService;

	private IVibrationsService vibrationsService;

	private ScratchTool tool;

	private float scrapeLevel;

	private float scrapeLevelVelocity;

	private SoundHandle scrapePlayback;

	private SoundHandle texturePlayback;

	private SoundHandle cuttingPlayback;

	private void Construct(IAudioService audioService, ICameraService cameraService, IVibrationsService vibrationsService)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
		this.vibrationsService = vibrationsService;
	}

	private void Awake()
	{
		ScratchTool component = GetComponent<ScratchTool>();
		tool = component;
	}

	private void OnEnable()
	{
		//IL_045c: Expected Obj, but got I4
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Expected Obj, but got Unknown
		//IL_04a8: Expected Obj, but got I4
		//IL_04ad: Expected I, but got Obj
		//IL_0109: Expected Obj, but got I4
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Expected Obj, but got Unknown
		//IL_0544: Expected Obj, but got I4
		//IL_0549: Expected I, but got Obj
		//IL_0221: Expected Obj, but got I4
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Expected Obj, but got Unknown
		//IL_05e0: Expected Obj, but got I4
		//IL_05e5: Expected I, but got Obj
		//IL_0339: Expected Obj, but got I4
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Expected Obj, but got Unknown
		//IL_067c: Expected Obj, but got I4
		//IL_0681: Expected I, but got Obj
		ScratchTool scratchTool = tool;
		Action b = PlayRaised;
		bool flag = (object)tool == null;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_0413;
		}
		Delegate obj3 = scratchTool.OnRaised;
		while (true)
		{
			Delegate obj4 = Delegate.Combine(obj3, b);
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
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == scratchTool.OnRaised;
			Delegate obj6;
			if ((object)obj3 == scratchTool.OnRaised)
			{
				scratchTool.OnRaised = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = scratchTool.OnRaised;
			}
			object obj7 = tool + 312;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_06e8;
		IL_0703:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_06f3;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		ScratchTool scratchTool2 = tool;
		Action b2 = PlayPutAway;
		bool flag6 = (object)tool == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag6)
		{
			goto IL_0413;
		}
		Delegate obj8 = scratchTool2.OnPutAway;
		while (true)
		{
			Delegate obj9 = Delegate.Combine(obj8, b2);
			bool flag7 = (object)obj9 == null;
			Delegate obj10 = null;
			if (!flag7)
			{
				bool flag8 = (object)obj9.GetType() != typeof(Action);
				obj10 = null;
				if (!flag8)
				{
					obj10 = obj9;
				}
				bool flag9 = (object)obj10 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag9)
				{
					break;
				}
			}
			bool flag10 = (object)obj8 == scratchTool2.OnPutAway;
			Delegate obj11;
			if ((object)obj8 == scratchTool2.OnPutAway)
			{
				scratchTool2.OnPutAway = (Action)obj10;
				obj11 = obj8;
			}
			else
			{
				obj11 = scratchTool2.OnPutAway;
			}
			object obj12 = tool + 320;
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj8 = obj11;
				continue;
			}
			goto IL_01d8;
		}
		goto IL_06f3;
		IL_06f3:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_06e8;
		IL_06e8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_0413:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0713;
		IL_02f0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		ScratchTool scratchTool3 = tool;
		Action b3 = PlaySwipeBite;
		bool flag11 = (object)tool == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag11)
		{
			goto IL_0413;
		}
		Delegate obj13 = scratchTool3.OnSwipeStarted;
		while (true)
		{
			Delegate obj14 = Delegate.Combine(obj13, b3);
			bool flag12 = (object)obj14 == null;
			Delegate obj15 = null;
			if (!flag12)
			{
				bool flag13 = (object)obj14.GetType() != typeof(Action);
				obj15 = null;
				if (!flag13)
				{
					obj15 = obj14;
				}
				bool flag14 = (object)obj15 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj14;
				if (flag14)
				{
					break;
				}
			}
			bool flag15 = (object)obj13 == scratchTool3.OnSwipeStarted;
			Delegate obj16;
			if ((object)obj13 == scratchTool3.OnSwipeStarted)
			{
				scratchTool3.OnSwipeStarted = (Action)obj15;
				obj16 = obj13;
			}
			else
			{
				obj16 = scratchTool3.OnSwipeStarted;
			}
			object obj17 = tool + 336;
			if (!flag15)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj13 = obj16;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			return;
		}
		goto IL_0713;
		IL_0713:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_0703;
		IL_01d8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		ScratchTool scratchTool4 = tool;
		Action b4 = PlayCuttingStroke;
		bool flag16 = (object)tool == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag16)
		{
			goto IL_0413;
		}
		Delegate obj18 = scratchTool4.OnCuttingStrokeStarted;
		while (true)
		{
			Delegate obj19 = Delegate.Combine(obj18, b4);
			bool flag17 = (object)obj19 == null;
			Delegate obj20 = null;
			if (!flag17)
			{
				bool flag18 = (object)obj19.GetType() != typeof(Action);
				obj20 = null;
				if (!flag18)
				{
					obj20 = obj19;
				}
				bool flag19 = (object)obj20 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag19)
				{
					break;
				}
			}
			bool flag20 = (object)obj18 == scratchTool4.OnCuttingStrokeStarted;
			Delegate obj21;
			if ((object)obj18 == scratchTool4.OnCuttingStrokeStarted)
			{
				scratchTool4.OnCuttingStrokeStarted = (Action)obj20;
				obj21 = obj18;
			}
			else
			{
				obj21 = scratchTool4.OnCuttingStrokeStarted;
			}
			object obj22 = tool + 328;
			if (!flag20)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj18 = obj21;
				continue;
			}
			goto IL_02f0;
		}
		goto IL_0703;
	}

	private unsafe void Update()
	{
		//IL_0035: Invalid comparison between F4 and I4
		//IL_0180: Expected F4, but got I4
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected Ref, but got Unknown
		//IL_00e8: Invalid comparison between F4 and I4
		//IL_005e: Invalid comparison between F4 and I4
		//IL_012d: Invalid comparison between I4 and F4
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected VT, but got Unknown
		//IL_0221: Expected Ref, but got VT
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected VT, but got Unknown
		//IL_024c: Expected Ref, but got VT
		//IL_0287: Expected F4, but got I4
		ScratchTool scratchTool = tool;
		if (scratchTool.IsInContact__BackingField && scratchTool.RemovalRate__BackingField > 0f)
		{
			float deltaTime = Time.deltaTime;
			if (deltaTime > 0f)
			{
				Transform transform = base.transform;
				Vector3 position = transform.position;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014CF0");
			}
		}
		ScratchTool scratchTool2 = tool;
		float target;
		if (scratchTool2.IsInContact__BackingField)
		{
			float deltaTime2 = Time.deltaTime;
			if (deltaTime2 > 0f)
			{
				ScratchTool scratchTool3 = tool;
				float num = scratchTool3.RemovalRate__BackingField / fullRemovalRate;
				if (!(0f > num))
				{
					bool flag = !(1f > num);
					target = 1f;
					if (!flag)
					{
						target = num;
					}
					goto IL_02d4;
				}
			}
		}
		target = 0f;
		goto IL_02d4;
		IL_02d4:
		float deltaTime3 = Time.deltaTime;
		float maxSpeed = default;
		float deltaTime4 = default;
		float num2 = Mathf.SmoothDamp(scrapeLevel, target, ref *(float*)(this + 108), levelSmoothTime, maxSpeed, deltaTime4);
		scrapeLevel = num2;
		FollowContact();
		ScratchTool scratchTool4 = tool;
		if (scratchTool4.surface != null)
		{
			ScratchTool scratchTool5 = tool;
			ParticlesBoxCollision particlesBoxCollision = glintsCollision;
			BoxCollider ticketCollider = scratchTool5.surface.TicketCollider;
			particlesBoxCollision.box = ticketCollider;
		}
		SoundHandle soundHandle = (SoundHandle)(this + 112);
		((SoundHandle*)soundHandle)->SetVolumeScale(scrapeLevel);
		SoundHandle soundHandle2 = (SoundHandle)(this + 128);
		float volumeScale = scrapeLevel * scrapeLevel;
		((SoundHandle*)soundHandle2)->SetVolumeScale(volumeScale);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		ScratchTool scratchTool6 = tool;
		bool flag2 = !scratchTool6.IsInContact__BackingField;
		float rateOverTimeMultiplier = 0f;
		if (!flag2)
		{
			rateOverTimeMultiplier = scrapeLevel * glintsPerSecond;
		}
		ParticleSystem.EmissionModule emissionModule = default;
		emissionModule.rateOverTimeMultiplier = rateOverTimeMultiplier;
	}

	private unsafe void OnDisable()
	{
		//IL_04d2: Expected Obj, but got I4
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Expected Obj, but got Unknown
		//IL_051e: Expected Obj, but got I4
		//IL_0523: Expected I, but got Obj
		//IL_0109: Expected Obj, but got I4
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Expected Obj, but got Unknown
		//IL_05ba: Expected Obj, but got I4
		//IL_05bf: Expected I, but got Obj
		//IL_0221: Expected Obj, but got I4
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Expected Obj, but got Unknown
		//IL_0656: Expected Obj, but got I4
		//IL_065b: Expected I, but got Obj
		//IL_0339: Expected Obj, but got I4
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Expected Obj, but got Unknown
		//IL_06f2: Expected Obj, but got I4
		//IL_06f7: Expected I, but got Obj
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Expected VT, but got Unknown
		//IL_042b: Expected Ref, but got VT
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Expected VT, but got Unknown
		//IL_0449: Expected Ref, but got VT
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected VT, but got Unknown
		//IL_045f: Expected VT, but got I4
		//IL_046a: Expected VT, but got I4
		//IL_0483: Expected Ref, but got VT
		ScratchTool scratchTool = tool;
		Action value = PlayRaised;
		bool flag = (object)tool == null;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_0489;
		}
		Delegate obj3 = scratchTool.OnRaised;
		while (true)
		{
			Delegate obj4 = Delegate.Remove(obj3, value);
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
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == scratchTool.OnRaised;
			Delegate obj6;
			if ((object)obj3 == scratchTool.OnRaised)
			{
				scratchTool.OnRaised = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = scratchTool.OnRaised;
			}
			object obj7 = tool + 312;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_075e;
		IL_0779:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_0769;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		ScratchTool scratchTool2 = tool;
		Action value2 = PlayPutAway;
		bool flag6 = (object)tool == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag6)
		{
			goto IL_0489;
		}
		Delegate obj8 = scratchTool2.OnPutAway;
		while (true)
		{
			Delegate obj9 = Delegate.Remove(obj8, value2);
			bool flag7 = (object)obj9 == null;
			Delegate obj10 = null;
			if (!flag7)
			{
				bool flag8 = (object)obj9.GetType() != typeof(Action);
				obj10 = null;
				if (!flag8)
				{
					obj10 = obj9;
				}
				bool flag9 = (object)obj10 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag9)
				{
					break;
				}
			}
			bool flag10 = (object)obj8 == scratchTool2.OnPutAway;
			Delegate obj11;
			if ((object)obj8 == scratchTool2.OnPutAway)
			{
				scratchTool2.OnPutAway = (Action)obj10;
				obj11 = obj8;
			}
			else
			{
				obj11 = scratchTool2.OnPutAway;
			}
			object obj12 = tool + 320;
			if (!flag10)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj8 = obj11;
				continue;
			}
			goto IL_01d8;
		}
		goto IL_0769;
		IL_0769:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_075e;
		IL_075e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_0489:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0789;
		IL_02f0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		ScratchTool scratchTool3 = tool;
		Action value3 = PlaySwipeBite;
		bool flag11 = (object)tool == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag11)
		{
			goto IL_0489;
		}
		Delegate obj13 = scratchTool3.OnSwipeStarted;
		while (true)
		{
			Delegate obj14 = Delegate.Remove(obj13, value3);
			bool flag12 = (object)obj14 == null;
			Delegate obj15 = null;
			if (!flag12)
			{
				bool flag13 = (object)obj14.GetType() != typeof(Action);
				obj15 = null;
				if (!flag13)
				{
					obj15 = obj14;
				}
				bool flag14 = (object)obj15 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj14;
				if (flag14)
				{
					break;
				}
			}
			bool flag15 = (object)obj13 == scratchTool3.OnSwipeStarted;
			Delegate obj16;
			if ((object)obj13 == scratchTool3.OnSwipeStarted)
			{
				scratchTool3.OnSwipeStarted = (Action)obj15;
				obj16 = obj13;
			}
			else
			{
				obj16 = scratchTool3.OnSwipeStarted;
			}
			object obj17 = tool + 336;
			if (!flag15)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj13 = obj16;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
			SoundHandle soundHandle = (SoundHandle)(this + 112);
			((SoundHandle*)soundHandle)->Stop();
			SoundHandle soundHandle2 = (SoundHandle)(this + 128);
			((SoundHandle*)soundHandle2)->Stop();
			SoundHandle soundHandle3 = (SoundHandle)(this + 144);
			scrapePlayback = (SoundHandle)0;
			texturePlayback = (SoundHandle)0;
			scrapeLevel = 0f;
			((SoundHandle*)soundHandle3)->Stop();
			return;
		}
		goto IL_0789;
		IL_0789:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		goto IL_0779;
		IL_01d8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		ScratchTool scratchTool4 = tool;
		Action value4 = PlayCuttingStroke;
		bool flag16 = (object)tool == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (flag16)
		{
			goto IL_0489;
		}
		Delegate obj18 = scratchTool4.OnCuttingStrokeStarted;
		while (true)
		{
			Delegate obj19 = Delegate.Remove(obj18, value4);
			bool flag17 = (object)obj19 == null;
			Delegate obj20 = null;
			if (!flag17)
			{
				bool flag18 = (object)obj19.GetType() != typeof(Action);
				obj20 = null;
				if (!flag18)
				{
					obj20 = obj19;
				}
				bool flag19 = (object)obj20 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				if (flag19)
				{
					break;
				}
			}
			bool flag20 = (object)obj18 == scratchTool4.OnCuttingStrokeStarted;
			Delegate obj21;
			if ((object)obj18 == scratchTool4.OnCuttingStrokeStarted)
			{
				scratchTool4.OnCuttingStrokeStarted = (Action)obj20;
				obj21 = obj18;
			}
			else
			{
				obj21 = scratchTool4.OnCuttingStrokeStarted;
			}
			object obj22 = tool + 328;
			if (!flag20)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj18 = obj21;
				continue;
			}
			goto IL_02f0;
		}
		goto IL_0779;
	}

	private void PlayRaised()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00d1: Expected I, but got Obj
		//IL_0186: Expected Obj, but got I
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0109: Expected Obj, but got I
		//IL_0112: Expected Obj, but got I4
		//IL_01d7: Expected Obj, but got I
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected Obj, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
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
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r8_v12+v130 @ rax_v27*8]");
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
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r8_v12+8+v188 @ rcx_v19*8]");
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
		ICameraService cameraService = this.cameraService;
		Transform transform2 = base.transform;
		Vector3 position = transform2.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0149;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ r8_v9+v288 @ rax_v16*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_0149;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ r8_v9+8+v343 @ rcx_v14*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_0158;
		IL_0158:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v340 @ rax_v10] (should have been resolved before IL gen)");
		return;
		IL_0149:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0158;
	}

	private unsafe void PlayPutAway()
	{
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected VT, but got Unknown
		//IL_0226: Expected Ref, but got VT
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected VT, but got Unknown
		//IL_023f: Expected Ref, but got VT
		//IL_024a: Expected VT, but got I4
		//IL_0255: Expected VT, but got I4
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected F4, but got I4
		//IL_00d3: Expected I, but got Obj
		//IL_018c: Expected Obj, but got I
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected Obj, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_0073: Invalid comparison between F4 and I
		//IL_010b: Expected Obj, but got I
		//IL_0114: Expected F4, but got I4
		//IL_01df: Expected Obj, but got I
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected Obj, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected Obj, but got Unknown
		//IL_0139: Invalid comparison between F4 and I
		SoundHandle soundHandle = (SoundHandle)(this + 112);
		((SoundHandle*)soundHandle)->Stop();
		SoundHandle soundHandle2 = (SoundHandle)(this + 128);
		((SoundHandle*)soundHandle2)->Stop();
		scrapePlayback = (SoundHandle)0;
		texturePlayback = (SoundHandle)0;
		IAudioService audioService = this.audioService;
		scrapeLevel = 0f;
		Transform transform = base.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0087;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		float num2 = 0f;
		while (true)
		{
			float num3 = num2 + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ r8_v14+v137 @ rax_v29 (System.Single)*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			num2++;
			float num4 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if (num4 < 0f)
			{
				continue;
			}
			goto IL_0087;
		}
		float num5 = num2 + num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ r8_v14+8+v195 @ rcx_v21 (System.Single)*8]");
		object obj2 = (nint)0 + (nint)9;
		object obj3 = obj2 + 19;
		object obj4 = obj3 << 4;
		object obj5 = obj4 + num;
		goto IL_0096;
		IL_0087:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0096;
		IL_0096:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v192 @ rax_v7] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Transform transform2 = base.transform;
		Vector3 position = transform2.position;
		nint num6 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_014d;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj6 = 0;
		float num7 = 0f;
		while (true)
		{
			float num8 = num7 + num7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ r8_v11+v295 @ rax_v18 (System.Single)*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			num7++;
			float num9 = num7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if (num9 < 0f)
			{
				continue;
			}
			goto IL_014d;
		}
		float num10 = num7 + num7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ r8_v11+8+v350 @ rcx_v16 (System.Single)*8]");
		object obj7 = (nint)0 + (nint)10;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num6;
		goto IL_015c;
		IL_015c:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v347 @ rax_v12] (should have been resolved before IL gen)");
		return;
		IL_014d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_015c;
	}

	private void PlayCuttingStroke()
	{
		//IL_001f: Expected I, but got Obj
		//IL_0058: Expected Obj, but got I
		//IL_0061: Expected Obj, but got I4
		//IL_011c: Expected Obj, but got I
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_00f3: Expected VT, but got Obj
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		ICameraService cameraService = this.cameraService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0098;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ r9_v6+v186 @ rax_v16*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0098;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ r9_v6+8+v243 @ rcx_v16*8]");
		object obj6 = (nint)0 + (nint)10;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a7;
		IL_0098:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a7;
		IL_00a7:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v240 @ rax_v6] (should have been resolved before IL gen)");
		if (cuttingStrokeSound != SoundId.None)
		{
			Transform transform2 = base.transform;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014FA0");
			object obj10 = default;
			cuttingPlayback = (SoundHandle)obj10;
		}
	}

	private void PlaySwipeBite()
	{
		//IL_001f: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I4
		//IL_00d4: Expected Obj, but got I
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		ICameraService cameraService = this.cameraService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0097;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ r8_v8+v162 @ rax_v13*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0097;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ r8_v8+8+v217 @ rcx_v13*8]");
		object obj6 = (nint)0 + (nint)10;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0152;
		IL_0097:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0152;
		IL_0152:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v225 @ rax_v6] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private unsafe void FollowScrapeLevel()
	{
		//IL_00d1: Expected F4, but got I4
		//IL_0035: Invalid comparison between F4 and I4
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Ref, but got Unknown
		//IL_00f1: Invalid comparison between F4 and I4
		//IL_0103: Expected F4, but got I4
		//IL_005e: Invalid comparison between F4 and I4
		//IL_013f: Invalid comparison between I4 and F4
		//IL_014e: Expected F4, but got I4
		ScratchTool scratchTool = tool;
		if (scratchTool.IsInContact__BackingField && scratchTool.RemovalRate__BackingField > 0f)
		{
			float deltaTime = Time.deltaTime;
			if (deltaTime > 0f)
			{
				Transform transform = base.transform;
				Vector3 position = transform.position;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014CF0");
			}
		}
		ScratchTool scratchTool2 = tool;
		bool flag = !scratchTool2.IsInContact__BackingField;
		float target = 0f;
		if (!flag)
		{
			float deltaTime2 = Time.deltaTime;
			bool flag2 = !(deltaTime2 > 0f);
			target = 0f;
			if (!flag2)
			{
				ScratchTool scratchTool3 = tool;
				float num = scratchTool3.RemovalRate__BackingField / fullRemovalRate;
				bool flag3 = 0f > num;
				target = 0f;
				if (!flag3)
				{
					bool flag4 = !(1f > num);
					target = 1f;
					if (!flag4)
					{
						target = num;
					}
				}
			}
		}
		float deltaTime3 = Time.deltaTime;
		float maxSpeed = default;
		float deltaTime4 = default;
		float num2 = Mathf.SmoothDamp(scrapeLevel, target, ref *(float*)(this + 108), levelSmoothTime, maxSpeed, deltaTime4);
		scrapeLevel = num2;
	}

	private unsafe void FollowContact()
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected VT, but got Unknown
		//IL_010e: Expected Ref, but got VT
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected VT, but got Unknown
		//IL_0127: Expected Ref, but got VT
		//IL_0137: Expected VT, but got I4
		//IL_0142: Expected VT, but got I4
		//IL_0039: Invalid comparison between I4 and F4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected VT, but got Unknown
		//IL_0064: Expected Ref, but got VT
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected VT, but got Unknown
		//IL_00ba: Expected Ref, but got VT
		//IL_0097: Expected F4, but got Obj
		//IL_00a1: Expected VT, but got Obj
		//IL_00ef: Expected VT, but got Obj
		ScratchTool scratchTool = tool;
		if (scratchTool.IsInContact__BackingField)
		{
			float deltaTime = Time.deltaTime;
			if (0f < deltaTime)
			{
				SoundHandle soundHandle = (SoundHandle)(this + 112);
				if (!((SoundHandle*)soundHandle)->IsActive)
				{
					Transform transform = base.transform;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014FA0");
					object obj = default;
					deltaTime = (float)obj;
					scrapePlayback = (SoundHandle)obj;
				}
				SoundHandle soundHandle2 = (SoundHandle)(this + 128);
				if (!((SoundHandle*)soundHandle2)->IsActive)
				{
					Transform transform2 = base.transform;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014FA0");
					object obj2 = default;
					texturePlayback = (SoundHandle)obj2;
				}
				return;
			}
		}
		SoundHandle soundHandle3 = (SoundHandle)(this + 112);
		((SoundHandle*)soundHandle3)->Stop();
		SoundHandle soundHandle4 = (SoundHandle)(this + 128);
		((SoundHandle*)soundHandle4)->Stop();
		scrapePlayback = (SoundHandle)0;
		texturePlayback = (SoundHandle)0;
		scrapeLevel = 0f;
	}

	private void FollowScratchedTicket()
	{
		ScratchTool scratchTool = tool;
		if (scratchTool.surface != null)
		{
			ScratchTool scratchTool2 = tool;
			ParticlesBoxCollision particlesBoxCollision = glintsCollision;
			BoxCollider ticketCollider = scratchTool2.surface.TicketCollider;
			particlesBoxCollision.box = ticketCollider;
		}
	}

	private unsafe void ApplyScrapeLevel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected VT, but got Unknown
		//IL_001a: Expected Ref, but got VT
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected VT, but got Unknown
		//IL_0045: Expected Ref, but got VT
		SoundHandle soundHandle = (SoundHandle)(this + 112);
		((SoundHandle*)soundHandle)->SetVolumeScale(scrapeLevel);
		SoundHandle soundHandle2 = (SoundHandle)(this + 128);
		float volumeScale = scrapeLevel * scrapeLevel;
		((SoundHandle*)soundHandle2)->SetVolumeScale(volumeScale);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		ScratchTool scratchTool = tool;
		ParticleSystem.EmissionModule emissionModule = default;
		if (scratchTool.IsInContact__BackingField)
		{
			float rateOverTimeMultiplier = scrapeLevel * glintsPerSecond;
			emissionModule.rateOverTimeMultiplier = rateOverTimeMultiplier;
		}
		else
		{
			emissionModule.rateOverTimeMultiplier = 0f;
		}
	}

	private unsafe void StopScrapeSound()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected VT, but got Unknown
		//IL_0019: Expected Ref, but got VT
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected VT, but got Unknown
		//IL_0032: Expected Ref, but got VT
		//IL_0042: Expected VT, but got I4
		//IL_004d: Expected VT, but got I4
		SoundHandle soundHandle = (SoundHandle)(this + 112);
		((SoundHandle*)soundHandle)->Stop();
		SoundHandle soundHandle2 = (SoundHandle)(this + 128);
		((SoundHandle*)soundHandle2)->Stop();
		scrapePlayback = (SoundHandle)0;
		texturePlayback = (SoundHandle)0;
		scrapeLevel = 0f;
	}
}
