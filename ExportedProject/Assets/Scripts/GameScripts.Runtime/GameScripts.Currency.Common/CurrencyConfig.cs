using System;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[Serializable]
	public class CurrencyConfig : IConfig
	{
		[field: SerializeField]
		public CurrencyId Id { get; private set; }

		[field: SerializeField]
		public ulong InitialAmount { get; private set; }

		[field: SerializeField]
		public Sprite Icon { get; private set; }

		[field: SerializeField]
		public bool VisibleInViews { get; private set; } = true;
	}
}
