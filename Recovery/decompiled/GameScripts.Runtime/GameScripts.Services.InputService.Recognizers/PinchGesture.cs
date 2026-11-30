using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Configs;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

namespace GameScripts.Services.InputService.Recognizers;

public class PinchGesture
{
	private readonly InputConfig config;

	private float ScaleDelta__BackingField;

	public float ScaleDelta
	{
		get
		{
			return ScaleDelta__BackingField;
		}
		private set
		{
			ScaleDelta__BackingField = value;
		}
	}

	public PinchGesture(InputConfig config)
	{
		this.config = config;
	}

	public void Update()
	{
		//IL_03aa: Expected I, but got Obj
		//IL_03c4: Expected Obj, but got I
		//IL_03d4: Expected Obj, but got I
		//IL_041d: Expected I, but got Obj
		//IL_042d: Expected Obj, but got I
		//IL_003c: Expected Obj, but got I
		//IL_0057: Expected F4, but got I4
		//IL_0100: Expected I, but got Obj
		//IL_0406: Expected I4, but got F4
		//IL_045a: Expected Obj, but got I
		//IL_0116: Expected Obj, but got I
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_0138: Invalid comparison between Obj and F4
		//IL_00d9: Invalid comparison between F4 and Obj
		//IL_019e: Expected I4, but got F4
		//IL_01b8: Expected Obj, but got I
		//IL_00b8: Expected I4, but got F4
		//IL_01d2: Expected Obj, but got I
		//IL_01ec: Expected Obj, but got I
		//IL_01fd: Expected Obj, but got VT
		//IL_0220: Expected Obj, but got I
		//IL_0231: Expected Obj, but got VT
		//IL_0476: Expected I, but got Obj
		//IL_028b: Expected Obj, but got VT
		//IL_032a: Expected Obj, but got I4
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected Obj, but got Unknown
		//IL_0358: Expected F8, but got I4
		_ = 0;
		_ = 0;
		ScaleDelta__BackingField = 0f;
		nint num = (nint)typeof(Touchscreen);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v8 (Il2CppClass<UnityEngine.InputSystem.Touchscreen>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v9+10]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v9+10]");
		object obj12 = default;
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rcx_v7+1C8]");
			object obj3 = (nint)0 >> 32;
			bool flag = (nint)obj3 <= 0;
			float num2 = 0f;
			if (!flag)
			{
				ReadOnlyArray<TouchControl> readOnlyArray = default;
				object obj4 = default;
				object obj7 = default;
				object obj8 = default;
				object obj24 = default;
				do
				{
					TouchControl touchControl = readOnlyArray.get_Item((int)num2);
					if (touchControl.isInProgress)
					{
						if (obj4 != null)
						{
							TouchControl touchControl2 = readOnlyArray.get_Item((int)num2);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ stack_8_v10+188]");
							Vector2 vector = ((InputControl<Vector2>)0).ReadValue();
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v270 @ stack_18_v6+188]");
							Vector2 vector2 = ((InputControl<Vector2>)0).ReadValue();
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ stack_8_v10+190]");
							Vector2 vector3 = ((InputControl<Vector2>)0).ReadValue();
							object obj5 = vector - vector3;
							object obj6 = obj7 - obj8;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v270 @ stack_18_v6+190]");
							Vector2 vector4 = ((InputControl<Vector2>)0).ReadValue();
							object obj9 = vector2 - vector4;
							object obj10 = obj5 - obj9;
							object obj11 = obj12 - obj8;
							object obj13 = obj6 - obj11;
							nint num3 = (nint)typeof(Math);
							object obj14 = obj10 * obj10;
							object obj15 = obj13 * obj13;
							double d = (double)obj14 + (double)obj15;
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm7\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v639 @ rbx_v9 (Il2CppClass<System.Math>)+DC]");
							if ((nint)0 <= (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm7\"");
							}
							else
							{
								double num4 = Math.Sqrt(d);
							}
							object obj16 = vector - vector2;
							object obj17 = obj7 - obj12;
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm7,xmm0\"");
							object obj18 = obj16 * obj16;
							object obj19 = obj17 * obj17;
							double d2 = (double)obj18 + (double)obj19;
							InputConfig inputConfig = config;
							object obj20 = (object)config ^ (object)config;
							object obj21 = (object)config & obj20;
							bool flag2 = (nint)obj21 < 0;
							bool flag3 = (nint)config < 0;
							bool flag4 = (object)config == null;
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
							bool flag5 = flag3 == flag2;
							object obj22 = !flag4;
							object obj23 = flag5 & obj22;
							double num5;
							if (obj23 == null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
								num5 = 0.0;
							}
							else
							{
								num5 = Math.Sqrt(d2);
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
							double num6 = num5 * (double)inputConfig.ZoomPinchSpeed__BackingField;
							ScaleDelta__BackingField = (float)num6;
							return;
						}
						TouchControl touchControl3 = readOnlyArray.get_Item((int)num2);
					}
					num2++;
				}
				while (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24));
			}
		}
		nint num7 = (nint)typeof(Mouse);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ rdx_v7 (Il2CppClass<UnityEngine.InputSystem.Mouse>)+98]");
		object obj25 = 0;
		if (obj25 != null)
		{
			nint num8 = (nint)typeof(Mouse);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v398 @ rdx_v8 (Il2CppClass<UnityEngine.InputSystem.Mouse>)+98]");
			object obj26 = 0;
			object obj27 = obj26;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v403 @ rcx_v15+1C0]");
			Vector2 vector5 = ((InputControl<Vector2>)0).ReadValue();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj28 = obj12 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj28) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.01f))
			{
				InputConfig inputConfig2 = config;
				float num9 = (float)obj12 * 0.01f;
				float num10 = num9 * inputConfig2.ZoomWheelSpeed__BackingField;
				ScaleDelta__BackingField = num10;
			}
		}
	}

	private unsafe static bool TryGetTwoTouches(out TouchControl first, out TouchControl second)
	{
		//IL_0135: Expected I, but got Obj
		//IL_014f: Expected Obj, but got I
		//IL_015f: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		//IL_0115: Expected I4, but got Obj
		ref TouchControl reference = ref *(TouchControl*)null;
		ref TouchControl reference2 = ref *(TouchControl*)null;
		nint num = (nint)typeof(Touchscreen);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v7 (Il2CppClass<UnityEngine.InputSystem.Touchscreen>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v8+10]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v8+10]");
		if ((nint)0 != 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm0,8\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rcx_v7+1C8]");
			object obj3 = (nint)0 >> 32;
			bool flag = (nint)obj3 <= 0;
			int num2 = 0;
			if (!flag)
			{
				ReadOnlyArray<TouchControl> readOnlyArray = default;
				object obj4 = default;
				do
				{
					TouchControl touchControl = readOnlyArray.get_Item(num2);
					if (touchControl != null)
					{
						if (touchControl.isInProgress)
						{
							if (first != null)
							{
								TouchControl touchControl2 = readOnlyArray.get_Item(num2);
								reference2 = ref *(TouchControl*)touchControl2;
								return true;
							}
							TouchControl touchControl3 = readOnlyArray.get_Item(num2);
							reference = ref *(TouchControl*)touchControl3;
						}
						num2++;
						continue;
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				while (num2 < (nint)obj4);
			}
		}
		return false;
	}
}
