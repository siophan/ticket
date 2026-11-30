using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class RandomExtensions
	{
		// [recovered] up to 100 attempts; points on the XZ plane (y = 0)
		public static List<Vector3> GenerateNonOverlappingPoints(int minPointsCount, Vector2 localBoundX, Vector2 localBoundZ, float minRadius)
		{
			List<Vector3> list = new List<Vector3>();
			int attempts = 0;
			while (true)
			{
				float x = Random.Range(localBoundX.x, localBoundX.y);
				float z = Random.Range(localBoundZ.x, localBoundZ.y);
				Vector3 candidate = new Vector3(x, 0f, z);
				bool overlaps = false;
				for (int i = 0; i < list.Count; i++)
				{
					if (Vector3.Distance(candidate, list[i]) < minRadius + minRadius)
					{
						overlaps = true;
						break;
					}
				}
				if (!overlaps)
				{
					list.Add(candidate);
					if (list.Count == minPointsCount)
					{
						return list;
					}
				}
				attempts++;
				if (attempts >= 100)
				{
					return list;
				}
			}
		}

		// [recovered]
		public static T RandomFrom<T>(params T[] from)
		{
			return from[Random.Range(0, from.Length)];
		}

		// [recovered]
		public static Vector2 GetRandomPointOnCircle(Vector2 center, float radius, float angle)
		{
			return new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad) * radius + center.x, Mathf.Sin(angle * Mathf.Deg2Rad) * radius + center.y);
		}

		// [recovered] random direction in the XY plane (Vector3.up rotated around Vector3.forward)
		public static Vector3 RandomAround(Vector3 center, float minDist, float maxDist)
		{
			Vector3 direction = Quaternion.AngleAxis(Random.Range(0f, 360f), Vector3.forward) * Vector3.up;
			return center + direction * Random.Range(minDist, maxDist);
		}

		// [recovered]
		public static int RandomInvert()
		{
			if (Random.value < 0.5f)
			{
				return -1;
			}
			return 1;
		}

		// [recovered] weighted pick by IRandom.Probability (System.Random roulette); falls back to the last item
		public static T ReturnRandom<T>(this List<T> items) where T : IRandom
		{
			if (items.Count <= 0)
			{
				return default(T);
			}
			System.Random random = new System.Random();
			List<float> probabilities = new List<float>(items.Count);
			float total = 0f;
			for (int i = 0; i < items.Count; i++)
			{
				probabilities.Add(items[i].Probability);
				total += items[i].Probability;
			}
			int index = probabilities.Count - 1;
			float roll = (float)random.NextDouble() * total;
			for (int j = 0; j < probabilities.Count; j++)
			{
				if (probabilities[j] > roll)
				{
					index = j;
					break;
				}
				roll -= probabilities[j];
			}
			return items[index];
		}

		// [recovered:inferred] shared-generic disassembly: one roll for all picks, the picked weight is removed
		// from the weight list but not from items (as in the original; unused by the game)
		public static List<T> ReturnRandom<T>(this List<T> items, int numberToSelect) where T : IRandom
		{
			System.Random random = new System.Random();
			List<float> probabilities = new List<float>(items.Count);
			List<T> result = new List<T>(numberToSelect);
			float total = 0f;
			for (int i = 0; i < items.Count; i++)
			{
				probabilities.Add(items[i].Probability);
				total += items[i].Probability;
			}
			int index = probabilities.Count - 1;
			float roll = (float)random.NextDouble() * total;
			for (int k = 0; k < numberToSelect; k++)
			{
				for (int j = 0; j < probabilities.Count; j++)
				{
					if (probabilities[j] > roll)
					{
						index = j;
						break;
					}
					roll -= probabilities[j];
				}
				probabilities.Remove(probabilities[index]);
				result.Add(items[index]);
			}
			return result;
		}

		// [recovered:inferred] copy list, weighted pick, remove picked item, repeat
		public static List<T> ReturnRandomNoRepeat<T>(this List<T> items, int numberToSelect) where T : IRandom
		{
			List<T> pool = new List<T>(items);
			List<T> result = new List<T>(numberToSelect);
			for (int i = 0; i < numberToSelect && pool.Count > 0; i++)
			{
				T item = pool.ReturnRandom();
				result.Add(item);
				pool.Remove(item);
			}
			return result;
		}

		// [recovered]
		public static T PeekRandom<T>(this List<T> items)
		{
			return items[Random.Range(0, items.Count)];
		}
	}
}
