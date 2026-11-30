using System;

namespace GameScripts.Common
{
	[Serializable]
	public class ReactiveBool : ReactiveProperty<bool>
	{
		public ReactiveBool(bool value)
		{
		}

		public static implicit operator bool(ReactiveBool reactiveBool)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
