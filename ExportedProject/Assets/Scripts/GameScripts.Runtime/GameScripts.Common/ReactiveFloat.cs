using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveFloat : ReactiveProperty<float>
	{
		// [recovered]
		public ReactiveFloat(float value)
			: base(value)
		{
		}


		// [recovered]
		public static ReactiveFloat operator +(ReactiveFloat a, ReactiveFloat b)
		{
			return new ReactiveFloat(a.value + b.value);
		}

		// [recovered]
		public static ReactiveFloat operator -(ReactiveFloat a, ReactiveFloat b)
		{
			return new ReactiveFloat(a.value - b.value);
		}

		// [recovered]
		public static ReactiveFloat operator *(ReactiveFloat a, ReactiveFloat b)
		{
			return new ReactiveFloat(a.value * b.value);
		}

		// [recovered]
		public static ReactiveFloat operator /(ReactiveFloat a, ReactiveFloat b)
		{
			return new ReactiveFloat(a.value / b.value);
		}

		// [recovered]
		public static bool operator >(ReactiveFloat a, ReactiveFloat b)
		{
			return a.value > b.value;
		}

		// [recovered]
		public static bool operator >=(ReactiveFloat a, ReactiveFloat b)
		{
			return a.value >= b.value;
		}

		// [recovered]
		public static bool operator <(ReactiveFloat a, ReactiveFloat b)
		{
			return a.value < b.value;
		}

		// [recovered]
		public static bool operator <=(ReactiveFloat a, ReactiveFloat b)
		{
			return a.value <= b.value;
		}

		// [recovered]
		public static bool operator ==(ReactiveFloat a, ReactiveFloat b)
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
		public static bool operator !=(ReactiveFloat a, ReactiveFloat b)
		{
			return !(a == b);
		}

		// [recovered]
		public override bool Equals(object obj)
		{
			if (obj is ReactiveFloat other)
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
		public static implicit operator float(ReactiveFloat reactiveInt)
		{
			return reactiveInt.value;
		}

		// [recovered]
		public static ReactiveFloat operator ++(ReactiveFloat a)
		{
			a.Value = a.value + 1;
			return a;
		}

		// [recovered]
		public static ReactiveFloat operator --(ReactiveFloat a)
		{
			a.Value = a.value - 1f;
			return a;
		}

		// [recovered]
		public override string ToString()
		{
			return value.ToString();
		}
	}
}
