using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Levels
{
	[CreateAssetMenu(fileName = "LevelsConfig", menuName = "Configs/Levels/LevelsConfig")]
	public class LevelsConfig : ConfigsContainerDictionary<LevelConfig, LevelId>
	{
		private readonly List<int> precalculatedRandomLevelIndices;

		private int lastPrecalculatedRandomLevelIndex;

		[field: SerializeField]
		public List<LevelId> StartingLevels { get; private set; }

		[field: SerializeField]
		public List<LevelId> RandomLevels { get; private set; }

		public int StartingLevelsCount => 0;

		public int RandomLevelsCount => 0;

		public bool IsEmpty => false;

		private void OnEnable()
		{
		}

		public bool TryGetLevelToSpawnConfig(int levelIndex, out LevelConfig levelConfig)
		{
			levelConfig = null;
			return false;
		}

		public bool TryGetStartingLevelToSpawnConfig(int startingLevelIndex, out LevelConfig levelConfig)
		{
			levelConfig = null;
			return false;
		}

		public bool TryGetRandomLevelToSpawnConfig(int randomLevelIndex, out LevelConfig levelConfig)
		{
			levelConfig = null;
			return false;
		}

		private bool TryGetLevelIdToSpawn(int levelIndex, out LevelConfig levelConfig)
		{
			levelConfig = null;
			return false;
		}

		private void EnsureRandomLevelsPrecalculated(int requiredCount)
		{
		}

		private void PrecalculateNextRandomCycle()
		{
		}

		private bool IsValidStartingLevelIndex(int index)
		{
			return false;
		}

		private bool IsValidRandomLevelIndex(int index)
		{
			return false;
		}

		private void ResetRandomLevelsCache()
		{
		}
	}
}
