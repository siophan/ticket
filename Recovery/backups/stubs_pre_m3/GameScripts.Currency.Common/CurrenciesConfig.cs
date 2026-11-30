using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[CreateAssetMenu(fileName = "CurrenciesConfig", menuName = "Configs/Currency/CurrenciesConfig")]
	public class CurrenciesConfig : ConfigsContainerDictionary<CurrencyConfig, CurrencyId>
	{
		public static int GetTextSpriteIndex(CurrencyId currencyId)
		{
			return 0;
		}
	}
}
