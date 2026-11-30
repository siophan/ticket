using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[Serializable]
	public class CurrenciesData
	{
		[field: SerializeField]
		public List<CurrencyData> CurrenciesList { get; private set; }

		[field: SerializeField]
		public bool IsInitialMoneyApplied { get; set; }

		public CurrencyData GetCurrencyData(CurrencyId currencyId)
		{
			return null;
		}
	}
}
