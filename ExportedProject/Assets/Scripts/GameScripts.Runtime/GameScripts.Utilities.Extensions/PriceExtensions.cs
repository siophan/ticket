using GameScripts.Currency.Common;
using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class PriceExtensions
	{
		// [recovered]
		public static Price Lerp(Price a, Price b, float t)
		{
			return a + (b - a) * Mathf.Clamp01(t);
		}
	}
}
