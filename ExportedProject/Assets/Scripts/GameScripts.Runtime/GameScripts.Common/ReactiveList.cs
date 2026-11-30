using System;
using System.Collections.Generic;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveList<T> : List<T>
	{
		// [recovered] setter notifies
		public new T this[int index]
		{
			get
			{
				return base[index];
			}
			set
			{
				base[index] = value;
				this.OnChanged?.Invoke();
			}
		}

		public event Action OnChanged;

		// [recovered]
		public ReactiveList()
		{
		}

		// [recovered]
		public ReactiveList(int capacity)
			: base(capacity)
		{
		}

		// [recovered]
		public ReactiveList(IEnumerable<T> collection)
			: base(collection)
		{
		}

		// [recovered]
		public new void Add(T item)
		{
			base.Add(item);
			this.OnChanged?.Invoke();
		}

		// [recovered] notifies only when the count changed
		public new void AddRange(IEnumerable<T> collection)
		{
			int count = Count;
			base.AddRange(collection);
			if (count != Count)
			{
				this.OnChanged?.Invoke();
			}
		}

		// [recovered]
		public new void Insert(int index, T item)
		{
			base.Insert(index, item);
			this.OnChanged?.Invoke();
		}

		// [recovered] notifies only when the count changed
		public new void InsertRange(int index, IEnumerable<T> collection)
		{
			int count = Count;
			base.InsertRange(index, collection);
			if (count != Count)
			{
				this.OnChanged?.Invoke();
			}
		}

		// [recovered]
		public new bool Remove(T item)
		{
			bool removed = base.Remove(item);
			if (removed)
			{
				this.OnChanged?.Invoke();
			}
			return removed;
		}

		// [recovered]
		public new int RemoveAll(Predicate<T> match)
		{
			int removed = base.RemoveAll(match);
			if (removed > 0)
			{
				this.OnChanged?.Invoke();
			}
			return removed;
		}

		// [recovered:inferred] body not decompiled; same pattern as Insert
		public new void RemoveAt(int index)
		{
			base.RemoveAt(index);
			this.OnChanged?.Invoke();
		}

		// [recovered]
		public new void RemoveRange(int index, int count)
		{
			base.RemoveRange(index, count);
			if (count > 0)
			{
				this.OnChanged?.Invoke();
			}
		}

		// [recovered]
		public new void Clear()
		{
			if (Count != 0)
			{
				base.Clear();
				this.OnChanged?.Invoke();
			}
		}

		// [recovered]
		public new void Sort()
		{
			base.Sort();
			NotifyChanged();
		}

		// [recovered:inferred] body not decompiled; same pattern as Sort()
		public new void Sort(Comparison<T> comparison)
		{
			base.Sort(comparison);
			NotifyChanged();
		}

		// [recovered:inferred] body not decompiled; same pattern as Sort()
		public new void Sort(IComparer<T> comparer)
		{
			base.Sort(comparer);
			NotifyChanged();
		}

		// [recovered]
		public new void Sort(int index, int count, IComparer<T> comparer)
		{
			base.Sort(index, count, comparer);
			NotifyChanged();
		}

		// [recovered]
		public new void Reverse()
		{
			if (Count > 1)
			{
				base.Reverse();
				this.OnChanged?.Invoke();
			}
		}

		// [recovered]
		public new void Reverse(int index, int count)
		{
			if (count > 1)
			{
				base.Reverse(index, count);
				this.OnChanged?.Invoke();
			}
		}

		// [recovered]
		public void NotifyChanged()
		{
			this.OnChanged?.Invoke();
		}
	}
}
