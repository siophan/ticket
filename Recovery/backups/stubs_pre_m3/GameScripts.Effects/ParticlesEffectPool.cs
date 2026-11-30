using System.Collections.Generic;

namespace GameScripts.Effects
{
	public class ParticlesEffectPool
	{
		private readonly Queue<ParticlesEffect> pool;

		public bool TryGet(out ParticlesEffect effect)
		{
			effect = null;
			return false;
		}

		public bool Add(ParticlesEffect effect)
		{
			return false;
		}

		private void AddBack(ParticlesEffect effect)
		{
		}
	}
}
