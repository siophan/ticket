using UnityEngine;

namespace GameScripts.Common;

public class Rotator : MonoBehaviour
{
	private Vector3 axis;

	private float speed = 10f;

	private Vector3 initialRotation;

	private unsafe void Start()
	{
		//IL_0037: Expected VT, but got Ref
		//IL_004a: Expected VT, but got F4
		Transform transform = base.transform;
		Quaternion localRotation = transform.localRotation;
		Quaternion rotation = default;
		Vector3 vector = Quaternion.Internal_ToEulerRad(ref rotation);
		object obj = default;
		Vector3 vector2 = Quaternion.Internal_MakePositive((Vector3)(&obj));
		initialRotation = (Vector3)vector2.x;
		_ = vector2.z;
	}

	private unsafe void Update()
	{
		//IL_0037: Expected VT, but got Ref
		Transform transform = base.transform;
		float time = Time.time;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		transform.localRotation = (Quaternion)(&euler);
	}

	private unsafe void Rotate()
	{
		//IL_0037: Expected VT, but got Ref
		Transform transform = base.transform;
		float time = Time.time;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		transform.localRotation = (Quaternion)(&euler);
	}

	public Rotator()
	{
		Vector3 vector = default;
		axis = vector;
		_ = 1f;
		base._002Ector();
	}
}
