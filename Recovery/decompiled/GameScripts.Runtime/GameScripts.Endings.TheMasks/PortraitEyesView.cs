using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.CameraService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Endings.TheMasks;

public class PortraitEyesView : MonoBehaviour, IInjectable
{
	private ICameraService cameraService;

	private VirtualCamera virtualCamera;

	private PlayerLook look;

	private Quaternion straightOut;

	private float yawLimit;

	private float pitchLimit;

	private float yaw;

	private float pitch;

	private bool IsTaken__BackingField;

	public bool IsTaken
	{
		get
		{
			return IsTaken__BackingField;
		}
		private set
		{
			IsTaken__BackingField = value;
		}
	}

	private VirtualCamera VirtualCamera
	{
		get
		{
			if ((bool)virtualCamera)
			{
				return virtualCamera;
			}
			return virtualCamera = GetComponent<VirtualCamera>();
		}
	}

	private void Construct(ICameraService cameraService)
	{
		this.cameraService = cameraService;
	}

	private void Update()
	{
		if (IsTaken__BackingField)
		{
			TurnByLookInput();
		}
	}

	private void OnDisable()
	{
		GiveBack();
	}

	public unsafe void Take(Transform eyes, PlayerLook look, float yawLimit, float pitchLimit)
	{
		//IL_0020: Expected I, but got Obj
		//IL_0030: Expected Obj, but got I
		//IL_003e: Expected I, but got Obj
		//IL_004e: Expected Obj, but got I
		//IL_006b: Expected Obj, but got I
		//IL_0097: Expected Obj, but got I
		//IL_00bd: Invalid comparison between Obj and F4
		//IL_048a: Expected VT, but got F4
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_019e: Expected VT, but got Ref
		//IL_019e: Expected VT, but got Ref
		//IL_01d1: Expected I, but got Obj
		//IL_0209: Expected Obj, but got I
		//IL_0212: Expected F4, but got I4
		//IL_0279: Expected Obj, but got I
		//IL_0293: Expected VT, but got I
		//IL_03b9: Expected Obj, but got I
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Expected Obj, but got Unknown
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Expected Obj, but got Unknown
		//IL_02f5: Expected I, but got Obj
		//IL_0237: Invalid comparison between F4 and I
		//IL_032d: Expected Obj, but got I
		//IL_0336: Expected F4, but got I4
		//IL_040c: Expected Obj, but got I
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected Obj, but got Unknown
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Expected Obj, but got Unknown
		//IL_035b: Invalid comparison between F4 and I
		this.look = look;
		float num = default;
		this.pitchLimit = num;
		float num2 = default;
		this.yawLimit = num2;
		yaw = 0f;
		Vector3 forward = eyes.forward;
		nint num3 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v246 @ r8_v3 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		nint num4 = (nint)typeof(Mathf);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ rax_v6 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v5+18]");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v5+18]");
		object obj3 = num5 * 0;
		float num7 = default;
		float num6 = num7 * num7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v5+20]");
		nint num8 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v5+20]");
		object obj4 = num8 * 0;
		float num9 = num6 + (float)obj3;
		float num10 = num9 + (float)obj4;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num10))
		{
			object obj5 = default;
			float num11 = num7 * (float)obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v5+18]");
			object obj6 = 0 * forward.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v5+20]");
			float num12 = 0f * forward.z;
			float num13 = num11 + (float)obj6;
			float num14 = num13 + num12;
			float num15 = num14 / num10;
			float num16 = num15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rcx_v5+20]");
			float num17 = num16 * 0f;
			num2 = forward.z - num17;
			float num18 = num7;
		}
		else
		{
			float num18 = forward.x;
		}
		Vector3 forward2 = default;
		Vector3 upwards = default;
		straightOut = (Quaternion)Quaternion.Internal_LookRotation(ref forward2, ref upwards).x;
		Transform transform = base.transform;
		Vector3 position = eyes.position;
		float num19 = default;
		transform.SetPositionAndRotation((Vector3)(&num19), (Quaternion)(&upwards));
		VirtualCamera virtualCamera = VirtualCamera;
		ICameraService cameraService = this.cameraService;
		CinemachineCamera cinemachineCamera = virtualCamera.cinemachineCamera;
		nint num20 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_024b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj7 = 0;
		float num21 = 0f;
		while (true)
		{
			float num22 = num21 + num21;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ r8_v16+v420 @ rax_v36 (System.Single)*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			num21++;
			float num23 = num21;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if (num23 < 0f)
			{
				continue;
			}
			goto IL_024b;
		}
		float num24 = num21 + num21;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v417 @ r8_v16+8+v478 @ rcx_v27 (System.Single)*8]");
		object obj8 = (nint)0 + (nint)6;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + num20;
		goto IL_025a;
		IL_036f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_037e;
		IL_037e:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v566 @ rax_v19] (should have been resolved before IL gen)");
		IsTaken__BackingField = true;
		return;
		IL_025a:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v475 @ rax_v15] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v16+28]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v17+B8]");
		cinemachineCamera.Lens = (LensSettings)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v17+C8]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v17+D8]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v17+E8]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v17+F8]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v17+108]");
		_ = 0;
		ICameraService cameraService2 = this.cameraService;
		VirtualCamera virtualCamera2 = VirtualCamera;
		nint num25 = (nint)cameraService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v496 @ r9_v7 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_036f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v496 @ r9_v7 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj13 = 0;
		float num26 = 0f;
		while (true)
		{
			float num27 = num26 + num26;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ r8_v13+v513 @ rax_v25 (System.Single)*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			num26++;
			float num28 = num26;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v496 @ r9_v7 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if (num28 < 0f)
			{
				continue;
			}
			goto IL_036f;
		}
		float num29 = num26 + num26;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v510 @ r8_v13+8+v569 @ rcx_v22 (System.Single)*8]");
		object obj14 = (nint)0 + (nint)3;
		object obj15 = obj14 + 19;
		object obj16 = obj15 << 4;
		object obj17 = obj16 + num25;
		goto IL_037e;
		IL_024b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_025a;
	}

	public void GiveBack()
	{
		//IL_0027: Expected I, but got Obj
		//IL_00c6: Expected Obj, but got I
		//IL_005f: Expected Obj, but got I
		//IL_0068: Expected Obj, but got I4
		//IL_00f4: Expected Obj, but got I
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		if (!IsTaken__BackingField)
		{
			return;
		}
		IsTaken__BackingField = false;
		ICameraService cameraService = this.cameraService;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_009f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ r8_v5+v104 @ rax_v8*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_009f;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ r8_v5+8+v161 @ rcx_v9*8]");
		object obj6 = (nint)0 + (nint)4;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00ae;
		IL_00ae:
		object obj10 = obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rax_v3+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v70 @ r9_v2 (should have been resolved before IL gen)");
		return;
		IL_009f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00ae;
	}

	private unsafe void TurnByLookInput()
	{
		//IL_00fc: Expected VT, but got Ref
		Vector2 lookDelta = look.LookDelta;
		float num = yawLimit ^ -0f;
		float num2 = (float)lookDelta + yaw;
		if (!(num > num2))
		{
			num = yawLimit;
			if (!(num2 > yawLimit))
			{
				num = num2;
			}
		}
		yaw = num;
		float num3 = pitchLimit ^ -0f;
		object obj = default;
		float num4 = pitch - (float)obj;
		if (!(num3 > num4))
		{
			num3 = pitchLimit;
			if (!(num4 > pitchLimit))
			{
				num3 = num4;
			}
		}
		pitch = num3;
		Transform transform = base.transform;
		Vector3 axis = default;
		Quaternion quaternion = Quaternion.Internal_AngleAxis(yaw, ref axis);
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(ref axis);
		float num5 = default;
		transform.rotation = (Quaternion)(&num5);
	}
}
