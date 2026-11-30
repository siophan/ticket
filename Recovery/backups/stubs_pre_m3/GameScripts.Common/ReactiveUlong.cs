using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveUlong : ReactiveProperty<ulong>
	{
		public ReactiveUlong(ulong value)
		{
		}

		public void Increment()
		{
		}

		public void Decrement()
		{
		}

		public static ReactiveUlong operator +(ReactiveUlong a, ReactiveUlong b)
		{
			return null;
		}

		public static ReactiveUlong operator -(ReactiveUlong a, ReactiveUlong b)
		{
			return null;
		}

		public static ReactiveUlong operator *(ReactiveUlong a, ReactiveUlong b)
		{
			return null;
		}

		public static ReactiveUlong operator /(ReactiveUlong a, ReactiveUlong b)
		{
			return null;
		}

		public static bool operator >(ReactiveUlong a, ReactiveUlong b)
		{
			return false;
		}

		public static bool operator >=(ReactiveUlong a, ReactiveUlong b)
		{
			return false;
		}

		public static bool operator <(ReactiveUlong a, ReactiveUlong b)
		{
			return false;
		}

		public static bool operator <=(ReactiveUlong a, ReactiveUlong b)
		{
			return false;
		}

		public static bool operator ==(ReactiveUlong a, ReactiveUlong b)
		{
			return false;
		}

		public static bool operator !=(ReactiveUlong a, ReactiveUlong b)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static implicit operator ulong(ReactiveUlong reactiveUlong)
		{
			return 0uL;
		}

		public static ReactiveUlong operator ++(ReactiveUlong a)
		{
			return null;
		}

		public static ReactiveUlong operator --(ReactiveUlong a)
		{
			return null;
		}
	}
}
