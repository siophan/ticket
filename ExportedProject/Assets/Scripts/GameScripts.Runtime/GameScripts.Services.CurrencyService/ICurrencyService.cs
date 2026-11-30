using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using UnityEngine;

namespace GameScripts.Services.CurrencyService
{
	public interface ICurrencyService : IService, IInjectable
	{
		void Initialize();

		void ResetBalancesToInitial();

		GameScripts.Currency.Common.Currency GetCurrency(CurrencyId id);

		bool TryGetCurrency(CurrencyId id, out GameScripts.Currency.Common.Currency currency);

		Price GetBalance();

		bool CanBuy(Price price);

		void ApplyOperations(PriceOperations priceOperations);

		void ApplyOperations(PriceOperations priceOperations, Vector3 fromWorldPosition);

		void IncreaseBalance(GameScripts.Currency.Common.Currency currency);

		void IncreaseBalance(CurrencyId currencyId, ulong amount);

		void IncreaseBalance(Price reward);

		void IncreaseBalance(Price reward, Vector3 particlesFromWorldPosition);

		void ReduceBalance(Price price);

		void ReduceBalance(GameScripts.Currency.Common.Currency currency);
	}
}
