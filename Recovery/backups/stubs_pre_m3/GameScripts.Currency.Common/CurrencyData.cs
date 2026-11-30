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

		public CurrencyData(CurrencyId id, ulong amount)
		{
		}
	}
}
