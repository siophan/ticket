using UnityEngine;

namespace GameScripts.Common
{
	public class RotatorWorld : MonoBehaviour
	{
		[SerializeField]
		private Vector3 axis = Vector3.up;

		[SerializeField]
		private float speed = 10f;

		private Vector3 initialRotation;

		// [recovered]
		private void Start()
		{
			initialRotation = transform.eulerAngles;
		}

		// [recovered]
		private void Update()
		{
			transform.rotation = Quaternion.Euler(initialRotation + axis * (speed * Time.time));
		}

		// [recovered]
		private void Rotate()
		{
			transform.rotation = Quaternion.Euler(initialRotation + axis * (speed * Time.time));
		}
	}
}
