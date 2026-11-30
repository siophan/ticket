using System;

namespace GameScripts.Utilities.GenericQueues
{
	[Serializable]
	public class SequentialQueue<T> : GenericQueue<T>
	{
		public override void RefillIndices(int startIndex)
		{
		}

		public override void RefillIndices()
		{
		}

		public override T GetNext()
		{
			return default;
		}
	}
}
