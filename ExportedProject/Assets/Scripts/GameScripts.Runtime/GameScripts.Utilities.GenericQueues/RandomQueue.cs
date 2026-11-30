using System;
using System.Collections.Generic;
using GameScripts.Utilities.Extensions;

namespace GameScripts.Utilities.GenericQueues
{
	[Serializable]
	public class RandomQueue<T> : GenericQueue<T>
	{
		private int lastIndex;

		// [recovered]
		public override void RefillIndices(int startIndex)
		{
			itemIndices.Clear();
			itemIndices.AddLast(startIndex);
			FillIndicesExcluding(startIndex);
		}

		// [recovered] avoids repeating the last item right after a refill
		public override void RefillIndices()
		{
			itemIndices.Clear();
			if (items.Length > 1)
			{
				FillIndicesExcluding(lastIndex);
			}
			else
			{
				FillIndicesExcluding();
			}
		}

		// [recovered]
		private void FillIndicesExcluding(int excludeIndex = -1)
		{
			List<int> indices = new List<int>(Count);
			for (int i = 0; i < Count; i++)
			{
				if (i != excludeIndex)
				{
					indices.Add(i);
				}
			}
			indices.Shuffle();
			foreach (int index in indices)
			{
				itemIndices.AddLast(index);
			}
		}

		// [recovered]
		public override T GetNext()
		{
			if (!IsInitialized)
			{
				Initialize();
			}
			lastIndex = itemIndices.First.Value;
			itemIndices.RemoveFirst();
			if (itemIndices.Count == 0)
			{
				RefillIndices();
			}
			return items[itemIndices.First.Value];
		}
	}
}
