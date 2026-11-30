using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GameScripts.Utilities.Common;

public class DebugTimeStopper : MonoBehaviour
{
	private void Update()
	{
		//IL_0100: Expected I, but got Obj
		//IL_0110: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_013d: Expected Obj, but got I
		//IL_0067: Expected I, but got Obj
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_0152: Expected Obj, but got I
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_0187: Invalid comparison between F4 and I
		//IL_01b0: Invalid comparison between F4 and Obj
		//IL_00de: Expected F4, but got I
		//IL_00ec: Expected F4, but got I4
		nint num = (nint)typeof(Keyboard);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v25 @ rdx_v1 (Il2CppClass<UnityEngine.InputSystem.Keyboard>)+98]");
		object obj = 0;
		if (obj == null)
		{
			return;
		}
		nint num2 = (nint)typeof(Keyboard);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rdx_v3 (Il2CppClass<UnityEngine.InputSystem.Keyboard>)+98]");
		object obj2 = 0;
		KeyControl tKey = ((Keyboard)obj2).tKey;
		if (tKey.wasPressedThisFrame)
		{
			float timeScale = Time.timeScale;
			nint num3 = (nint)typeof(Mathf);
			float num4 = 1f - timeScale;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj3 = timeScale & 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj4 = 1f & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				obj3 = obj4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rax_v10 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj6 = num4 & 0;
			float num5 = (float)obj3 * 1E-06f;
			float num6 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v8+4]");
			if (num6 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rcx_v8+4]");
				num5 = 0f;
			}
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			float timeScale2 = 1f;
			if (!flag)
			{
				timeScale2 = 0f;
			}
			Time.timeScale = timeScale2;
		}
	}

	public void ToggleTime()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_00b1: Expected Obj, but got I
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00e6: Invalid comparison between F4 and I
		//IL_010f: Invalid comparison between F4 and Obj
		//IL_008e: Expected F4, but got I
		//IL_009c: Expected F4, but got I4
		float timeScale = Time.timeScale;
		nint num = (nint)typeof(Mathf);
		float num2 = 1f - timeScale;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj = timeScale & 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj2 = 1f & 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
		{
			obj = obj2;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v4 @ rax_v1 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj4 = num2 & 0;
		float num3 = (float)obj * 1E-06f;
		float num4 = num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ rcx_v2+4]");
		if (num4 < 0f)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v23 @ rcx_v2+4]");
			num3 = 0f;
		}
		bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
		float timeScale2 = 1f;
		if (!flag)
		{
			timeScale2 = 0f;
		}
		Time.timeScale = timeScale2;
	}
}
