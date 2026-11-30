using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveEnum<T> : ReactiveProperty<T> where T : Enum
	{
		public ReactiveEnum(T value)
		{
		}

		public static implicit operator T(ReactiveEnum<T> reactiveEnum)
		{
			return default;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
