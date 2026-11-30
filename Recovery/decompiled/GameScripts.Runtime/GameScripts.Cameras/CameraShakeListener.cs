using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Cameras;

public class CameraShakeListener : CinemachineExtension, IInjectable
{
	private const int GameTimeChannel = 1;

	private const int RealTimeChannel = 2;

	private readonly List<CinemachineImpulseManager.ImpulseEvent> realTimeImpulses;

	private ICameraService cameraService;

	private ISettingsService settingsService;

	private CameraShakesConfig config;

	private CinemachineImpulseListener.ImpulseReaction gameTimeReaction;

	private CinemachineImpulseListener.ImpulseReaction realTimeReaction;

	private void Construct(ICameraService cameraService, ISettingsService settingsService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_0130: Expected Obj, but got I
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.cameraService = cameraService;
		this.settingsService = settingsService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v8+v112 @ rcx_v17*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v8+8+v165 @ rdx_v15*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rsi_v3 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v166 @ rax_v7+8]");
		CameraShakesConfig cameraShakesConfig = ((IConfigsProvider)0).GetConfig<CameraShakesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v181 @ rax_v8 (GameScripts.Cameras.CameraShakesConfig)+8] (should have been resolved before IL gen)");
		CameraShakesConfig cameraShakesConfig2 = default;
		config = cameraShakesConfig2;
		ResetReactions();
		if (isActiveAndEnabled)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	protected override void OnEnable()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void OnDisable()
	{
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			CinemachineImpulseManager instance = CinemachineImpulseManager.Instance;
			instance.Clear();
			List<CinemachineImpulseManager.ImpulseEvent> list = realTimeImpulses;
			int version = list._version + 1;
			list._version = version;
			list._size = 0;
			if (list._size > 0)
			{
				Array.Clear(list._items, 0, list._size);
			}
			ResetReactions();
		}
	}

	private void Update()
	{
		//IL_0059: Expected Obj, but got I4
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0119: Expected Obj, but got I4
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float deltaTime = Time.deltaTime;
		List<CinemachineImpulseManager.ImpulseEvent> list = realTimeImpulses;
		float num = unscaledDeltaTime - deltaTime;
		bool flag = (nint)realTimeImpulses < 0;
		object obj = list._size - 1;
		if (flag)
		{
			return;
		}
		CinemachineImpulseManager.ImpulseEvent impulseEvent = default;
		object obj2;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v4+10]");
			float num2 = 0f - num;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			bool expired = impulseEvent.Expired;
			bool flag2 = (expired ? 1 : 0) < (false ? 1 : 0);
			if (expired)
			{
				flag2 = (nint)realTimeImpulses < 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			}
			obj--;
			obj2 = !flag2;
		}
		while (obj2 != null);
	}

	public unsafe void Play(CameraShakesConfig.ShakeConfig shake, Vector3 position)
	{
		//IL_0023: Expected VT, but got Ref
		//IL_0023: Expected VT, but got Ref
		object obj = default;
		object obj2 = default;
		CinemachineImpulseManager.ImpulseEvent impulseEvent = shake.Impulse__BackingField.CreateAndReturnEvent((Vector3)(&obj), (Vector3)(&obj2));
		if (impulseEvent == null)
		{
			return;
		}
		bool flag = !shake.IgnoreTimeScale__BackingField;
		bool flag2 = !flag;
		int channel = (flag2 ? 1 : 0) + 1;
		impulseEvent.Channel = channel;
		if (shake.IgnoreTimeScale__BackingField)
		{
			List<System.__Canon> list = (List<System.__Canon>)(object)realTimeImpulses;
			int version = list._version + 1;
			list._version = version;
			System.__Canon[] items = list._items;
			if (list._size >= items.Length)
			{
				list.AddWithResize((System.__Canon)(object)impulseEvent);
				return;
			}
			int size = list._size + 1;
			list._size = size;
			int num = default;
			items[num] = (System.__Canon)(object)impulseEvent;
		}
	}

	protected unsafe override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		//IL_0008: Expected VT, but got Ref
		//IL_006a: Expected Obj, but got Ref
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Expected Obj, but got Unknown
		//IL_067b: Expected Obj, but got I4
		//IL_008a: Expected Obj, but got VT
		//IL_0093: Expected VT, but got Ref
		//IL_00c5: Expected VT, but got Ref
		//IL_00e8: Expected VT, but got Ref
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected VT, but got Unknown
		//IL_012c: Expected VT, but got Ref
		//IL_012c: Expected Ref, but got VT
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected VT, but got Unknown
		//IL_0170: Expected VT, but got Ref
		//IL_0170: Expected Ref, but got VT
		//IL_0187: Expected I, but got Obj
		//IL_0197: Expected Obj, but got I
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected Obj, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected Obj, but got Unknown
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected Obj, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected Obj, but got Unknown
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected Obj, but got Unknown
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected Obj, but got Unknown
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected Obj, but got Unknown
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Expected Obj, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected Obj, but got Unknown
		//IL_0697: Expected VT, but got Ref
		//IL_06b1: Expected VT, but got Ref
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Expected Obj, but got Unknown
		//IL_054c: Expected I, but got Obj
		//IL_055c: Expected Obj, but got I
		object obj = default;
		CameraState cameraState = (CameraState)(&obj);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		if (stage != CinemachineCore.Stage.Noise)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)+1C0]");
		if ((nint)0 > (nint)0)
		{
			return;
		}
		bool isPlaying = Application.isPlaying;
		bool flag = !isPlaying;
		if (!flag)
		{
			ref CameraState reference = ref state;
			CameraShakeListener cameraShakeListener = (CameraShakeListener)(&obj);
			ref CameraState reference2 = default;
			reference = ref reference2;
			cameraShakeListener = this;
			object obj2;
			do
			{
				cameraShakeListener = (CameraShakeListener)(cameraShakeListener + 128);
				reference = ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 128);
				_ = reference;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v7 (Unity.Cinemachine.CameraState&)+10]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v7 (Unity.Cinemachine.CameraState&)-60]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v7 (Unity.Cinemachine.CameraState&)-50]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v7 (Unity.Cinemachine.CameraState&)-40]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v7 (Unity.Cinemachine.CameraState&)-30]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v7 (Unity.Cinemachine.CameraState&)-20]");
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rax_v7 (Unity.Cinemachine.CameraState&)-10]");
				_ = 0;
				obj2 = !flag;
			}
			while (obj2 != null);
			cameraShakeListener = (CameraShakeListener)reference;
			Vector3 correctedPosition = CameraStateExtensions.GetCorrectedPosition((CameraState)(&obj));
			CinemachineImpulseManager instance = CinemachineImpulseManager.Instance;
			float num = default;
			ref Vector3 reference3 = default;
			ref Quaternion rot = default;
			bool impulseAt = instance.GetImpulseAt((Vector3)(&num), distance2D: false, 1, out reference3, out rot);
			bool impulseAt2 = instance.GetImpulseAt((Vector3)(&num), distance2D: false, 2, out reference3, out rot);
			float deltaTime2 = Time.deltaTime;
			CinemachineImpulseListener.ImpulseReaction impulseReaction = (CinemachineImpulseListener.ImpulseReaction)(this + 80);
			bool reaction = ((CinemachineImpulseListener.ImpulseReaction*)impulseReaction)->GetReaction(deltaTime2, (Vector3)(&num), out System.Runtime.CompilerServices.Unsafe.As<object, Vector3>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 112)), out System.Runtime.CompilerServices.Unsafe.As<Vector3, Quaternion>(ref reference3));
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			CinemachineImpulseListener.ImpulseReaction impulseReaction2 = (CinemachineImpulseListener.ImpulseReaction)(this + 128);
			bool reaction2 = ((CinemachineImpulseListener.ImpulseReaction*)impulseReaction2)->GetReaction(unscaledDeltaTime, (Vector3)(&num), out System.Runtime.CompilerServices.Unsafe.As<object, Vector3>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 96)), out System.Runtime.CompilerServices.Unsafe.As<Vector3, Quaternion>(ref reference3));
			nint num2 = (nint)typeof(Quaternion);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v574 @ rax_v26 (Il2CppClass<UnityEngine.Quaternion>)+98]");
			object obj3 = 0;
			CameraShakesConfig cameraShakesConfig = config;
			Quaternion b = default;
			Quaternion quaternion = Quaternion.Internal_SlerpUnclamped(ref System.Runtime.CompilerServices.Unsafe.As<object, Quaternion>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 32)), ref b, cameraShakesConfig.Gain__BackingField);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-30]");
			object obj5 = default;
			object obj4 = obj5 * 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-24]");
			object obj6 = obj5 * 0;
			float num3 = quaternion.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-24]");
			float num4 = num3 * 0f;
			float num5 = num4 + (float)obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-30]");
			object obj7 = obj5 * 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-24]");
			object obj8 = obj5 * 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-28]");
			object obj9 = obj5 * 0;
			float num6 = num5 + (float)obj9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-2C]");
			object obj10 = obj5 * 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-28]");
			object obj11 = obj5 * 0;
			float num7 = num6 - (float)obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-2C]");
			object obj12 = obj5 * 0;
			object obj13 = obj6 + obj12;
			float num8 = quaternion.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-28]");
			float num9 = num8 * 0f;
			object obj14 = obj13 + obj7;
			float num10 = quaternion.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-2C]");
			float num11 = num10 * 0f;
			float num12 = quaternion.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-30]");
			float num13 = num12 * 0f;
			float num14 = (float)obj14 - num9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-28]");
			object obj15 = obj5 * 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-24]");
			object obj16 = obj5 * 0;
			object obj17 = obj8 + obj15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-2C]");
			object obj18 = obj5 * 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-30]");
			object obj19 = obj5 * 0;
			float num15 = (float)obj16 - num13;
			float num16 = (float)obj17 + num11;
			float num17 = num15 - (float)obj18;
			float num18 = num16 - (float)obj19;
			float num19 = num17 - (float)obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-7C]");
			float num20 = 0f * num19;
			float num21 = num14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-74]");
			float num22 = num21 * 0f;
			float num23 = num22 + num20;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-80]");
			float num24 = 0f * num18;
			float num25 = num7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-78]");
			float num26 = num25 * 0f;
			float num27 = num23 + num24;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-78]");
			float num28 = 0f * num19;
			float num29 = num27 - num26;
			float num30 = num7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-7C]");
			float num31 = num30 * 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-74]");
			float num32 = 0f * num18;
			float num33 = num28 + num32;
			float num34 = num14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v8 @ rbp_v1 (Unity.Cinemachine.CameraState)-80]");
			float num35 = num34 * 0f;
			float num36 = num33 + num31;
			float num37 = num36 - num35;
			Vector3 offset = default;
			LimitShake(ref offset, ref b);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj20 = default;
			if (obj20 != null)
			{
				nint num38 = (nint)typeof(Quaternion);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v756 @ rax_v35 (Il2CppClass<UnityEngine.Quaternion>)+98]");
				object obj21 = 0;
				CameraShakesConfig cameraShakesConfig2 = config;
				Quaternion quaternion2 = Quaternion.Internal_SlerpUnclamped(ref System.Runtime.CompilerServices.Unsafe.As<object, Quaternion>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 32)), ref b, cameraShakesConfig2.ReducedStrength__BackingField);
			}
			Quaternion quaternion3 = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj, 16));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [state @ r9 (Unity.Cinemachine.CameraState&)+7C]");
			_ = 0;
			Vector3 vector = quaternion3 * (Vector3)(&offset);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [state @ r9 (Unity.Cinemachine.CameraState&)+A8]");
			object obj22 = 0 + vector.z;
		}
	}

	private void KeepRealTimeImpulsesOnRealTime()
	{
		//IL_0059: Expected Obj, but got I4
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0119: Expected Obj, but got I4
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float deltaTime = Time.deltaTime;
		List<CinemachineImpulseManager.ImpulseEvent> list = realTimeImpulses;
		float num = unscaledDeltaTime - deltaTime;
		bool flag = (nint)realTimeImpulses < 0;
		object obj = list._size - 1;
		if (flag)
		{
			return;
		}
		CinemachineImpulseManager.ImpulseEvent impulseEvent = default;
		object obj2;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v4+10]");
			float num2 = 0f - num;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			bool expired = impulseEvent.Expired;
			bool flag2 = (expired ? 1 : 0) < (false ? 1 : 0);
			if (expired)
			{
				flag2 = (nint)realTimeImpulses < 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			}
			obj--;
			obj2 = !flag2;
		}
		while (obj2 != null);
	}

	private unsafe void LimitShake(ref Vector3 offset, ref Quaternion turn)
	{
		//IL_0038: Expected F8, but got I
		//IL_01bd: Expected Obj, but got VT
		//IL_0234: Expected I, but got Obj
		//IL_028d: Expected I, but got Obj
		//IL_029d: Expected Obj, but got I
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Expected Obj, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Expected Obj, but got Unknown
		//IL_024b: Invalid comparison between Obj and F4
		//IL_0050: Expected I, but got Obj
		//IL_00fe: Expected Obj, but got I
		//IL_010c: Expected F4, but got I4
		//IL_00e9: Expected I, but got Obj
		//IL_0097: Expected F8, but got I4
		//IL_01a1: Expected Ref, but got F4
		CameraShakesConfig cameraShakesConfig = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [offset @ rdx (UnityEngine.Vector3&)+8]");
		double num = 0.0;
		object obj = offset * offset;
		object obj3 = default;
		object obj2 = obj3 * obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [offset @ rdx (UnityEngine.Vector3&)+8]");
		double num2 = 0.0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [offset @ rdx (UnityEngine.Vector3&)+8]");
		double num3 = num2 * 0.0;
		object obj4 = obj2 + obj;
		float num4 = cameraShakesConfig.MaxOffset__BackingField * cameraShakesConfig.MaxOffset__BackingField;
		double num5 = (double)obj4 + num3;
		bool flag = !(num5 > (double)num4);
		nint num6 = (nint)this;
		if (!flag)
		{
			nint num7 = (nint)typeof(Math);
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm10\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v6 (Il2CppClass<System.Math>)+DC]");
			double num8;
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm10\"");
				num8 = 0.0;
			}
			else
			{
				num8 = Math.Sqrt(num5);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
			double num9 = num / num8;
			num = num9 * (double)cameraShakesConfig.MaxOffset__BackingField;
			num6 = (nint)typeof(Math);
		}
		object obj5 = default;
		ref Vector3 reference = ref *(Vector3*)obj5;
		nint num10 = (nint)typeof(Quaternion);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rdi_v3 (Il2CppClass<UnityEngine.Quaternion>)+98]");
		object obj6 = 0;
		object obj7 = obj5 * obj5;
		object obj8 = turn * obj6;
		object obj9 = obj7 + obj8;
		object obj10 = obj5 * obj5;
		object obj11 = obj5 * obj5;
		object obj12 = obj9 + obj10;
		object obj13 = obj12 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj14 = obj13 & 0;
		object obj15 = obj14;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B80]");
		if ((nint)obj15 > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B80]");
			obj14 = 0;
		}
		float num11;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.999999f))
		{
			num11 = 0f;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C06B0");
			object obj16 = obj14 + obj14;
			num11 = (float)obj16 * 57.29578f;
		}
		CameraShakesConfig cameraShakesConfig2 = config;
		if (num11 > cameraShakesConfig2.MaxAngle__BackingField)
		{
			CameraShakesConfig cameraShakesConfig3 = config;
			float t = cameraShakesConfig3.MaxAngle__BackingField / num11;
			Quaternion a = default;
			Quaternion b = default;
			ref Quaternion reference2 = ref *(Quaternion*)Quaternion.Internal_SlerpUnclamped(ref a, ref b, t).x;
		}
	}

	private unsafe void WeakenShakeIfReduced(ref Vector3 offset, ref Quaternion turn)
	{
		//IL_009b: Expected Ref, but got F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			CameraShakesConfig cameraShakesConfig = config;
			float num = cameraShakesConfig.ReducedStrength__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [offset @ rdx (UnityEngine.Vector3&)+8]");
			float num2 = num * 0f;
			object obj2 = default;
			ref Vector3 reference = ref *(Vector3*)obj2;
			CameraShakesConfig cameraShakesConfig2 = config;
			Quaternion a = default;
			Quaternion b = default;
			ref Quaternion reference2 = ref *(Quaternion*)Quaternion.Internal_SlerpUnclamped(ref a, ref b, cameraShakesConfig2.ReducedStrength__BackingField).x;
		}
	}

	private void ResetReactions()
	{
		CameraShakesConfig cameraShakesConfig = config;
		gameTimeReaction = cameraShakesConfig.Reaction__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (GameScripts.Cameras.CameraShakesConfig)+38]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v1 (GameScripts.Cameras.CameraShakesConfig)+48]");
		_ = 0;
		CameraShakesConfig cameraShakesConfig2 = config;
		realTimeReaction = cameraShakesConfig2.Reaction__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rax_v5 (GameScripts.Cameras.CameraShakesConfig)+38]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rax_v5 (GameScripts.Cameras.CameraShakesConfig)+48]");
		_ = 0;
	}

	public CameraShakeListener()
	{
		List<CinemachineImpulseManager.ImpulseEvent> list = new List<CinemachineImpulseManager.ImpulseEvent>();
		realTimeImpulses = list;
		base._002Ector();
	}
}
