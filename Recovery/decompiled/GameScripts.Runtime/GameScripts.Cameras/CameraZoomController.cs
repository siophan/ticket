using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using UnityEngine;

namespace GameScripts.Cameras;

public class CameraZoomController : MonoBehaviour, IInjectable
{
	private IInputService inputService;

	private ICameraService cameraService;

	private InputConfig config;

	private void Construct(IInputService inputService, ICameraService cameraService, IConfigsProvider configsProvider)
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
		this.inputService = inputService;
		this.cameraService = cameraService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+v71 @ rax_v13*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+8+v127 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rax_v5+8]");
		InputConfig inputConfig = ((IConfigsProvider)0).GetConfig<InputConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v144 @ rax_v6 (GameScripts.Configs.InputConfig)+8] (should have been resolved before IL gen)");
		InputConfig inputConfig2 = default;
		config = inputConfig2;
	}

	private void Update()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00b9: Expected Obj, but got I
		//IL_00d6: Expected Obj, but got I
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_02fc: Expected I, but got Obj
		//IL_031c: Expected Obj, but got I
		//IL_032c: Invalid comparison between F4 and I
		//IL_027a: Expected Obj, but got I
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected Obj, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected Obj, but got Unknown
		//IL_0349: Invalid comparison between F4 and Obj
		//IL_0111: Expected Obj, but got I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0126: Expected F4, but got I
		//IL_0166: Expected Obj, but got I
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		//IL_01fb: Invalid comparison between Obj and VT
		//IL_0243: Expected Obj, but got I
		IInputService inputService = this.inputService;
		nint num = (nint)inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ r8_v10+v215 @ rax_v20*8]");
			if (0 == (nint)typeof(IInputService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ r10_v2 (Il2CppClass<GameScripts.Services.InputService.IInputService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ r8_v10+8+v273 @ rcx_v18*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v270 @ rax_v4] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v5+18]");
		object obj10 = -0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v5+18]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj11 = num2 & 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
		object obj12 = obj10 & 0;
		if ((nint)obj11 <= 0)
		{
			obj11 = 0;
		}
		nint num3 = (nint)typeof(Mathf);
		float num4 = (float)obj11 * 1E-06f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v6 (Il2CppClass<UnityEngine.Mathf>)+98]");
		object obj13 = 0;
		float num5 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v6+4]");
		if (!(num5 > 0f))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v6+4]");
			num4 = 0f;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		UnityEngine.Object obj14 = default;
		if (!(obj14 != null))
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v438 @ rax_v8 (UnityEngine.Object)+38]");
		object obj15 = 0;
		Transform transform = ((Component)obj14).transform;
		Vector3 forward = transform.forward;
		InputConfig inputConfig = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v5+18]");
		object obj17 = default;
		object obj16 = obj17 * 0;
		float num6 = forward.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v5+18]");
		float num7 = num6 * 0f;
		object obj19 = default;
		object obj18 = obj16 + obj19;
		float num8 = num7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v11+54]");
		float num9 = num8 + 0f;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) >= System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref inputConfig.ZoomRange__BackingField))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rax_v14 (GameScripts.Configs.InputConfig)+44]");
			if (0 >= (nint)obj18)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v438 @ rax_v8 (UnityEngine.Object)+38]");
				object obj20 = 0;
			}
		}
	}
}
