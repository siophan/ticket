using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveEnum<T> : ReactiveProperty<T> where T : Enum
	{
		// [recovered]
		public ReactiveEnum(T value)
			: base(value)
		{
		}

		// [recovered]
		public static implicit operator T(ReactiveEnum<T> reactiveEnum)
		{
			return reactiveEnum.value;
		}

		// [recovered]
		public override string ToString()
		{
			return value.ToString();
		}
	}
}
