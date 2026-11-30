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

		protected LinkedList<int> itemIndices;

		public T CurrentItem => default;

		public int CurrentIndex => 0;

		public int Count => 0;

		public bool IsEmpty => false;

		public bool HasCurrentItem => false;

		public bool IsInitialized { get; private set; }

		public bool IsValidIndex(int index)
		{
			return false;
		}

		public T GetItem(int index)
		{
			return default;
		}

		public void Initialize()
		{
		}

		public void Initialize(int startIndex)
		{
		}

		public abstract void RefillIndices();

		public abstract void RefillIndices(int startIndex);

		public abstract T GetNext();

		public T SelectItemByIndex(int index)
		{
			return default;
		}
	}
}
