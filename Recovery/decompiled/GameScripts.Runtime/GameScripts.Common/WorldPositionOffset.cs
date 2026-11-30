using UnityEngine;

namespace GameScripts.Common;

public class WorldPositionOffset : MonoBehaviour
{
	private Transform pivot;

	private Vector3 offset;

	private unsafe void Update()
	{
		//IL_0030: Expected VT, but got Ref
		Transform transform = base.transform;
		Vector3 position = pivot.position;
		object obj = default;
		transform.position = (Vector3)(&obj);
	}
}
