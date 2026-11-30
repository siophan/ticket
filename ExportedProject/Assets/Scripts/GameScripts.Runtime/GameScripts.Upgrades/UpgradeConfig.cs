using System;
using UnityEngine;

namespace GameScripts.Upgrades
{
	[Serializable]
	public class UpgradeConfig
	{
		[field: SerializeField]
		public UpgradeId Id { get; private set; }

		[field: SerializeField]
		public UpgradeRankConfig[] Ranks { get; private set; } = Array.Empty<UpgradeRankConfig>();

		// [recovered]
		public int MaxLevel => Ranks.Length;

		// [recovered]
		public UpgradeRankConfig GetRank(int level)
		{
			return Ranks[level - 1];
		}
	}
}
