using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Upgrades
{
	[CreateAssetMenu(fileName = "UpgradesConfig", menuName = "Configs/UpgradesConfig")]
	public class UpgradesConfig : ConfigsContainerDictionary<UpgradeConfig, UpgradeId>
	{
		[field: SerializeField]
		public UpgradeCardConfig Root { get; private set; } = new UpgradeCardConfig();

		[field: SerializeField]
		public float PurchaseHoldDuration { get; private set; } = 0.5f;

		// [recovered]
		public UpgradeRankConfig GetRank(UpgradeRank rank)
		{
			UpgradeConfig upgradeConfig = GetConfig(rank.Id);
			return upgradeConfig.Ranks[rank.Level - 1];
		}
	}
}
