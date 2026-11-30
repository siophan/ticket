using System;

namespace GameScripts.Utilities.GenericQueues
{
	[Serializable]
	public class RandomQueue<T> : GenericQueue<T>
	{
		private int lastIndex;

		public override void RefillIndices(int startIndex)
		{
		}

		public override void RefillIndices()
		{
		}

		private void FillIndicesExcluding(int excludeIndex = -1)
		{
		}

		public override T GetNext()
		{
			return default;
		}
	}
}
