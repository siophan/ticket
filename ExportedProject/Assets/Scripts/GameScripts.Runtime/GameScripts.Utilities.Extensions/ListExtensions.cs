using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class ListExtensions
	{
		// [recovered] per-axis tolerance
		public static bool ContainsApproximate(this List<Vector2> list, Vector2 item, float e = 0.001f)
		{
			for (int i = 0; i < list.Count; i++)
			{
				Vector2 point = list[i];
				if (Mathf.Abs(point.x - item.x) <= e && Mathf.Abs(point.y - item.y) <= e)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public static bool ContainsAll<T>(this IList<T> source, IList<T> values)
		{
			return values.All(source.Contains);
		}

		// [recovered:inferred] count guard reconstructed from the disassembly; each value consumes one match
		public static bool ContainsAllWithoutRepetition<T>(this List<T> source, List<T> values)
		{
			if (source == null || values == null)
			{
				return false;
			}
			if (source.Count < values.Count)
			{
				return false;
			}
			List<T> remaining = new List<T>(source);
			for (int i = 0; i < values.Count; i++)
			{
				T value = values[i];
				if (!remaining.Contains(value))
				{
					return false;
				}
				remaining.Remove(value);
			}
			return true;
		}

		// [recovered:inferred] "{index}: item" per element, separated by separator (new line when empty)
		public static string ListToString<T>(this IList<T> list, string separator = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				stringBuilder.Append(string.Format("{0}: ", i)).Append(list[i]);
				stringBuilder.Append(string.IsNullOrEmpty(separator) ? Environment.NewLine : separator);
			}
			return stringBuilder.ToString();
		}

		// [recovered] UnityEngine.Random Fisher-Yates
		public static void Shuffle<T>(this IList<T> list)
		{
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				int j = UnityEngine.Random.Range(i, count);
				T temp = list[j];
				T current = list[i];
				list[i] = temp;
				list[j] = current;
			}
		}

		// [recovered] System.Random Fisher-Yates
		public static void Shuffle<T>(this T[] array)
		{
			System.Random random = new System.Random();
			int n = array.Length;
			while (n > 1)
			{
				int k = random.Next(n--);
				T temp = array[n];
				array[n] = array[k];
				array[k] = temp;
			}
		}

		// [recovered]
		public static T GetClosest<T>(this IList<T> objects, Vector3 target) where T : Component
		{
			return objects.GetClosest(target, (T x) => x.transform.position, null);
		}

		// [recovered]
		public static T GetClosest<T>(this IList<T> objects, Vector3 target, Func<T, Vector3> itemPosition) where T : class
		{
			return objects.GetClosest(target, itemPosition, null);
		}

		// [recovered]
		public static T GetClosest<T>(this IList<T> objects, Vector3 target, Predicate<T> skipIf) where T : Component
		{
			return objects.GetClosest(target, (T x) => x.transform.position, skipIf);
		}

		// [recovered] squared distance; null when nothing qualifies
		public static T GetClosest<T>(this IList<T> objects, Vector3 target, Func<T, Vector3> itemPosition, Predicate<T> skipIf) where T : class
		{
			float minSqrDistance = float.MaxValue;
			int closestIndex = -1;
			for (int i = 0; i < objects.Count; i++)
			{
				T item = objects[i];
				if (skipIf != null && skipIf(item))
				{
					continue;
				}
				float sqrDistance = (itemPosition(item) - target).sqrMagnitude;
				if (sqrDistance < minSqrDistance)
				{
					minSqrDistance = sqrDistance;
					closestIndex = i;
				}
			}
			if (closestIndex == -1)
			{
				return null;
			}
			return objects[closestIndex];
		}

		// [recovered]
		public static Vector3 GetClosest(this IList<Vector3> objects, Vector3 target)
		{
			if (objects.Count <= 0)
			{
				return Vector3.zero;
			}
			return objects[objects.GetClosestIndex(target)];
		}

		// [recovered]
		public static Vector2 GetClosest(this IList<Vector2> objects, Vector2 target)
		{
			if (objects.Count <= 0)
			{
				return Vector2.zero;
			}
			int closestIndex = 0;
			float minSqrDistance = (objects[0] - target).sqrMagnitude;
			for (int i = 1; i < objects.Count; i++)
			{
				float sqrDistance = (objects[i] - target).sqrMagnitude;
				if (sqrDistance < minSqrDistance)
				{
					minSqrDistance = sqrDistance;
					closestIndex = i;
				}
			}
			return objects[closestIndex];
		}

		// [recovered] -1 for an empty list
		public static int GetClosestIndex(this IList<Vector3> objects, Vector3 target)
		{
			if (objects.Count <= 0)
			{
				return -1;
			}
			int closestIndex = 0;
			float minSqrDistance = (objects[0] - target).sqrMagnitude;
			for (int i = 1; i < objects.Count; i++)
			{
				float sqrDistance = (objects[i] - target).sqrMagnitude;
				if (sqrDistance < minSqrDistance)
				{
					minSqrDistance = sqrDistance;
					closestIndex = i;
				}
			}
			return closestIndex;
		}

		// [recovered]
		public static T GetFurthest<T>(this IList<T> objects, Vector3 target) where T : Component
		{
			float maxSqrDistance = float.MinValue;
			int furthestIndex = -1;
			for (int i = 0; i < objects.Count; i++)
			{
				float sqrDistance = (objects[i].transform.position - target).sqrMagnitude;
				if (sqrDistance > maxSqrDistance)
				{
					maxSqrDistance = sqrDistance;
					furthestIndex = i;
				}
			}
			if (furthestIndex == -1)
			{
				return null;
			}
			return objects[furthestIndex];
		}

		// [recovered:inferred] ordered -> SequenceEqual; unordered -> same count and same elements (no callers in the game)
		public static bool IsListsEqual<T>(this List<T> listA, List<T> listB, bool orderMatters = false)
		{
			if (orderMatters)
			{
				return listA.SequenceEqual(listB);
			}
			if (listA.Count != listB.Count)
			{
				return false;
			}
			return !listA.Except(listB).Any();
		}

		// [recovered]
		public static bool HasElement<T>(this IList<T> list, int index)
		{
			if (index < 0)
			{
				return false;
			}
			return index < list.Count;
		}

		// [recovered]
		public static bool ContainsDuplicates<T>(this T[] array)
		{
			HashSet<T> seen = new HashSet<T>();
			for (int i = 0; i < array.Length; i++)
			{
				if (!seen.Add(array[i]))
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public static bool ContainsDuplicates<T>(this List<T> list)
		{
			EqualityComparer<T> comparer = EqualityComparer<T>.Default;
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = i + 1; j < list.Count; j++)
				{
					if (comparer.Equals(list[i], list[j]))
					{
						return true;
					}
				}
			}
			return false;
		}

		// [recovered:inferred] later dictionaries overwrite earlier keys
		public static Dictionary<TKey, TValue> Merge<TKey, TValue>(params Dictionary<TKey, TValue>[] dictionaries)
		{
			Dictionary<TKey, TValue> result = new Dictionary<TKey, TValue>();
			foreach (Dictionary<TKey, TValue> dictionary in dictionaries)
			{
				foreach (KeyValuePair<TKey, TValue> pair in dictionary)
				{
					result[pair.Key] = pair.Value;
				}
			}
			return result;
		}

		// [recovered]
		public static bool TryAdd<T>(this List<T> list, T item)
		{
			if (list.Contains(item))
			{
				return false;
			}
			list.Add(item);
			return true;
		}

		// [recovered]
		public static TValue GetRandomValue<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
		{
			return dictionary.ElementAt(UnityEngine.Random.Range(0, dictionary.Count)).Value;
		}

		// [recovered]
		public static KeyValuePair<TKey, TValue> GetRandomKeyValuePair<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
		{
			return dictionary.ElementAt(UnityEngine.Random.Range(0, dictionary.Count));
		}

		// [recovered]
		public static List<Vector3> ToList3XZ(this List<Vector2> points)
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < points.Count; i++)
			{
				list.Add(points[i].ToVector3XZ());
			}
			return list;
		}

		// [recovered]
		public static Vector3[] ToArray3XZ(this List<Vector2> points)
		{
			Vector3[] array = new Vector3[points.Count];
			for (int i = 0; i < points.Count; i++)
			{
				array[i] = points[i].ToVector3XZ();
			}
			return array;
		}

		// [recovered]
		public static List<Vector2> ToList2XZ(this List<Vector3> points)
		{
			List<Vector2> list = new List<Vector2>();
			for (int i = 0; i < points.Count; i++)
			{
				list.Add(points[i].ToVector2XZ());
			}
			return list;
		}

		// [recovered]
		public static Vector2[] ToArray2XZ(this List<Vector3> points)
		{
			Vector2[] array = new Vector2[points.Count];
			for (int i = 0; i < points.Count; i++)
			{
				array[i] = points[i].ToVector2XZ();
			}
			return array;
		}

		// [recovered] removes and returns the first element that is not excludee
		public static bool ExtractFirstNot<T>(this IList<T> list, T excludee, out T item)
		{
			EqualityComparer<T> comparer = EqualityComparer<T>.Default;
			for (int i = 0; i < list.Count; i++)
			{
				if (!comparer.Equals(list[i], excludee))
				{
					item = list[i];
					list.RemoveAt(i);
					return true;
				}
			}
			item = default(T);
			return false;
		}

		// [recovered]
		public static void Add<T>(ref T[] array, T item)
		{
			T[] newArray = new T[array.Length + 1];
			Array.Copy(array, newArray, array.Length);
			newArray[newArray.Length - 1] = item;
			array = newArray;
		}

		// [recovered]
		public static T[] Add<T>(this T[] array, T item)
		{
			T[] newArray = new T[array.Length + 1];
			Array.Copy(array, newArray, array.Length);
			newArray[newArray.Length - 1] = item;
			return newArray;
		}

		// [recovered]
		public static void MoveToFront<T>(this List<T> list, T element)
		{
			int index = list.IndexOf(element);
			if (index > 0)
			{
				list.RemoveAt(index);
				list.Insert(0, element);
			}
		}
	}
}
