using Cpp2ILInjected;
using UnityEngine;

namespace EpicToonFX;

public class ETFXRotation : MonoBehaviour
{
	public enum spaceEnum
	{
		Local,
		World
	}

	public Vector3 rotateVector;

	public spaceEnum rotateSpace;

	private void Start()
	{
	}

	private unsafe void Update()
	{
		//IL_0048: Expected VT, but got Ref
		//IL_009a: Expected VT, but got Ref
		Vector3 vector = default;
		if (rotateSpace == spaceEnum.Local)
		{
			Transform transform = base.transform;
			float deltaTime = Time.deltaTime;
			transform.Rotate((Vector3)(&vector));
		}
		if (rotateSpace == spaceEnum.World)
		{
			Transform transform2 = base.transform;
			float deltaTime2 = Time.deltaTime;
			transform2.Rotate((Vector3)(&vector), Space.World);
		}
	}

	public ETFXRotation()
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_0028: Expected VT, but got Obj
		nint num = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (Il2CppClass<UnityEngine.Vector3>)+98]");
		rotateVector = (Vector3)(object)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1 @ rdx_v1+8]");
		_ = 0;
		base._002Ector();
	}
}
