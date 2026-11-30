using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveFloat : ReactiveProperty<float>
	{
		public ReactiveFloat(float value)
		{
		}

		public static ReactiveFloat operator +(ReactiveFloat a, ReactiveFloat b)
		{
			return null;
		}

		public static ReactiveFloat operator -(ReactiveFloat a, ReactiveFloat b)
		{
			return null;
		}

		public static ReactiveFloat operator *(ReactiveFloat a, ReactiveFloat b)
		{
			return null;
		}

		public static ReactiveFloat operator /(ReactiveFloat a, ReactiveFloat b)
		{
			return null;
		}

		public static bool operator >(ReactiveFloat a, ReactiveFloat b)
		{
			return false;
		}

		public static bool operator >=(ReactiveFloat a, ReactiveFloat b)
		{
			return false;
		}

		public static bool operator <(ReactiveFloat a, ReactiveFloat b)
		{
			return false;
		}

		public static bool operator <=(ReactiveFloat a, ReactiveFloat b)
		{
			return false;
		}

		public static bool operator ==(ReactiveFloat a, ReactiveFloat b)
		{
			return false;
		}

		public static bool operator !=(ReactiveFloat a, ReactiveFloat b)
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

		public static implicit operator float(ReactiveFloat reactiveInt)
		{
			return 0f;
		}

		public static ReactiveFloat operator ++(ReactiveFloat a)
		{
			return null;
		}

		public static ReactiveFloat operator --(ReactiveFloat a)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
