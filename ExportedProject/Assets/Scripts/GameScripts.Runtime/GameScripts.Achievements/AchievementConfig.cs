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
		public string SteamName { get; private set; } = string.Empty; // [recovered] initializer from .ctor

		[field: SerializeField]
		public AchievementCondition Condition { get; private set; }

		[field: SerializeField]
		public long Threshold { get; private set; } = 1L; // [recovered] initializer from .ctor

		[field: SerializeField]
		public TicketTierId Tier { get; private set; }

		[field: SerializeField]
		public UpgradeId Upgrade { get; private set; }

		[field: SerializeField]
		public string ProgressStat { get; private set; } = string.Empty; // [recovered] initializer from .ctor

		// [recovered]
		private bool HasThreshold => Condition != AchievementCondition.RoomCleared && Condition != AchievementCondition.AllNotesRead && (uint)(Condition - AchievementCondition.VaultOpened) > 1u;

		// [recovered]
		private bool IsTierCondition => Condition == AchievementCondition.TierCleared;

		// [recovered]
		private bool IsUpgradeCondition => Condition == AchievementCondition.UpgradeLevel;
	}
}
