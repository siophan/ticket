using System;

namespace GameScripts.Utilities.GenericQueues
{
	[Serializable]
	public class SequentialQueue<T> : GenericQueue<T>
	{
		// [recovered] startIndex..end; out of range falls back to a full refill
		public override void RefillIndices(int startIndex)
		{
			if (startIndex >= Count)
			{
				RefillIndices();
				return;
			}
			itemIndices.Clear();
			for (int i = startIndex; i < Count; i++)
			{
				itemIndices.AddLast(i);
			}
		}

		// [recovered]
		public override void RefillIndices()
		{
			itemIndices.Clear();
			for (int i = 0; i < Count; i++)
			{
				itemIndices.AddLast(i);
			}
		}

		// [recovered]
		public override T GetNext()
		{
			if (!IsInitialized)
			{
				Initialize();
			}
			itemIndices.RemoveFirst();
			if (itemIndices.Count == 0)
			{
				RefillIndices();
			}
			return items[itemIndices.First.Value];
		}
	}
}
