using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Upgrades
{
	[CreateAssetMenu(fileName = "UpgradesConfig", menuName = "Configs/UpgradesConfig")]
	public class UpgradesConfig : ConfigsContainerDictionary<UpgradeConfig, UpgradeId>
	{
		[field: SerializeField]
		public UpgradeCardConfig Root { get; private set; }

		[field: SerializeField]
		public float PurchaseHoldDuration { get; private set; }

		public UpgradeRankConfig GetRank(UpgradeRank rank)
		{
			return null;
		}
	}
}
