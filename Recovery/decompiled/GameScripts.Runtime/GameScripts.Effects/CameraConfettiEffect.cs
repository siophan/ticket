using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Effects;

public class CameraConfettiEffect : MonoBehaviour, IInjectable
{
	private ICameraService cameraService;

	private void Construct(ICameraService cameraService)
	{
		this.cameraService = cameraService;
	}

	private void Start()
	{
		SnapToCamera();
	}

	private unsafe void SnapToCamera()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_014f: Expected Obj, but got I
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_00eb: Expected VT, but got Ref
		//IL_010f: Expected VT, but got Ref
		//IL_012b: Expected VT, but got Ref
		Transform transform = base.transform;
		ICameraService cameraService = this.cameraService;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ r8_v10+v164 @ rax_v19*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ r8_v10+8+v222 @ rcx_v26*8]");
		object obj6 = (nint)0 + (nint)1;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v219 @ rax_v5] (should have been resolved before IL gen)");
		Component component = default;
		Transform parent = component.transform;
		transform.SetParent(parent, worldPositionStays: false);
		Transform transform2 = base.transform;
		object obj10 = default;
		transform2.localPosition = (Vector3)(&obj10);
		Transform transform3 = base.transform;
		transform3.localRotation = (Quaternion)(&obj10);
		Transform transform4 = base.transform;
		transform4.localScale = (Vector3)(&obj10);
	}
}
