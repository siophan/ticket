using GameScripts.Effects;
using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(ScratchSurface))]
	public class ScratchSurfaceFeedback : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystem flakes;

		[SerializeField]
		private ParticlesBoxCollision flakesCollision;

		[SerializeField]
		private ParticleSystem dust;

		[SerializeField]
		private ParticlesBoxCollision dustCollision;

		[SerializeField]
		private float flakesPerFoil = 700f;

		[SerializeField]
		private float dustPerFoil = 1050f;

		[SerializeField]
		private float flakeSpawnSpread = 0.003f;

		[SerializeField]
		private float flakePushSpeed = 0.35f;

		[SerializeField]
		private float flakeLiftSpeed = 0.2f;

		[SerializeField]
		private float flakeScatterSpeed = 0.12f;

		[SerializeField]
		private float dustSpeedShare = 0.7f;

		[SerializeField]
		private int revealBurstFlakes = 90;

		[SerializeField]
		private int revealBurstDust = 90;

		[SerializeField]
		private float revealBurstLiftSpeed = 0.45f;

		private ScratchSurface surface;

		private float pendingFlakes;

		private float pendingDust;

		// [recovered]
		private void Awake()
		{
			surface = GetComponent<ScratchSurface>();
			flakesCollision.CollideWith(surface.TicketCollider);
			dustCollision.CollideWith(surface.TicketCollider);
		}

		// [recovered]
		private void OnEnable()
		{
			surface.OnScratched += ShedFoil;
			surface.OnRevealed += BurstLeftoverFoil;
		}

		// [recovered]
		private void OnDisable()
		{
			surface.OnScratched -= ShedFoil;
			surface.OnRevealed -= BurstLeftoverFoil;
		}

		// [recovered] particle count owed = removed foil share * per-foil rate, fractional remainder carried to the next stroke
		private void ShedFoil(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
		{
			Vector3 strokeDirection = Vector3.Normalize(strokeEnd - strokeStart);
			pendingFlakes = ShedAlongStroke(flakes, removedFoil * flakesPerFoil + pendingFlakes, strokeStart, strokeEnd, strokeDirection, 1f);
			pendingDust = ShedAlongStroke(dust, removedFoil * dustPerFoil + pendingDust, strokeStart, strokeEnd, strokeDirection, dustSpeedShare);
		}

		// [recovered:inferred] velocity terms garbled: push along the stroke + lift off the foil + random scatter, scaled by speedShare
		private float ShedAlongStroke(ParticleSystem system, float owed, Vector3 strokeStart, Vector3 strokeEnd, Vector3 strokeDirection, float speedShare)
		{
			int count = (int)owed;
			if (count <= 0)
			{
				return owed;
			}
			for (int i = 0; i < count; i++)
			{
				float t = Random.value;
				Vector3 position = Vector3.Lerp(strokeStart, strokeEnd, t) + Random.insideUnitSphere * flakeSpawnSpread;
				Vector3 lift = surface.SurfaceNormal;
				Vector3 velocity = (strokeDirection * flakePushSpeed + lift * flakeLiftSpeed + Random.insideUnitSphere * flakeScatterSpeed) * speedShare;
				Emit(system, position, velocity);
			}
			return owed - (float)count;
		}

		// [recovered]
		private void BurstLeftoverFoil()
		{
			BurstOffLeftoverFoil(flakes, revealBurstFlakes, 1f);
			BurstOffLeftoverFoil(dust, revealBurstDust, dustSpeedShare);
		}

		// [recovered] up to 8 random tries per particle to land on a still-covered foil point
		private void BurstOffLeftoverFoil(ParticleSystem system, int count, float speedShare)
		{
			for (int i = 0; i < count; i++)
			{
				if (TryFindCoveredFoilPoint(out Vector2 foilPoint))
				{
					Vector3 lift = surface.SurfaceNormal;
					Vector3 velocity = (lift * revealBurstLiftSpeed + Random.insideUnitSphere * flakeScatterSpeed) * speedShare;
					Emit(system, surface.GetWorldPoint(foilPoint), velocity);
				}
			}
		}

		// [recovered]
		private bool TryFindCoveredFoilPoint(out Vector2 foilPoint)
		{
			for (int i = 0; i < 8; i++)
			{
				foilPoint = new Vector2(Random.value, Random.value);
				if (surface.IsCovered(foilPoint))
				{
					return true;
				}
			}
			foilPoint = default;
			return false;
		}

		// [recovered]
		private static void Emit(ParticleSystem system, Vector3 position, Vector3 velocity)
		{
			if (!system.isPlaying)
			{
				system.Play();
			}
			ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
			{
				position = position,
				velocity = velocity
			};
			system.Emit(emitParams, 1);
		}
	}
}
