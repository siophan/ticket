using UnityEngine;

namespace GameScripts.Effects
{
	public class ParticlesFaceMovementDirection : MonoBehaviour
	{
		[SerializeField]
		private Vector3 rotationOffset;

		private ParticleSystem particleSystem;

		private Vector3 lastPosition;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
