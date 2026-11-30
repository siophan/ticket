using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Configs;
using GameScripts.Services.CameraService;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers;

public class VirtualJoystick
{
	private readonly PointerTracker pointer;

	private readonly InputConfig config;

	private readonly ICameraService cameraService;

	private Vector3 startCamLocalPosition;

	private Vector3 dragLocalCamDirection;

	private Vector3 targetDragLocalCamDirection;

	public VirtualJoystick(PointerTracker pointer, InputConfig config, ICameraService cameraService)
	{
		this.pointer = pointer;
		this.config = config;
		this.cameraService = cameraService;
	}

	public unsafe void Update()
	{
		//IL_0324: Expected VT, but got Ref
		//IL_0337: Expected VT, but got F4
		//IL_034e: Expected Obj, but got F4
		//IL_014b: Expected VT, but got Ref
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0167: Expected Obj, but got VT
		//IL_0361: Invalid comparison between I4 and F4
		//IL_00e7: Expected I, but got Obj
		//IL_00f7: Expected Obj, but got I
		//IL_03dc: Invalid comparison between I4 and F4
		//IL_03eb: Expected F4, but got I4
		//IL_01fc: Invalid comparison between VT and F4
		//IL_0574: Expected Obj, but got I
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		//IL_0231: Invalid comparison between VT and F4
		//IL_0278: Expected I, but got Obj
		//IL_0288: Expected Obj, but got I
		//IL_0298: Expected Obj, but got I
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected Obj, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected Obj, but got Unknown
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Expected Obj, but got Unknown
		bool flag = cameraService == null;
		VirtualJoystick virtualJoystick = this;
		Vector3 vector2 = default;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			bool flag2 = (object)cameraAgent == null;
			virtualJoystick = null;
			if (!flag2)
			{
				Camera camera = cameraAgent.Camera;
				virtualJoystick = (VirtualJoystick)(object)pointer;
				if (pointer != null)
				{
					if (virtualJoystick.cameraService == null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v12 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+22]");
						if ((nint)0 != 0)
						{
							InputConfig inputConfig = config;
							if ((object)config != null)
							{
								object obj = default;
								Vector3 vector = CameraExtensions.ScreenToCameraLocalPoint(camera, (Vector3)(&obj), inputConfig.JoystickCamZ__BackingField);
								virtualJoystick = (VirtualJoystick)(this + 64);
								object obj2 = vector2 - vector2;
								float num = vector.z;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+30]");
								float num2 = num - 0f;
								targetDragLocalCamDirection = vector2;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
								InputConfig inputConfig2 = config;
								if ((object)config != null)
								{
									if (!inputConfig2.JoystickFixedInitialPosition__BackingField && vector2 > (object)inputConfig2.JoystickRadius__BackingField)
									{
										object obj3 = this + 64;
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
										if (vector2 > (object)1E-05f)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+48]");
											VirtualJoystick virtualJoystick2 = (VirtualJoystick)(0 / vector2);
											virtualJoystick = virtualJoystick2;
										}
										else
										{
											nint num3 = (nint)typeof(Vector3);
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v638 @ rax_v28 (Il2CppClass<UnityEngine.Vector3>)+98]");
											object obj4 = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v639 @ rcx_v21+8]");
											virtualJoystick = (VirtualJoystick)0;
										}
										InputConfig inputConfig3 = config;
										if ((object)config == null)
										{
											goto IL_044d;
										}
										object obj5 = vector2 - inputConfig3.JoystickRadius__BackingField;
										object obj6 = (object)virtualJoystick * obj5;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+30]");
										object obj7 = obj6 + 0;
										startCamLocalPosition = vector2;
									}
									goto IL_0505;
								}
							}
							goto IL_044d;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v12 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+21]");
						if ((nint)0 != 0)
						{
							nint num4 = (nint)typeof(Vector2);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ rax_v29 (Il2CppClass<UnityEngine.Vector2>)+98]");
							virtualJoystick = (VirtualJoystick)0;
							targetDragLocalCamDirection = vector2;
							_ = 0;
						}
					}
					else
					{
						InputConfig inputConfig4 = config;
						if ((object)config == null)
						{
							goto IL_044d;
						}
						object obj8 = default;
						Vector3 vector3 = CameraExtensions.ScreenToCameraLocalPoint(camera, (Vector3)(&obj8), inputConfig4.JoystickCamZ__BackingField);
						startCamLocalPosition = (Vector3)vector3.x;
						_ = vector3.z;
						virtualJoystick = (VirtualJoystick)vector3.z;
					}
					goto IL_0505;
				}
			}
		}
		goto IL_044d;
		IL_044d:
		throw new NullReferenceException();
		IL_0505:
		InputConfig inputConfig5 = config;
		if ((object)config != null)
		{
			if (!(0f < inputConfig5.JoystickSmoothness__BackingField))
			{
				dragLocalCamDirection = targetDragLocalCamDirection;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+48]");
				_ = 0;
				return;
			}
			float deltaTime = Time.deltaTime;
			InputConfig inputConfig6 = config;
			bool flag3 = (object)config == null;
			virtualJoystick = null;
			if (!flag3)
			{
				float num5 = deltaTime * inputConfig6.JoystickSmoothness__BackingField;
				float num6 = num5 * 50f;
				bool flag4 = 0f > num6;
				float num7 = 0f;
				if (!flag4)
				{
					bool flag5 = !(1f > num6);
					num7 = 1f;
					if (!flag5)
					{
						num7 = num6;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+48]");
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+3C]");
				object obj9 = num8 - 0;
				float num9 = (float)obj9 * num7;
				float num10 = num9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rcx_v1 (GameScripts.Services.InputService.Recognizers.VirtualJoystick)+3C]");
				float num11 = num10 + 0f;
				dragLocalCamDirection = vector2;
				return;
			}
		}
		goto IL_044d;
	}

	public Vector2 GetAxis()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_009d: Expected VT, but got Obj
		//IL_007d: Invalid comparison between F4 and Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
		object obj = this + 52;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		InputConfig inputConfig = config;
		if ((object)config != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180596250");
			object obj2 = default;
			if (0 <= (nint)obj2)
			{
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
				{
					goto IL_008f;
				}
			}
			Vector2 result = default;
			return result;
		}
		goto IL_008f;
		IL_008f:
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public void ResetAxis()
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_0028: Expected VT, but got Obj
		//IL_0032: Expected VT, but got Obj
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj = 0;
		targetDragLocalCamDirection = (Vector3)obj;
		dragLocalCamDirection = (Vector3)obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rdx_v1+8]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rdx_v1+8]");
		_ = 0;
	}
}
