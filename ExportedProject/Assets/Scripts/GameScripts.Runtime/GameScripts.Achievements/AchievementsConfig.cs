using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Achievements
{
	[CreateAssetMenu(fileName = "AchievementsConfig", menuName = "Configs/AchievementsConfig")]
	public class AchievementsConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float CheckInterval { get; private set; } = 1f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public List<AchievementConfig> Achievements { get; private set; } = new List<AchievementConfig>(); // [recovered] initializer from .ctor
	}
}
