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
		public UpgradeRankConfig[] Ranks { get; private set; }

		public int MaxLevel => 0;

		public UpgradeRankConfig GetRank(int level)
		{
			return null;
		}
	}
}
