using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, ICurrencyService currencyService)
		{
		}

		public int GetLevel(UpgradeId id)
		{
			return 0;
		}

		public float GetValue(UpgradeId id, float baseValue)
		{
			return 0f;
		}

		public UpgradeRankState GetState(UpgradeRank rank)
		{
			return UpgradeRankState.Owned;
		}

		public bool IsAffordable(UpgradeRank rank)
		{
			return false;
		}

		public bool CanPurchase(UpgradeRank rank)
		{
			return false;
		}

		public int CountPurchasable()
		{
			return 0;
		}

		public void Purchase(UpgradeRank rank)
		{
		}

		public void GetMissingRequirements(UpgradeRank rank, List<UpgradeRank> missing)
		{
		}

		public void EnableFreePurchases()
		{
		}

		public void DisableFreePurchases()
		{
		}

		private bool AreRequirementsOwned(UpgradeRank rank, UpgradeRankConfig rankConfig)
		{
			return false;
		}

		private bool IsOwned(UpgradeRank rank)
		{
			return false;
		}

		private int GetMaxLevel(UpgradeId id)
		{
			return 0;
		}
	}
}
