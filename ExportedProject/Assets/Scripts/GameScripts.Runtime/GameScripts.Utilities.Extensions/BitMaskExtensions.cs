namespace GameScripts.Utilities.Extensions
{
	public static class BitMaskExtensions
	{
		// [recovered]
		public static bool IsMoreThatOneBitSet(this int mask)
		{
			return (mask & (mask - 1)) != 0;
		}
	}
}
