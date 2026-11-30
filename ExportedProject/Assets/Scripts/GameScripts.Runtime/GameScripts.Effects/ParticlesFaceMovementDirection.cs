using UnityEngine;

namespace GameScripts.Effects
{
	public class ParticlesFaceMovementDirection : MonoBehaviour
	{
		[SerializeField]
		private Vector3 rotationOffset = Vector3.zero; // [recovered]

		private ParticleSystem particleSystem;

		private Vector3 lastPosition;

		// [recovered]
		private void Awake()
		{
			particleSystem = GetComponent<ParticleSystem>();
			lastPosition = transform.position;
		}

		// [recovered]
		private void LateUpdate()
		{
			Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;
			lastPosition = transform.position;
			ParticleSystem.MainModule main = particleSystem.main;
			main.startRotation3D = true;
			if (velocity != Vector3.zero)
			{
				Vector3 euler = (Quaternion.LookRotation(velocity.normalized) * Quaternion.Euler(rotationOffset)).eulerAngles;
				main.startRotationX = -euler.x * Mathf.Deg2Rad;
				main.startRotationY = -euler.y * Mathf.Deg2Rad;
				main.startRotationZ = -euler.z * Mathf.Deg2Rad;
			}
		}
	}
}
