using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Transform;

public class PositionYRandomizer : MonoBehaviour
{
	private Vector2 range = (Vector2)3156465418L;

	private unsafe void Randomize()
	{
		//IL_0059: Expected F4, but got I
		//IL_0059: Expected F4, but got VT
		//IL_0090: Expected VT, but got Ref
		UnityEngine.Transform transform = base.transform;
		UnityEngine.Transform transform2 = base.transform;
		Vector3 position = transform2.position;
		UnityEngine.Transform transform3 = base.transform;
		Vector3 position2 = transform3.position;
		Vector2 vector = range;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Transform.PositionYRandomizer)+24]");
		float num = Random.Range((float)vector, 0f);
		UnityEngine.Transform transform4 = base.transform;
		Vector3 position3 = transform4.position;
		object obj = default;
		transform.position = (Vector3)(&obj);
	}

	public PositionYRandomizer()
	{
		//IL_000f: Expected VT, but got I8
		_ = 1008981770;
		base._002Ector();
	}
}
