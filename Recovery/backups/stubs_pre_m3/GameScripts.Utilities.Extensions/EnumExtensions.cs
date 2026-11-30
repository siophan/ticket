using System;

namespace GameScripts.Utilities.Extensions
{
	public static class EnumExtensions
	{
		public static T GetRandomValue<T>() where T : Enum
		{
			return default;
		}

		public static T[] GetValues<T>() where T : Enum
		{
			return null;
		}
	}
}
