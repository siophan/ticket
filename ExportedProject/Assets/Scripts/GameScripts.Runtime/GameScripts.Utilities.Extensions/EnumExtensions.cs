using System;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class EnumExtensions
	{
		// [recovered]
		public static T GetRandomValue<T>() where T : Enum
		{
			Array values = Enum.GetValues(typeof(T));
			return (T)values.GetValue(UnityEngine.Random.Range(0, values.Length));
		}

		// [recovered]
		public static T[] GetValues<T>() where T : Enum
		{
			return (T[])Enum.GetValues(typeof(T));
		}
	}
}
