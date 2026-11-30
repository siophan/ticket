using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Configs;
using GameScripts.Services.CameraService;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

namespace GameScripts.Services.InputService.Recognizers;

public class DragGesture
{
	private readonly PointerTracker pointer;

	private readonly InputConfig config;

	private readonly ICameraService cameraService;

	private Vector3 lastPosition;

	private Vector3 Axis__BackingField;

	public unsafe Vector3 Axis
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			//IL_0024: Expected F4, but got I
			//IL_001f: Expected native int or pointer, but got VT
			Vector3 vector = default;
			((Vector3*)(nint)vector)->x = (float)Axis__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Services.InputService.Recognizers.DragGesture)+3C]");
			((Vector3*)(nint)vector)->z = 0f;
			return vector;
		}
		private set
		{
			//IL_000f: Expected VT, but got F4
			Axis__BackingField = (Vector3)value.x;
			_ = value.z;
		}
	}

	public DragGesture(PointerTracker pointer, InputConfig config, ICameraService cameraService)
	{
		this.pointer = pointer;
		this.config = config;
		this.cameraService = cameraService;
	}

	public unsafe void Update()
	{
		//IL_05c2: Expected I, but got Obj
		//IL_04b3: Expected Obj, but got I
		//IL_04c3: Expected Obj, but got I
		//IL_04e3: Expected VT, but got I4
		//IL_0015: Expected VT, but got I
		//IL_0035: Expected Obj, but got I
		//IL_0050: Expected Obj, but got I4
		//IL_0062: Expected Obj, but got I4
		//IL_041a: Expected I, but got Obj
		//IL_042a: Expected Obj, but got I
		//IL_0434: Expected VT, but got Obj
		//IL_044f: Expected I, but got Obj
		//IL_045f: Expected Obj, but got I
		//IL_0469: Expected VT, but got Obj
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_016c: Expected VT, but got Ref
		//IL_017f: Expected VT, but got F4
		//IL_01dd: Expected VT, but got Ref
		//IL_01ef: Expected I, but got Obj
		//IL_01ff: Expected Obj, but got I
		//IL_021c: Expected Obj, but got I
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0238: Expected Obj, but got VT
		//IL_0282: Invalid comparison between F4 and Obj
		//IL_048a: Expected VT, but got F4
		//IL_02b9: Expected Obj, but got VT
		//IL_0388: Invalid comparison between I4 and F4
		//IL_0397: Expected F4, but got I4
		//IL_056f: Expected VT, but got F4
		nint num = (nint)typeof(Touchscreen);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v6 (Il2CppClass<UnityEngine.InputSystem.Touchscreen>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v7+10]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v7+10]");
		bool flag = (nint)0 == 0;
		ReadOnlyArray<TouchControl> readOnlyArray = (ReadOnlyArray<TouchControl>)0;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rcx_v6+1C8]");
			readOnlyArray = (ReadOnlyArray<TouchControl>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ rcx_v6+1C8]");
			object obj3 = (nint)0 >> 32;
			bool flag2 = (nint)obj3 <= 0;
			object obj4 = 0;
			int num2 = 0;
			object obj5 = 0;
			if (!flag2)
			{
				ReadOnlyArray<TouchControl> readOnlyArray2 = default;
				bool flag3;
				object obj7 = default;
				do
				{
					TouchControl touchControl = readOnlyArray2.get_Item(num2);
					bool isInProgress = touchControl.isInProgress;
					object obj6 = obj5 + 1;
					if (!isInProgress)
					{
						obj6 = obj5;
					}
					num2++;
					flag3 = num2 < (nint)obj7;
					obj4 = obj6;
					obj5 = obj6;
				}
				while (flag3);
			}
			if ((nint)obj4 >= 2)
			{
				goto IL_040c;
			}
		}
		PointerTracker pointerTracker = pointer;
		if (pointerTracker.PressStartedOverUI__BackingField)
		{
			goto IL_040c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		CameraAgent cameraAgent = default;
		Camera camera = cameraAgent.Camera;
		PointerTracker pointerTracker2 = pointer;
		Vector3 vector2 = default;
		Vector3 vector3 = default;
		if (pointerTracker2.PointerDown__BackingField)
		{
			InputConfig inputConfig = config;
			Vector3 vector = CameraExtensions.ScreenToCameraLocalPoint(camera, (Vector3)(&vector2), inputConfig.DragCamZ__BackingField);
			lastPosition = (Vector3)vector.x;
			_ = vector.z;
			vector2 = vector3;
		}
		PointerTracker pointerTracker3 = pointer;
		if (pointerTracker3.IsPressed__BackingField)
		{
			InputConfig inputConfig2 = config;
			Vector3 vector4 = CameraExtensions.ScreenToCameraLocalPoint(camera, (Vector3)(&vector2), inputConfig2.DragCamZ__BackingField);
			nint num3 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ rcx_v21 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.DragGesture)+30]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v311 @ rdx_v11+8]");
			object obj9 = num4 - 0;
			object obj10 = lastPosition - obj8;
			object obj11 = vector3 - vector3;
			object obj12 = obj9 * obj9;
			object obj13 = obj10 * obj10;
			object obj14 = obj11 * obj11;
			object obj15 = obj13 + obj14;
			object obj16 = obj15 + obj12;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)9.9999994E-11f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16))
			{
				float num5 = vector4.x - (float)lastPosition;
				object obj17 = vector3 - vector3;
				float num6 = vector4.z;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.DragGesture)+30]");
				float num7 = num6 - 0f;
				float num8 = num5 * num5;
				object obj18 = obj17 * obj17;
				float num9 = num7 * num7;
				float num10 = (float)obj18 + num8;
				float num11 = num10 + num9;
				if (!(num11 > 1f))
				{
					InputConfig inputConfig3 = config;
					float num12 = vector4.z;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.DragGesture)+30]");
					float num13 = num12 - 0f;
					float num14 = num13 * inputConfig3.DragSpeed__BackingField;
					bool flag4 = 0f > inputConfig3.DragSmoothness__BackingField;
					float num15 = 0f;
					if (!flag4)
					{
						num15 = ((!(inputConfig3.DragSmoothness__BackingField > 1f)) ? inputConfig3.DragSmoothness__BackingField : 1f);
					}
					float num16 = num14;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.DragGesture)+3C]");
					float num17 = num16 - 0f;
					lastPosition = (Vector3)vector4.x;
					_ = vector4.z;
					float num18 = num17 * num15;
					float num19 = num18;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.DragGesture)+3C]");
					float num20 = num19 + 0f;
					Axis__BackingField = vector3;
					goto IL_053a;
				}
			}
			lastPosition = (Vector3)vector4.x;
			_ = vector4.z;
			return;
		}
		goto IL_053a;
		IL_053a:
		PointerTracker pointerTracker4 = pointer;
		if (pointerTracker4.PointerUp__BackingField)
		{
			goto IL_040c;
		}
		return;
		IL_040c:
		nint num21 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ rax_v12 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj19 = 0;
		Axis__BackingField = (Vector3)obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v471 @ rcx_v10+8]");
		_ = 0;
		nint num22 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v474 @ rax_v14 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj20 = 0;
		lastPosition = (Vector3)obj20;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ rcx_v11+8]");
		_ = 0;
	}

	private static int ActiveTouchCount()
	{
		//IL_00bd: Expected I, but got Obj
		//IL_0116: Expected Obj, but got I
		//IL_0126: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		//IL_00af: Expected I4, but got Obj
		nint num = (nint)typeof(Touchscreen);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rax_v5 (Il2CppClass<UnityEngine.InputSystem.Touchscreen>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v6+10]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v6+10]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rcx_v5+1C8]");
			object obj3 = (nint)0 >> 32;
			bool flag = (nint)obj3 <= 0;
			int result = 0;
			int num2 = 0;
			int num3 = 0;
			if (!flag)
			{
				ReadOnlyArray<TouchControl> readOnlyArray = default;
				bool flag2;
				object obj4 = default;
				do
				{
					TouchControl touchControl = readOnlyArray.get_Item(num2);
					if (touchControl != null)
					{
						bool isInProgress = touchControl.isInProgress;
						int num4 = num3 + 1;
						if (!isInProgress)
						{
							num4 = num3;
						}
						num2++;
						flag2 = num2 < (nint)obj4;
						result = num4;
						num3 = num4;
						continue;
					}
					NullReferenceException ex = new NullReferenceException();
					return (int)ex;
				}
				while (flag2);
			}
			return result;
		}
		return 0;
	}
}
