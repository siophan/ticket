using Cpp2ILInjected;
using GameScripts.Core.Services;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Common;

public class LookAtCamera : MonoBehaviour
{
	private ICameraService cameraService;

	private void Start()
	{
		//IL_0038: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0016: Expected Obj, but got I
		nint num = (nint)typeof(ServicesProvider);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v5 (Il2CppClass<GameScripts.Core.Services.ServicesProvider>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v6+8]");
		ICameraService service = ((ServicesProvider)0).GetService<ICameraService>();
		cameraService = service;
	}

	private unsafe void Update()
	{
		//IL_0083: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Component component = default;
		Transform transform = component.transform;
		Vector3 position = transform.position;
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		Vector3 forward = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(ref forward, ref upwards);
		Transform transform3 = base.transform;
		float num = default;
		transform3.rotation = (Quaternion)(&num);
	}
}
