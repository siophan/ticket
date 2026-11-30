using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.GenericQueues
{
	[Serializable]
	public abstract class GenericQueue<T>
	{
		[SerializeField]
		protected T[] items;

		protected LinkedList<int> itemIndices = new LinkedList<int>();

		// [recovered]
		public T CurrentItem => items[CurrentIndex];

		// [recovered] head of the pending index list
		public int CurrentIndex => itemIndices.First.Value;

		// [recovered]
		public int Count => items.Length;

		// [recovered]
		public bool IsEmpty => items.Length == 0;

		// [recovered]
		public bool HasCurrentItem => itemIndices.Count > 0;

		public bool IsInitialized { get; private set; }

		// [recovered]
		public bool IsValidIndex(int index)
		{
			if (index < 0)
			{
				return false;
			}
			return index < items.Length;
		}

		// [recovered]
		public T GetItem(int index)
		{
			return items[index];
		}

		// [recovered]
		public void Initialize()
		{
			RefillIndices();
			IsInitialized = true;
		}

		// [recovered] startIndex clamped to the item range
		public void Initialize(int startIndex)
		{
			if (startIndex < 0)
			{
				startIndex = 0;
			}
			else if (startIndex > items.Length - 1)
			{
				startIndex = items.Length - 1;
			}
			RefillIndices(startIndex);
			IsInitialized = true;
		}

		public abstract void RefillIndices();

		public abstract void RefillIndices(int startIndex);

		public abstract T GetNext();

		// [recovered] moves the index to the front so it becomes the current item
		public T SelectItemByIndex(int index)
		{
			if (itemIndices.Contains(index))
			{
				itemIndices.Remove(index);
			}
			itemIndices.AddFirst(index);
			return items[index];
		}
	}
}
