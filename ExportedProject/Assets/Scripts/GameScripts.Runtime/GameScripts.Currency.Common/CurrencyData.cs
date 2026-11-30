using System;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[Serializable]
	public class CurrencyData
	{
		[field: SerializeField]
		public CurrencyId Id { get; private set; }

		[field: SerializeField]
		public ulong Amount { get; set; }

		// [recovered]
		public CurrencyData(CurrencyId id, ulong amount)
		{
			Id = id;
			Amount = amount;
		}
	}
}
