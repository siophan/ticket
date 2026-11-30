using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class RandomExtensions
	{
		public static List<Vector3> GenerateNonOverlappingPoints(int minPointsCount, Vector2 localBoundX, Vector2 localBoundZ, float minRadius)
		{
			return null;
		}

		public static T RandomFrom<T>(params T[] from)
		{
			return default;
		}

		public static Vector2 GetRandomPointOnCircle(Vector2 center, float radius, float angle)
		{
			return default;
		}

		public static Vector3 RandomAround(Vector3 center, float minDist, float maxDist)
		{
			return default;
		}

		public static int RandomInvert()
		{
			return 0;
		}

		public static T ReturnRandom<T>(this List<T> items) where T : IRandom
		{
			return default;
		}

		public static List<T> ReturnRandom<T>(this List<T> items, int numberToSelect) where T : IRandom
		{
			return null;
		}

		public static List<T> ReturnRandomNoRepeat<T>(this List<T> items, int numberToSelect) where T : IRandom
		{
			return null;
		}

		public static T PeekRandom<T>(this List<T> items)
		{
			return default;
		}
	}
}
