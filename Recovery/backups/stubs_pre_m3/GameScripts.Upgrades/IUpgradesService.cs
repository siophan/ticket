using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Upgrades
{
	public interface IUpgradesService : IService, IInjectable
	{
		bool ArePurchasesFree { get; }

		event Action<UpgradeRank> OnPurchased;

		int GetLevel(UpgradeId id);

		float GetValue(UpgradeId id, float baseValue);

		UpgradeRankState GetState(UpgradeRank rank);

		bool IsAffordable(UpgradeRank rank);

		bool CanPurchase(UpgradeRank rank);

		int CountPurchasable();

		void Purchase(UpgradeRank rank);

		void GetMissingRequirements(UpgradeRank rank, List<UpgradeRank> missing);

		void EnableFreePurchases();

		void DisableFreePurchases();
	}
}
