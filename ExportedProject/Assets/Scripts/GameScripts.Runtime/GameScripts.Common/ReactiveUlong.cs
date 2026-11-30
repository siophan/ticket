using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveUlong : ReactiveProperty<ulong>
	{
		// [recovered]
		public ReactiveUlong(ulong value)
			: base(value)
		{
		}

		// [recovered]
		public void Increment()
		{
			Value = value + 1;
		}

		// [recovered] does not go below zero
		public void Decrement()
		{
			if (value != 0)
			{
				Value = value - 1;
			}
		}


		// [recovered]
		public static ReactiveUlong operator +(ReactiveUlong a, ReactiveUlong b)
		{
			return new ReactiveUlong(a.value + b.value);
		}

		// [recovered]
		public static ReactiveUlong operator -(ReactiveUlong a, ReactiveUlong b)
		{
			return new ReactiveUlong(a.value - b.value);
		}

		// [recovered]
		public static ReactiveUlong operator *(ReactiveUlong a, ReactiveUlong b)
		{
			return new ReactiveUlong(a.value * b.value);
		}

		// [recovered]
		public static ReactiveUlong operator /(ReactiveUlong a, ReactiveUlong b)
		{
			return new ReactiveUlong(a.value / b.value);
		}

		// [recovered]
		public static bool operator >(ReactiveUlong a, ReactiveUlong b)
		{
			return a.value > b.value;
		}

		// [recovered]
		public static bool operator >=(ReactiveUlong a, ReactiveUlong b)
		{
			return a.value >= b.value;
		}

		// [recovered]
		public static bool operator <(ReactiveUlong a, ReactiveUlong b)
		{
			return a.value < b.value;
		}

		// [recovered]
		public static bool operator <=(ReactiveUlong a, ReactiveUlong b)
		{
			return a.value <= b.value;
		}

		// [recovered]
		public static bool operator ==(ReactiveUlong a, ReactiveUlong b)
		{
			if ((object)a == b)
			{
				return true;
			}
			if ((object)a == null || (object)b == null)
			{
				return false;
			}
			return a.value == b.value;
		}

		// [recovered]
		public static bool operator !=(ReactiveUlong a, ReactiveUlong b)
		{
			return !(a == b);
		}

		// [recovered]
		public override bool Equals(object obj)
		{
			if (obj is ReactiveUlong other)
			{
				return value == other.value;
			}
			return false;
		}

		// [recovered]
		public override int GetHashCode()
		{
			return value.GetHashCode();
		}

		// [recovered]
		public static implicit operator ulong(ReactiveUlong reactiveUlong)
		{
			return reactiveUlong.value;
		}

		// [recovered]
		public static ReactiveUlong operator ++(ReactiveUlong a)
		{
			a.Value = a.value + 1;
			return a;
		}

		// [recovered]
		public static ReactiveUlong operator --(ReactiveUlong a)
		{
			if (a.value != 0)
			{
				a.Value = a.value - 1;
			}
			return a;
		}
	}
}
