using Cpp2ILInjected;
using GameScripts.Core.Services;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Common;

public class LookAwayFromCamera : MonoBehaviour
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
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Ref, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Ref, but got Unknown
		//IL_00e0: Expected I, but got Obj
		//IL_00f0: Expected Obj, but got I
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Ref, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected VT, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Ref, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected VT, but got Unknown
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Object obj = default;
		if ((bool)obj)
		{
			Transform transform = base.transform;
			Vector3 position = transform.position;
			_ = position.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Component component = default;
			Transform transform2 = component.transform;
			Vector3 position2 = transform2.position;
			object obj2 = default;
			ref Vector3 upwards = ref *(Vector3*)(obj2 - 80);
			ref Vector3 forward = ref *(Vector3*)(obj2 - 64);
			_ = position2.x;
			float num = position.z - position2.z;
			nint num2 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ rax_v13 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ rax_v14+18]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ rax_v14+20]");
			_ = 0;
			Quaternion quaternion = Quaternion.Internal_LookRotation(ref forward, ref upwards);
			ref Quaternion rotation = ref *(Quaternion*)(obj2 - 48);
			_ = quaternion.x;
			Vector3 vector = Quaternion.Internal_ToEulerRad(ref rotation);
			Vector3 euler = (Vector3)(obj2 - 64);
			float num3 = vector.z * 57.29578f;
			_ = vector.x;
			Vector3 vector2 = Quaternion.Internal_MakePositive(euler);
			_ = vector2.z;
			Transform transform3 = base.transform;
			_ = vector2.x;
			ref Vector3 euler2 = ref *(Vector3*)(obj2 - 64);
			_ = 0;
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(ref euler2);
			Quaternion rotation2 = (Quaternion)(obj2 - 64);
			_ = quaternion2.x;
			transform3.rotation = rotation2;
		}
	}
}
