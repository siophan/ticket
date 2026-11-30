using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Common
{
	public class ListRandomUnique<T> : List<T>
	{
		private List<T> shuffledList;

		// [recovered:inferred] count of items not yet handed out in the current round
		public int CountUnique => shuffledList.Count;

		// [recovered:inferred] base ctor + Refill (Cpp2IL body unresolved)
		public ListRandomUnique(IEnumerable<T> collection)
			: base(collection)
		{
			Refill();
		}

		// [recovered:inferred] keeps the pending pool in sync with the list
		public new void Add(T item)
		{
			base.Add(item);
			shuffledList.Add(item);
		}

		// [recovered:inferred]
		public new void AddRange(IEnumerable<T> collection)
		{
			foreach (T item in collection)
			{
				Add(item);
			}
		}

		// [recovered:inferred]
		public new bool Remove(T item)
		{
			shuffledList.Remove(item);
			return base.Remove(item);
		}

		// [recovered:inferred]
		public new void RemoveAt(int index)
		{
			shuffledList.Remove(this[index]);
			base.RemoveAt(index);
		}

		// [recovered:inferred] random pick without repetition until the pool is exhausted, then refill
		public T GetRandomUnique()
		{
			if (shuffledList == null || shuffledList.Count == 0)
			{
				Refill();
			}
			int index = Random.Range(0, shuffledList.Count);
			T result = shuffledList[index];
			shuffledList.RemoveAt(index);
			return result;
		}

		// [recovered:inferred]
		private void Refill()
		{
			shuffledList = new List<T>(this);
		}
	}
}
