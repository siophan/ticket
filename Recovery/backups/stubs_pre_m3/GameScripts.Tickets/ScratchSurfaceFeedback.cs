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
		private float flakesPerFoil;

		[SerializeField]
		private float dustPerFoil;

		[SerializeField]
		private float flakeSpawnSpread;

		[SerializeField]
		private float flakePushSpeed;

		[SerializeField]
		private float flakeLiftSpeed;

		[SerializeField]
		private float flakeScatterSpeed;

		[SerializeField]
		private float dustSpeedShare;

		[SerializeField]
		private int revealBurstFlakes;

		[SerializeField]
		private int revealBurstDust;

		[SerializeField]
		private float revealBurstLiftSpeed;

		private ScratchSurface surface;

		private float pendingFlakes;

		private float pendingDust;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void ShedFoil(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
		{
		}

		private float ShedAlongStroke(ParticleSystem system, float owed, Vector3 strokeStart, Vector3 strokeEnd, Vector3 strokeDirection, float speedShare)
		{
			return 0f;
		}

		private void BurstLeftoverFoil()
		{
		}

		private void BurstOffLeftoverFoil(ParticleSystem system, int count, float speedShare)
		{
		}

		private bool TryFindCoveredFoilPoint(out Vector2 foilPoint)
		{
			foilPoint = default;
			return false;
		}

		private static void Emit(ParticleSystem system, Vector3 position, Vector3 velocity)
		{
		}
	}
}
