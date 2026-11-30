using GameScripts.Currency.Common;

namespace GameScripts.Utilities.Extensions;

public static class PriceExtensions
{
	public static Price Lerp(Price a, Price b, float t)
	{
		//IL_001a: Invalid comparison between I4 and F4
		//IL_0029: Expected F4, but got I4
		Price price = b - a;
		bool flag = 0f > t;
		float num = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > t);
			num = 1f;
			if (!flag2)
			{
				num = t;
			}
		}
		Price price2 = price * num;
		return a + price2;
	}
}
