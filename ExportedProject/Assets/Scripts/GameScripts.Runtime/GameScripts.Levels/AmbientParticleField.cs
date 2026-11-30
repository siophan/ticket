using UnityEngine;

namespace GameScripts.Levels
{
	[RequireComponent(typeof(ParticleSystem), typeof(ParticleSystemRenderer))]
	public sealed class AmbientParticleField : MonoBehaviour
	{
		// [recovered]
		public void Initialize()
		{
			gameObject.SetActive(true);
			GetComponent<ParticleSystemRenderer>().enabled = true;
			GetComponent<ParticleSystem>().Play(false);
		}
	}
}
