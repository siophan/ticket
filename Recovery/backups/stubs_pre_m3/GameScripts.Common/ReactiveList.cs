using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveList<T> : List<T>
	{
		[CompilerGenerated]
		private Action m_OnChanged;

		public new T this[int index]
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public event Action OnChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public ReactiveList()
		{
		}

		public ReactiveList(int capacity)
		{
		}

		public ReactiveList(IEnumerable<T> collection)
		{
		}

		public new void Add(T item)
		{
		}

		public new void AddRange(IEnumerable<T> collection)
		{
		}

		public new void Insert(int index, T item)
		{
		}

		public new void InsertRange(int index, IEnumerable<T> collection)
		{
		}

		public new bool Remove(T item)
		{
			return false;
		}

		public new int RemoveAll(Predicate<T> match)
		{
			return 0;
		}

		public new void RemoveAt(int index)
		{
		}

		public new void RemoveRange(int index, int count)
		{
		}

		public new void Clear()
		{
		}

		public new void Sort()
		{
		}

		public new void Sort(Comparison<T> comparison)
		{
		}

		public new void Sort(IComparer<T> comparer)
		{
		}

		public new void Sort(int index, int count, IComparer<T> comparer)
		{
		}

		public new void Reverse()
		{
		}

		public new void Reverse(int index, int count)
		{
		}

		public void NotifyChanged()
		{
		}
	}
}
