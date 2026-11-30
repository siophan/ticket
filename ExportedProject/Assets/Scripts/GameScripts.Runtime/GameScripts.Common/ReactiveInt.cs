using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveInt : ReactiveProperty<int>
	{
		// [recovered]
		public ReactiveInt(int value)
			: base(value)
		{
		}


		// [recovered]
		public static ReactiveInt operator +(ReactiveInt a, ReactiveInt b)
		{
			return new ReactiveInt(a.value + b.value);
		}

		// [recovered]
		public static ReactiveInt operator -(ReactiveInt a, ReactiveInt b)
		{
			return new ReactiveInt(a.value - b.value);
		}

		// [recovered]
		public static ReactiveInt operator *(ReactiveInt a, ReactiveInt b)
		{
			return new ReactiveInt(a.value * b.value);
		}

		// [recovered]
		public static ReactiveInt operator /(ReactiveInt a, ReactiveInt b)
		{
			return new ReactiveInt(a.value / b.value);
		}

		// [recovered]
		public static bool operator >(ReactiveInt a, ReactiveInt b)
		{
			return a.value > b.value;
		}

		// [recovered]
		public static bool operator >=(ReactiveInt a, ReactiveInt b)
		{
			return a.value >= b.value;
		}

		// [recovered]
		public static bool operator <(ReactiveInt a, ReactiveInt b)
		{
			return a.value < b.value;
		}

		// [recovered]
		public static bool operator <=(ReactiveInt a, ReactiveInt b)
		{
			return a.value <= b.value;
		}

		// [recovered]
		public static bool operator ==(ReactiveInt a, ReactiveInt b)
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
		public static bool operator !=(ReactiveInt a, ReactiveInt b)
		{
			return !(a == b);
		}

		// [recovered]
		public override bool Equals(object obj)
		{
			if (obj is ReactiveInt other)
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
		public static implicit operator int(ReactiveInt reactiveInt)
		{
			return reactiveInt.value;
		}

		// [recovered]
		public static ReactiveInt operator ++(ReactiveInt a)
		{
			a.Value = a.value + 1;
			return a;
		}

		// [recovered]
		public static ReactiveInt operator --(ReactiveInt a)
		{
			a.Value = a.value - 1;
			return a;
		}

		// [recovered]
		public override string ToString()
		{
			return value.ToString();
		}
	}
}
