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

		// [recovered]
		public CurrenciesData()
		{
			CurrenciesList = new List<CurrencyData>();
			foreach (CurrencyId id in (CurrencyId[])Enum.GetValues(typeof(CurrencyId)))
			{
				CurrenciesList.Add(new CurrencyData(id, 0uL));
			}
		}

		// [recovered]
		public CurrencyData GetCurrencyData(CurrencyId currencyId)
		{
			for (int i = 0; i < CurrenciesList.Count; i++)
			{
				if (CurrenciesList[i].Id == currencyId)
				{
					return CurrenciesList[i];
				}
			}
			return null;
		}
	}
}
