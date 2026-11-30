using UnityEngine;

namespace GameScripts.Effects
{
	[RequireComponent(typeof(ParticleSystem))]
	public class ParticlesBoxCollision : MonoBehaviour
	{
		[SerializeField]
		private float bounce;

		[SerializeField]
		private float friction;

		[SerializeField]
		private float radiusScale;

		private ParticleSystem particleSystem;

		private ParticleSystem.Particle[] particles;

		private BoxCollider box;

		private Vector3 boxCentre;

		private Quaternion boxRotation;

		private Quaternion toBoxSpace;

		private Vector3 boxHalfSize;

		private bool IsColliding => false;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		public void CollideWith(BoxCollider box)
		{
		}

		private void KeepParticlesOutOfBox()
		{
		}

		private void FitParticlesBuffer()
		{
		}

		private void CacheBoxPose()
		{
		}

		private void CollideWithBox(ref ParticleSystem.Particle particle)
		{
		}

		private static bool TryFindContactNormal(Vector3 from, Vector3 to, Vector3 blockedHalfSize, out Vector3 normal)
		{
			normal = default;
			return false;
		}

		private static bool TryFindEntryNormal(Vector3 from, Vector3 to, Vector3 blockedHalfSize, out Vector3 normal)
		{
			normal = default;
			return false;
		}

		private static Vector3 GetNearestFaceNormal(Vector3 position, Vector3 blockedHalfSize)
		{
			return default;
		}

		private Vector3 GetVelocityAfterContact(Vector3 velocity, Vector3 normal)
		{
			return default;
		}

		private Vector3 ToBoxSpace(Vector3 worldPoint)
		{
			return default;
		}

		private static bool IsInside(Vector3 position, Vector3 halfSize)
		{
			return false;
		}

		private static Vector3 Abs(Vector3 vector)
		{
			return default;
		}
	}
}
