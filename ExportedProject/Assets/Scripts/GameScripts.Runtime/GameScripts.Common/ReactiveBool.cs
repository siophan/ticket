using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveBool : ReactiveProperty<bool>
	{
		// [recovered]
		public ReactiveBool(bool value)
			: base(value)
		{
		}

		// [recovered]
		public static implicit operator bool(ReactiveBool reactiveBool)
		{
			return reactiveBool.value;
		}

		// [recovered]
		public override string ToString()
		{
			return value.ToString();
		}
	}
}
