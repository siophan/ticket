using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class ListExtensions
	{
		public static bool ContainsApproximate(this List<Vector2> list, Vector2 item, float e = 0.001f)
		{
			return false;
		}

		public static bool ContainsAll<T>(this IList<T> source, IList<T> values)
		{
			return false;
		}

		public static bool ContainsAllWithoutRepetition<T>(this List<T> source, List<T> values)
		{
			return false;
		}

		public static string ListToString<T>(this IList<T> list, string separator = null)
		{
			return null;
		}

		public static void Shuffle<T>(this IList<T> list)
		{
		}

		public static void Shuffle<T>(this T[] array)
		{
		}

		public static T GetClosest<T>(this IList<T> objects, Vector3 target) where T : Component
		{
			return null;
		}

		public static T GetClosest<T>(this IList<T> objects, Vector3 target, Func<T, Vector3> itemPosition) where T : class
		{
			return null;
		}

		public static T GetClosest<T>(this IList<T> objects, Vector3 target, Predicate<T> skipIf) where T : Component
		{
			return null;
		}

		public static T GetClosest<T>(this IList<T> objects, Vector3 target, Func<T, Vector3> itemPosition, Predicate<T> skipIf) where T : class
		{
			return null;
		}

		public static Vector3 GetClosest(this IList<Vector3> objects, Vector3 target)
		{
			return default;
		}

		public static Vector2 GetClosest(this IList<Vector2> objects, Vector2 target)
		{
			return default;
		}

		public static int GetClosestIndex(this IList<Vector3> objects, Vector3 target)
		{
			return 0;
		}

		public static T GetFurthest<T>(this IList<T> objects, Vector3 target) where T : Component
		{
			return null;
		}

		public static bool IsListsEqual<T>(this List<T> listA, List<T> listB, bool orderMatters = false)
		{
			return false;
		}

		public static bool HasElement<T>(this IList<T> list, int index)
		{
			return false;
		}

		public static bool ContainsDuplicates<T>(this T[] array)
		{
			return false;
		}

		public static bool ContainsDuplicates<T>(this List<T> list)
		{
			return false;
		}

		public static Dictionary<TKey, TValue> Merge<TKey, TValue>(params Dictionary<TKey, TValue>[] dictionaries)
		{
			return null;
		}

		public static bool TryAdd<T>(this List<T> list, T item)
		{
			return false;
		}

		public static TValue GetRandomValue<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
		{
			return default;
		}

		public static KeyValuePair<TKey, TValue> GetRandomKeyValuePair<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
		{
			return default;
		}

		public static List<Vector3> ToList3XZ(this List<Vector2> points)
		{
			return null;
		}

		public static Vector3[] ToArray3XZ(this List<Vector2> points)
		{
			return null;
		}

		public static List<Vector2> ToList2XZ(this List<Vector3> points)
		{
			return null;
		}

		public static Vector2[] ToArray2XZ(this List<Vector3> points)
		{
			return null;
		}

		public static bool ExtractFirstNot<T>(this IList<T> list, T excludee, out T item)
		{
			item = default;
			return false;
		}

		public static void Add<T>(ref T[] array, T item)
		{
		}

		public static T[] Add<T>(this T[] array, T item)
		{
			return null;
		}

		public static void MoveToFront<T>(this List<T> list, T element)
		{
		}
	}
}
