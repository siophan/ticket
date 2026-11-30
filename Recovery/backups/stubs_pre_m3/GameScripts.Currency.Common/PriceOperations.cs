using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.CurrencyService;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	[Serializable]
	public class PriceOperations
	{
		[Serializable]
		public class PriceOperation : IInjectable
		{
			public enum OperationType
			{
				Add,
				Subtract,
				Multiply,
				Divide
			}

			public enum OperationAmountType
			{
				Value,
				PercentFromAllCurrentUpgradesPrice,
				AddPercentFromAllCurrentUpgradesPrice,
				PercentFromPlayersCurrencyAmount,
				AddPercentFromPlayersCurrencyAmount
			}

			[SerializeField]
			private ulong value;

			private bool isInitialized;

			private ICurrencyService currencyService;

			[field: SerializeField]
			public CurrencyId Id { get; private set; }

			[field: SerializeField]
			private OperationAmountType AmountType { get; set; }

			[field: SerializeField]
			[field: Unit(Units.Percent)]
			private double Percent { get; set; }

			[field: SerializeField]
			public OperationType Operation { get; private set; }

			public ulong Value => 0uL;

			public bool IsPositive => false;

			[Inject]
			private void Construct(ICurrencyService currencyService)
			{
			}

			private void Initialize()
			{
			}
		}

		[field: SerializeField]
		public List<PriceOperation> Operations { get; private set; }
	}
}
