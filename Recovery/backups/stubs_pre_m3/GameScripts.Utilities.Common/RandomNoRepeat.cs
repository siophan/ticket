using System.Collections.Generic;

namespace GameScripts.Utilities.Common
{
	public class RandomNoRepeat
	{
		private readonly List<int> randomNumbers;

		private readonly List<int> cachedNumbers;

		public int Count => 0;

		public RandomNoRepeat(int itemsCount)
		{
		}

		public RandomNoRepeat(params int[] numbers)
		{
		}

		private void Constructor(int itemsCount)
		{
		}

		private void ConstructorNumbers(params int[] numbers)
		{
		}

		public RandomNoRepeat(int[] loadedData, int fallbackItemsCount)
		{
		}

		public RandomNoRepeat(int[] loadedData, params int[] numbers)
		{
		}

		public int GetNext()
		{
			return 0;
		}

		public int[] GetSaveData()
		{
			return null;
		}

		public void LoadSaveData(int[] data)
		{
		}
	}
}
