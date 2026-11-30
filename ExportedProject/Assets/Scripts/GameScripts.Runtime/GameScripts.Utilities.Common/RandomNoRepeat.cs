using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Utilities.Common
{
	public class RandomNoRepeat
	{
		private const int SaveSeparator = int.MaxValue;

		private readonly List<int> randomNumbers = new List<int>();

		private readonly List<int> cachedNumbers = new List<int>();

		// [recovered]
		public int Count => randomNumbers.Count + cachedNumbers.Count;

		// [recovered]
		public RandomNoRepeat(int itemsCount)
		{
			Constructor(itemsCount);
		}

		// [recovered]
		public RandomNoRepeat(params int[] numbers)
		{
			ConstructorNumbers(numbers);
		}

		// [recovered] fills randomNumbers with a shuffled 0..itemsCount-1
		private void Constructor(int itemsCount)
		{
			List<int> list = new List<int>(itemsCount);
			for (int i = 0; i < itemsCount; i++)
			{
				list.Add(i);
			}
			for (int j = 0; j < itemsCount; j++)
			{
				int index = Random.Range(0, list.Count);
				randomNumbers.Add(list[index]);
				list.RemoveAt(index);
			}
		}

		// [recovered]
		private void ConstructorNumbers(params int[] numbers)
		{
			List<int> list = new List<int>(numbers);
			for (int i = 0; i < numbers.Length; i++)
			{
				int index = Random.Range(0, list.Count);
				randomNumbers.Add(list[index]);
				list.RemoveAt(index);
			}
		}

		// [recovered]
		public RandomNoRepeat(int[] loadedData, int fallbackItemsCount)
		{
			if (loadedData == null)
			{
				Constructor(fallbackItemsCount);
			}
			else
			{
				LoadSaveData(loadedData);
			}
		}

		// [recovered]
		public RandomNoRepeat(int[] loadedData, params int[] numbers)
		{
			if (loadedData == null)
			{
				ConstructorNumbers(numbers);
			}
			else
			{
				LoadSaveData(loadedData);
			}
		}

		// [recovered] pops from the end; when the pool runs out, the last value goes to the bottom
		// and the used values are reshuffled on top of it, so it never repeats back-to-back
		public int GetNext()
		{
			int last = randomNumbers.Count - 1;
			int result = randomNumbers[last];
			randomNumbers.RemoveAt(last);
			if (randomNumbers.Count != 0)
			{
				cachedNumbers.Add(result);
			}
			else
			{
				randomNumbers.Add(result);
				int count = cachedNumbers.Count;
				for (int i = 0; i < count; i++)
				{
					int index = Random.Range(0, cachedNumbers.Count);
					randomNumbers.Add(cachedNumbers[index]);
					cachedNumbers.RemoveAt(index);
				}
			}
			return result;
		}

		// [recovered] randomNumbers, int.MaxValue separator, cachedNumbers
		public int[] GetSaveData()
		{
			int[] array = new int[randomNumbers.Count + 1 + cachedNumbers.Count];
			int n = 0;
			for (int i = 0; i < randomNumbers.Count; i++)
			{
				array[n++] = randomNumbers[i];
			}
			array[n++] = SaveSeparator;
			for (int j = 0; j < cachedNumbers.Count; j++)
			{
				array[n++] = cachedNumbers[j];
			}
			return array;
		}

		// [recovered]
		public void LoadSaveData(int[] data)
		{
			if (data == null)
			{
				return;
			}
			randomNumbers.Clear();
			cachedNumbers.Clear();
			bool cached = false;
			for (int i = 0; i < data.Length; i++)
			{
				if (data[i] == SaveSeparator)
				{
					cached = true;
					continue;
				}
				(cached ? cachedNumbers : randomNumbers).Add(data[i]);
			}
		}
	}
}
