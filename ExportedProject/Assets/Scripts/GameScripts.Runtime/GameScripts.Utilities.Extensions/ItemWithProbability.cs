namespace GameScripts.Utilities.Extensions
{
	public class ItemWithProbability<T> : IRandom
	{
		public T Item { get; set; }

		public float Probability { get; set; }

		// [recovered]
		public ItemWithProbability(T item, float probability)
		{
			Item = item;
			Probability = probability;
		}
	}
}
