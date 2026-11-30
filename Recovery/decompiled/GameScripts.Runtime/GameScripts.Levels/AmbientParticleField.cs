using UnityEngine;

namespace GameScripts.Levels;

public sealed class AmbientParticleField : MonoBehaviour
{
	public void Initialize()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		ParticleSystemRenderer component = GetComponent<ParticleSystemRenderer>();
		component.enabled = true;
		ParticleSystem component2 = GetComponent<ParticleSystem>();
		component2.Play(withChildren: false);
	}
}
