using System;
using GameScripts.TicketTiers;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Achievements
{
	[Serializable]
	public class AchievementConfig
	{
		[field: SerializeField]
		public string SteamName { get; private set; }

		[field: SerializeField]
		public AchievementCondition Condition { get; private set; }

		[field: SerializeField]
		public long Threshold { get; private set; }

		[field: SerializeField]
		public TicketTierId Tier { get; private set; }

		[field: SerializeField]
		public UpgradeId Upgrade { get; private set; }

		[field: SerializeField]
		public string ProgressStat { get; private set; }

		private bool HasThreshold => false;

		private bool IsTierCondition => false;

		private bool IsUpgradeCondition => false;
	}
}
