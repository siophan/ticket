using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.PlayerProgressService;

namespace GameScripts.Upgrades
{
	public class UpgradesService : IUpgradesService, IService, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private ICurrencyService currencyService;

		private UpgradesConfig config;

		private bool isDemo;

		[CompilerGenerated]
		private Action<UpgradeRank> m_OnPurchased;

		public bool ArePurchasesFree { get; private set; }

		public event Action<UpgradeRank> OnPurchased
		{
			[CompilerGenerated]
			add
			{
				m_OnPurchased = (Action<UpgradeRank>)Delegate.Combine(m_OnPurchased, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnPurchased = (Action<UpgradeRank>)Delegate.Remove(m_OnPurchased, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, ICurrencyService currencyService)
		{
			this.playerProgressService = playerProgressService;
			this.currencyService = currencyService;
			config = configsProvider.GetConfig<UpgradesConfig>();
			isDemo = configsProvider.GetConfig<GameConfig>().IsDemo;
		}

		// [recovered]
		public int GetLevel(UpgradeId id)
		{
			int level = playerProgressService.PlayerProgress.Upgrades.GetLevel(id);
			int maxLevel = GetMaxLevel(id);
			if (level >= maxLevel)
			{
				level = maxLevel;
			}
			return level;
		}

		// [recovered]
		public float GetValue(UpgradeId id, float baseValue)
		{
			int level = GetLevel(id);
			if (level > 0)
			{
				return config.GetConfig(id).Ranks[level - 1].Value;
			}
			return baseValue;
		}

		// [recovered]
		public UpgradeRankState GetState(UpgradeRank rank)
		{
			if (GetLevel(rank.Id) >= rank.Level)
			{
				return UpgradeRankState.Owned;
			}
			UpgradeRankConfig rankConfig = config.GetRank(rank);
			if (isDemo && !rankConfig.IsInDemo)
			{
				return UpgradeRankState.FullGame;
			}
			if (!rankConfig.IsForSale)
			{
				return UpgradeRankState.NotForSale;
			}
			if (!AreRequirementsOwned(rank, rankConfig))
			{
				return UpgradeRankState.Locked;
			}
			return UpgradeRankState.OnSale;
		}

		// [recovered]
		public bool IsAffordable(UpgradeRank rank)
		{
			if (ArePurchasesFree)
			{
				return true;
			}
			GameScripts.Currency.Common.Price price = config.GetRank(rank).Price;
			for (int i = 0; i < price.Currencies.Count; i++)
			{
				GameScripts.Currency.Common.Currency required = price.Currencies[i];
				GameScripts.Currency.Common.Currency balance = currencyService.GetCurrency(required.Id);
				if (balance.Amount < required.Amount)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		public bool CanPurchase(UpgradeRank rank)
		{
			if (GetLevel(rank.Id) >= rank.Level)
			{
				return false;
			}
			UpgradeRankConfig rankConfig = config.GetRank(rank);
			if ((isDemo && !rankConfig.IsInDemo) || !rankConfig.IsForSale)
			{
				return false;
			}
			if (!AreRequirementsOwned(rank, rankConfig))
			{
				return false;
			}
			return IsAffordable(rank);
		}

		// [recovered]
		public int CountPurchasable()
		{
			int count = 0;
			foreach (KeyValuePair<UpgradeId, UpgradeConfig> pair in config.Configs)
			{
				for (int level = 1; level <= pair.Value.Ranks.Length; level++)
				{
					if (CanPurchase(new UpgradeRank(pair.Key, level)))
					{
						count++;
					}
				}
			}
			return count;
		}

		// [recovered]
		public void Purchase(UpgradeRank rank)
		{
			if (!CanPurchase(rank))
			{
				return;
			}
			if (!ArePurchasesFree)
			{
				UpgradeRankConfig rankConfig = config.GetRank(rank);
				currencyService.ReduceBalance(rankConfig.Price);
				playerProgressService.PlayerProgress.Stats.CountSpent(rankConfig.Price);
			}
			playerProgressService.PlayerProgress.Upgrades.SetLevel(rank.Id, rank.Level);
			playerProgressService.Save();
			m_OnPurchased?.Invoke(rank);
		}

		// [recovered]
		public void GetMissingRequirements(UpgradeRank rank, List<UpgradeRank> missing)
		{
			if (rank.Level > 1 && GetLevel(rank.Id) < rank.Level - 1)
			{
				missing.Add(new UpgradeRank(rank.Id, rank.Level - 1));
			}
			UpgradeRankConfig rankConfig = config.GetRank(rank);
			UpgradeRank[] requires = rankConfig.Requires;
			for (int i = 0; i < requires.Length; i++)
			{
				if (GetLevel(requires[i].Id) < requires[i].Level)
				{
					missing.Add(requires[i]);
				}
			}
		}

		// [recovered]
		public void EnableFreePurchases()
		{
			ArePurchasesFree = true;
		}

		// [recovered]
		public void DisableFreePurchases()
		{
			ArePurchasesFree = false;
		}

		// [recovered]
		private bool AreRequirementsOwned(UpgradeRank rank, UpgradeRankConfig rankConfig)
		{
			if (GetLevel(rank.Id) < rank.Level - 1)
			{
				return false;
			}
			UpgradeRank[] requires = rankConfig.Requires;
			for (int i = 0; i < requires.Length; i++)
			{
				if (GetLevel(requires[i].Id) < requires[i].Level)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		private bool IsOwned(UpgradeRank rank)
		{
			return GetLevel(rank.Id) >= rank.Level;
		}

		// [recovered]
		private int GetMaxLevel(UpgradeId id)
		{
			if (!config.Contains(id))
			{
				return 0;
			}
			return config.GetConfig(id).Ranks.Length;
		}
	}
}
