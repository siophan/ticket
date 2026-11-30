using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveInt : ReactiveProperty<int>
	{
		public ReactiveInt(int value)
		{
		}

		public static ReactiveInt operator +(ReactiveInt a, ReactiveInt b)
		{
			return null;
		}

		public static ReactiveInt operator -(ReactiveInt a, ReactiveInt b)
		{
			return null;
		}

		public static ReactiveInt operator *(ReactiveInt a, ReactiveInt b)
		{
			return null;
		}

		public static ReactiveInt operator /(ReactiveInt a, ReactiveInt b)
		{
			return null;
		}

		public static bool operator >(ReactiveInt a, ReactiveInt b)
		{
			return false;
		}

		public static bool operator >=(ReactiveInt a, ReactiveInt b)
		{
			return false;
		}

		public static bool operator <(ReactiveInt a, ReactiveInt b)
		{
			return false;
		}

		public static bool operator <=(ReactiveInt a, ReactiveInt b)
		{
			return false;
		}

		public static bool operator ==(ReactiveInt a, ReactiveInt b)
		{
			return false;
		}

		public static bool operator !=(ReactiveInt a, ReactiveInt b)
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

		public static implicit operator int(ReactiveInt reactiveInt)
		{
			return 0;
		}

		public static ReactiveInt operator ++(ReactiveInt a)
		{
			return null;
		}

		public static ReactiveInt operator --(ReactiveInt a)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
