using System.Collections.Generic;

namespace GameScripts.Effects
{
	public class ParticlesEffectPool
	{
		private readonly Queue<ParticlesEffect> pool = new Queue<ParticlesEffect>(); // [recovered]

		// [recovered]
		public bool TryGet(out ParticlesEffect effect)
		{
			if (pool.Count <= 0)
			{
				effect = null;
				return false;
			}
			effect = pool.Dequeue();
			effect.OnParticleSystemStoppedEvent -= AddBack;
			effect.OnParticleSystemStoppedEvent += AddBack;
			return true;
		}

		// [recovered]
		public bool Add(ParticlesEffect effect)
		{
			if (pool.Contains(effect))
			{
				return false;
			}
			pool.Enqueue(effect);
			return true;
		}

		// [recovered]
		private void AddBack(ParticlesEffect effect)
		{
			pool.Enqueue(effect);
			effect.OnParticleSystemStoppedEvent -= AddBack;
		}
	}
}
