using UnityEngine;

namespace GameScripts.Effects
{
	[RequireComponent(typeof(ParticleSystem))]
	public class ParticlesBoxCollision : MonoBehaviour
	{
		[SerializeField]
		private float bounce = 0.15f; // [recovered]

		[SerializeField]
		private float friction = 0.5f; // [recovered]

		[SerializeField]
		private float radiusScale = 0.5f; // [recovered]

		private ParticleSystem particleSystem;

		private ParticleSystem.Particle[] particles;

		private BoxCollider box;

		private Vector3 boxCentre;

		private Quaternion boxRotation;

		private Quaternion toBoxSpace;

		private Vector3 boxHalfSize;

		private bool IsColliding => (bool)box && box.gameObject.activeInHierarchy; // [recovered]

		// [recovered]
		private void Awake()
		{
			particleSystem = GetComponent<ParticleSystem>();
		}

		// [recovered] (IsColliding inlined)
		private void LateUpdate()
		{
			if (IsColliding && particleSystem.particleCount != 0)
			{
				KeepParticlesOutOfBox();
			}
		}

		// [recovered]
		public void CollideWith(BoxCollider box)
		{
			this.box = box;
		}

		// [recovered] (FitParticlesBuffer and CacheBoxPose inlined)
		private void KeepParticlesOutOfBox()
		{
			FitParticlesBuffer();
			CacheBoxPose();
			int count = particleSystem.GetParticles(particles);
			for (int i = 0; i < count; i++)
			{
				CollideWithBox(ref particles[i]);
			}
			particleSystem.SetParticles(particles, count);
		}

		// [recovered]
		private void FitParticlesBuffer()
		{
			int maxParticles = particleSystem.main.maxParticles;
			if (particles == null || particles.Length < maxParticles)
			{
				particles = new ParticleSystem.Particle[maxParticles];
			}
		}

		// [recovered]
		private void CacheBoxPose()
		{
			Transform boxTransform = box.transform;
			boxCentre = boxTransform.TransformPoint(box.center);
			boxRotation = boxTransform.rotation;
			toBoxSpace = Quaternion.Inverse(boxRotation);
			boxHalfSize = Vector3.Scale(box.size, boxTransform.lossyScale) * 0.5f;
		}

		// [recovered] (TryFindContactNormal, GetNearestFaceNormal and IsInside inlined; the particle is moved
		// onto the blocked face along the contact normal and its velocity replaced by the bounced one)
		private void CollideWithBox(ref ParticleSystem.Particle particle)
		{
			float radius = particle.GetCurrentSize(particleSystem) * 0.5f * radiusScale;
			Vector3 blockedHalfSize = boxHalfSize + Vector3.one * radius;
			Vector3 to = ToBoxSpace(particle.position);
			Vector3 from = ToBoxSpace(particle.position - particle.totalVelocity * Time.deltaTime);
			if (!TryFindContactNormal(from, to, blockedHalfSize, out Vector3 normal))
			{
				return;
			}
			Vector3 velocity = toBoxSpace * particle.velocity;
			Vector3 velocityAfterContact = GetVelocityAfterContact(velocity, normal);
			Vector3 position = to + (velocityAfterContact - velocity) * Time.deltaTime;
			float depth = Vector3.Dot(Abs(normal), blockedHalfSize) - Vector3.Dot(position, normal);
			position += normal * depth;
			particle.position = boxRotation * position + boxCentre;
			particle.velocity = boxRotation * velocityAfterContact;
		}

		// [recovered]
		private static bool TryFindContactNormal(Vector3 from, Vector3 to, Vector3 blockedHalfSize, out Vector3 normal)
		{
			if (IsInside(from, blockedHalfSize))
			{
				normal = GetNearestFaceNormal(to, blockedHalfSize);
				return IsInside(to, blockedHalfSize);
			}
			return TryFindEntryNormal(from, to, blockedHalfSize, out normal);
		}

		// [recovered] (slab test of the segment from -> to against the blocked box)
		private static bool TryFindEntryNormal(Vector3 from, Vector3 to, Vector3 blockedHalfSize, out Vector3 normal)
		{
			Vector3 delta = to - from;
			normal = Vector3.zero;
			float entry = float.NegativeInfinity;
			float exit = float.PositiveInfinity;
			int entryAxis = 0;
			for (int axis = 0; axis < 3; axis++)
			{
				if (delta[axis] == 0f)
				{
					if (Mathf.Abs(from[axis]) > blockedHalfSize[axis])
					{
						return false;
					}
					continue;
				}
				float sign = delta[axis] >= 0f ? 1f : -1f;
				float near = (-sign * blockedHalfSize[axis] - from[axis]) / delta[axis];
				float far = (sign * blockedHalfSize[axis] - from[axis]) / delta[axis];
				if (near > entry)
				{
					entry = near;
					entryAxis = axis;
				}
				if (far < exit)
				{
					exit = far;
				}
			}
			if (entry < 0f || entry > exit || entry > 1f)
			{
				return false;
			}
			normal[entryAxis] = delta[entryAxis] >= 0f ? -1f : 1f;
			return true;
		}

		// [recovered]
		private static Vector3 GetNearestFaceNormal(Vector3 position, Vector3 blockedHalfSize)
		{
			Vector3 gap = blockedHalfSize - Abs(position);
			if (gap.y >= gap.x && gap.z >= gap.x)
			{
				return position.x >= 0f ? Vector3.right : Vector3.left;
			}
			if (gap.z >= gap.y)
			{
				return position.y >= 0f ? Vector3.up : Vector3.down;
			}
			return position.z >= 0f ? Vector3.forward : Vector3.back;
		}

		// [recovered] (tangential speed loses friction * (1 + bounce) * normal speed, the normal part bounces back)
		private Vector3 GetVelocityAfterContact(Vector3 velocity, Vector3 normal)
		{
			float normalSpeed = -Vector3.Dot(velocity, normal);
			if (normalSpeed <= 0f)
			{
				return velocity;
			}
			Vector3 tangent = velocity + normal * normalSpeed;
			float tangentSpeed = tangent.magnitude;
			if (tangentSpeed > 0f)
			{
				tangent *= 1f - Mathf.Min(tangentSpeed, (1f + bounce) * normalSpeed * friction) / tangentSpeed;
			}
			return tangent + normal * (normalSpeed * bounce);
		}

		// [recovered]
		private Vector3 ToBoxSpace(Vector3 worldPoint)
		{
			return toBoxSpace * (worldPoint - boxCentre);
		}

		// [recovered]
		private static bool IsInside(Vector3 position, Vector3 halfSize)
		{
			return Mathf.Abs(position.x) < halfSize.x && Mathf.Abs(position.y) < halfSize.y && Mathf.Abs(position.z) < halfSize.z;
		}

		// [recovered]
		private static Vector3 Abs(Vector3 vector)
		{
			return new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
		}
	}
}
