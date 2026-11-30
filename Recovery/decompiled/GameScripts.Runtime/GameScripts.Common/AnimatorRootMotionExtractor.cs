using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Common;

public class AnimatorRootMotionExtractor : MonoBehaviour
{
	private float deltaMultiplier = 1f;

	private Vector3 rootMotionDelta;

	private Animator animator;

	public unsafe Vector3 RootMotionDelta
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			//IL_0024: Expected F4, but got I
			//IL_001f: Expected native int or pointer, but got VT
			Vector3 vector = default;
			((Vector3*)(nint)vector)->x = (float)rootMotionDelta;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Common.AnimatorRootMotionExtractor)+2C]");
			((Vector3*)(nint)vector)->z = 0f;
			return vector;
		}
	}

	private void Awake()
	{
		Animator component = GetComponent<Animator>();
		animator = component;
	}

	private unsafe void OnAnimatorMove()
	{
		//IL_0060: Expected VT, but got Ref
		animator.ApplyBuiltinRootMotion();
		Vector3 deltaPosition = animator.deltaPosition;
		float num = deltaMultiplier * deltaPosition.z;
		Vector3 vector = default;
		rootMotionDelta = vector;
		Transform transform = base.transform;
		object obj = default;
		transform.localPosition = (Vector3)(&obj);
	}
}
