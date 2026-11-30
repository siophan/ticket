using System.Collections.Generic;

namespace GameScripts.Utilities.Common
{
	public class ListRandomUnique<T> : List<T>
	{
		private List<T> shuffledList;

		public int CountUnique => 0;

		public ListRandomUnique(IEnumerable<T> collection)
		{
		}

		public new void Add(T item)
		{
		}

		public new void AddRange(IEnumerable<T> collection)
		{
		}

		public new bool Remove(T item)
		{
			return false;
		}

		public new void RemoveAt(int index)
		{
		}

		public T GetRandomUnique()
		{
			return default;
		}

		private void Refill()
		{
		}
	}
}
