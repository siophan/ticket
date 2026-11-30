using System;
using System.Collections.Generic;
using System.Linq;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.FlyingItemsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.UI.AttractableParticlesUI;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.Services.CurrencyService
{
	public class CurrencyService : ICurrencyService, IService, IInjectable
	{
		private readonly Dictionary<CurrencyId, GameScripts.Currency.Common.Currency> currencies = new Dictionary<CurrencyId, GameScripts.Currency.Common.Currency>();

		private IPlayerProgressService playerProgressService;

		private IConfigsProvider configsProvider;

		private IUIService uiService;

		private IFlyingItemsFactory flyingItemsFactory;

		// [recovered]
		public GameScripts.Currency.Common.Currency GetCurrency(CurrencyId id)
		{
			if (currencies.TryGetValue(id, out GameScripts.Currency.Common.Currency currency))
			{
				return currency;
			}
			throw new ArgumentOutOfRangeException("id", id, null);
		}

		// [recovered]
		public bool TryGetCurrency(CurrencyId id, out GameScripts.Currency.Common.Currency currency)
		{
			if (currencies.TryGetValue(id, out GameScripts.Currency.Common.Currency value))
			{
				currency = value;
				return true;
			}
			currency = null;
			return false;
		}

		// [recovered]
		public Price GetBalance()
		{
			return new Price(currencies.Values.ToArray());
		}

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IUIService uiFactory, IConfigsProvider configsProvider, IFlyingItemsFactory flyingItemsFactory)
		{
			this.configsProvider = configsProvider;
			uiService = uiFactory;
			this.playerProgressService = playerProgressService;
			this.flyingItemsFactory = flyingItemsFactory;
		}

		// [recovered]
		public void Initialize()
		{
			InitializeCurrencies();
			TryAddInitialMoney();

			void InitializeCurrencies()
			{
				List<CurrencyData> currenciesList = playerProgressService.PlayerProgress.Currencies.CurrenciesList;
				for (int i = 0; i < currenciesList.Count; i++)
				{
					CurrencyData currencyData = currenciesList[i];
					currencies.Add(currencyData.Id, new GameScripts.Currency.Common.Currency(currencyData));
				}
			}

			void TryAddInitialMoney()
			{
				if (playerProgressService.PlayerProgress.Currencies.IsInitialMoneyApplied)
				{
					return;
				}
				playerProgressService.PlayerProgress.Currencies.IsInitialMoneyApplied = true;
				foreach (CurrencyConfig config in configsProvider.GetConfig<CurrenciesConfig>().Configs.Values)
				{
					GetCurrency(config.Id).Add(config.InitialAmount);
				}
			}
		}

		// [recovered]
		public void ResetBalancesToInitial()
		{
			foreach (CurrencyConfig config in configsProvider.GetConfig<CurrenciesConfig>().Configs.Values)
			{
				if (TryGetCurrency(config.Id, out GameScripts.Currency.Common.Currency currency))
				{
					currency.Set(config.InitialAmount);
				}
			}
			playerProgressService.Save();
		}

		// [recovered]
		public void IncreaseBalance(Price reward)
		{
			for (int i = 0; i < reward.Currencies.Count; i++)
			{
				GameScripts.Currency.Common.Currency currency = reward.Currencies[i];
				GetCurrency(currency.Id).Add(currency.Amount);
			}
		}

		// [recovered]
		public void IncreaseBalance(Price reward, Vector3 particlesFromWorldPosition)
		{
			for (int i = 0; i < reward.Currencies.Count; i++)
			{
				GameScripts.Currency.Common.Currency currency = reward.Currencies[i];
				IncreaseBalance(currency.Id, currency.Amount, particlesFromWorldPosition);
			}
			SpawnRewardFlyingItem(reward, particlesFromWorldPosition);
		}

		// [recovered]
		public void IncreaseBalance(GameScripts.Currency.Common.Currency currency, Vector3 fromWorldPosition)
		{
			IncreaseBalance(currency.Id, currency.Amount, fromWorldPosition);
		}

		// [recovered]
		public void IncreaseBalance(CurrencyId currencyId, ulong amount, Vector3 fromWorldPosition)
		{
			GetCurrency(currencyId).Add(amount);
			PlayAttractableParticles(currencyId, amount, fromWorldPosition);
		}

		// [recovered]
		public void IncreaseBalance(GameScripts.Currency.Common.Currency currency)
		{
			GetCurrency(currency.Id).Add(currency.Amount);
		}

		// [recovered]
		public void IncreaseBalance(CurrencyId currencyId, ulong amount)
		{
			GetCurrency(currencyId).Add(amount);
		}

		// [recovered]
		public void ApplyOperations(PriceOperations priceOperations)
		{
			for (int i = 0; i < priceOperations.Operations.Count; i++)
			{
				PriceOperations.PriceOperation operation = priceOperations.Operations[i];
				GameScripts.Currency.Common.Currency currency = GetCurrency(operation.Id);
				ulong increase;
				switch (operation.Operation)
				{
				case PriceOperations.PriceOperation.OperationType.Add:
					currency.Add(operation.Value);
					break;
				case PriceOperations.PriceOperation.OperationType.Subtract:
					currency.Reduce(operation.Value);
					break;
				case PriceOperations.PriceOperation.OperationType.Multiply:
					currency.Multiply(operation.Value, out increase);
					break;
				case PriceOperations.PriceOperation.OperationType.Divide:
					currency.Divide(operation.Value, out increase);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// [recovered]
		public void ApplyOperations(PriceOperations priceOperations, Vector3 fromWorldPosition)
		{
			for (int i = 0; i < priceOperations.Operations.Count; i++)
			{
				PriceOperations.PriceOperation operation = priceOperations.Operations[i];
				GameScripts.Currency.Common.Currency currency = GetCurrency(operation.Id);
				switch (operation.Operation)
				{
				case PriceOperations.PriceOperation.OperationType.Add:
					IncreaseBalance(operation.Id, operation.Value, fromWorldPosition);
					break;
				case PriceOperations.PriceOperation.OperationType.Subtract:
					currency.Reduce(operation.Value);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// [recovered]
		public void ReduceBalance(Price price)
		{
			for (int i = 0; i < price.Currencies.Count; i++)
			{
				GameScripts.Currency.Common.Currency currency = GetCurrency(price.Currencies[i].Id);
				if (currency != null)
				{
					currency.Reduce(price.Currencies[i].Amount);
				}
			}
		}

		// [recovered]
		public void ReduceBalance(GameScripts.Currency.Common.Currency currency)
		{
			GameScripts.Currency.Common.Currency balance = GetCurrency(currency.Id);
			if (balance != null)
			{
				balance.Reduce(currency.Amount);
			}
		}

		// [recovered]
		public bool CanBuy(Price price)
		{
			return GetBalance() >= price;
		}

		// [recovered]
		private void SpawnRewardFlyingItem(Price reward, Vector3 fromWorldPosition)
		{
			if (!reward.IsEmpty)
			{
				flyingItemsFactory.SpawnFlyingItem(FlyingItemId.Reward, fromWorldPosition, reward);
			}
		}

		// [recovered]
		private void PlayAttractableParticles(CurrencyId currencyId, ulong amount, Vector3 fromWorldPosition)
		{
			CurrencyAttractableParticlesPlayer particlesPlayer = uiService.GetUIElementSync<CurrencyAttractableParticlesPlayer>(UIElementId.AttractableParticlesSystemPlayer);
			if (!(particlesPlayer == null))
			{
				particlesPlayer.GetAttractableParticlesSystem(currencyId).Play(fromWorldPosition, GetAttractableParticlesAmount(amount));
			}
		}

		// [recovered]
		private int GetAttractableParticlesAmount(ulong amount)
		{
			return (int)Math.Min(amount, 25uL);
		}
	}
}
