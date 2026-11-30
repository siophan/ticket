using System;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[CreateAssetMenu(fileName = "CurrenciesConfig", menuName = "Configs/Currency/CurrenciesConfig")]
	public class CurrenciesConfig : ConfigsContainerDictionary<CurrencyConfig, CurrencyId>
	{
		// [recovered]
		public static int GetTextSpriteIndex(CurrencyId currencyId)
		{
			switch (currencyId)
			{
			case CurrencyId.Bills:
				return 0;
			case CurrencyId.Gems:
				return 1;
			case CurrencyId.Experience:
				return 2;
			default:
				throw new ArgumentOutOfRangeException("currencyId", currencyId, null);
			}
		}
	}
}
