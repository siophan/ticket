using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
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

			// [recovered] percent constant at 182F53730 read as 0.01 (Percent is in percent units) [recovered:inferred]
			public ulong Value
			{
				get
				{
					Initialize();
					if (AmountType == OperationAmountType.PercentFromPlayersCurrencyAmount && currencyService.TryGetCurrency(Id, out GameScripts.Currency.Common.Currency currency))
					{
						ulong fromBalance = (ulong)((double)currency.Data.Amount * Percent * 0.01);
						if (fromBalance > value)
						{
							return fromBalance;
						}
						return value;
					}
					if (AmountType == OperationAmountType.AddPercentFromPlayersCurrencyAmount && currencyService.TryGetCurrency(Id, out GameScripts.Currency.Common.Currency currency2))
					{
						ulong fromBalance2 = (ulong)((double)currency2.Data.Amount * Percent * 0.01);
						return fromBalance2 + value;
					}
					return value;
				}
			}

			// [recovered]
			public bool IsPositive => Operation == OperationType.Add || Operation == OperationType.Multiply;

			// [recovered]
			[Inject]
			private void Construct(ICurrencyService currencyService)
			{
				this.currencyService = currencyService;
			}

			// [recovered]
			private void Initialize()
			{
				if (!isInitialized)
				{
					isInitialized = true;
					ServicesInjector.Inject(this, InjectionMethod.Class);
				}
			}
		}

		[field: SerializeField]
		public List<PriceOperation> Operations { get; private set; } = new List<PriceOperation>();
	}
}
