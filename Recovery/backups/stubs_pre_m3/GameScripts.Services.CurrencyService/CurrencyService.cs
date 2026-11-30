using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.FlyingItemsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.Services.CurrencyService
{
	public class CurrencyService : ICurrencyService, IService, IInjectable
	{
		private readonly Dictionary<CurrencyId, GameScripts.Currency.Common.Currency> currencies;

		private IPlayerProgressService playerProgressService;

		private IConfigsProvider configsProvider;

		private IUIService uiService;

		private IFlyingItemsFactory flyingItemsFactory;

		public GameScripts.Currency.Common.Currency GetCurrency(CurrencyId id)
		{
			return null;
		}

		public bool TryGetCurrency(CurrencyId id, out GameScripts.Currency.Common.Currency currency)
		{
			currency = null;
			return false;
		}

		public Price GetBalance()
		{
			return null;
		}

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IUIService uiFactory, IConfigsProvider configsProvider, IFlyingItemsFactory flyingItemsFactory)
		{
		}

		public void Initialize()
		{
		}

		public void ResetBalancesToInitial()
		{
		}

		public void IncreaseBalance(Price reward)
		{
		}

		public void IncreaseBalance(Price reward, Vector3 particlesFromWorldPosition)
		{
		}

		public void IncreaseBalance(GameScripts.Currency.Common.Currency currency, Vector3 fromWorldPosition)
		{
		}

		public void IncreaseBalance(CurrencyId currencyId, ulong amount, Vector3 fromWorldPosition)
		{
		}

		public void IncreaseBalance(GameScripts.Currency.Common.Currency currency)
		{
		}

		public void IncreaseBalance(CurrencyId currencyId, ulong amount)
		{
		}

		public void ApplyOperations(PriceOperations priceOperations)
		{
		}

		public void ApplyOperations(PriceOperations priceOperations, Vector3 fromWorldPosition)
		{
		}

		public void ReduceBalance(Price price)
		{
		}

		public void ReduceBalance(GameScripts.Currency.Common.Currency currency)
		{
		}

		public bool CanBuy(Price price)
		{
			return false;
		}

		private void SpawnRewardFlyingItem(Price reward, Vector3 fromWorldPosition)
		{
		}

		private void PlayAttractableParticles(CurrencyId currencyId, ulong amount, Vector3 fromWorldPosition)
		{
		}

		private int GetAttractableParticlesAmount(ulong amount)
		{
			return 0;
		}
	}
}
