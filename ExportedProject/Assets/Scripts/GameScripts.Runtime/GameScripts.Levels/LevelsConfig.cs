using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Levels
{
	[CreateAssetMenu(fileName = "LevelsConfig", menuName = "Configs/Levels/LevelsConfig")]
	public class LevelsConfig : ConfigsContainerDictionary<LevelConfig, LevelId>
	{
		private readonly List<int> precalculatedRandomLevelIndices = new List<int>();

		private int lastPrecalculatedRandomLevelIndex = -1;

		[field: SerializeField]
		public List<LevelId> StartingLevels { get; private set; } = new List<LevelId>();

		[field: SerializeField]
		public List<LevelId> RandomLevels { get; private set; } = new List<LevelId>();

		// [recovered]
		public int StartingLevelsCount => StartingLevels.Count;

		// [recovered]
		public int RandomLevelsCount => RandomLevels.Count;

		// [recovered]
		public bool IsEmpty => StartingLevels.Count == 0 && RandomLevels.Count == 0;

		// [recovered]
		private void OnEnable()
		{
			if (StartingLevels == null)
			{
				StartingLevels = new List<LevelId>();
			}
			if (RandomLevels == null)
			{
				RandomLevels = new List<LevelId>();
			}
			precalculatedRandomLevelIndices.Clear();
			lastPrecalculatedRandomLevelIndex = -1;
		}

		// [recovered]
		public bool TryGetLevelToSpawnConfig(int levelIndex, out LevelConfig levelConfig)
		{
			return TryGetLevelIdToSpawn(levelIndex < 0 ? 0 : levelIndex, out levelConfig);
		}

		// [recovered]
		public bool TryGetStartingLevelToSpawnConfig(int startingLevelIndex, out LevelConfig levelConfig)
		{
			if (startingLevelIndex >= 0 && startingLevelIndex < StartingLevels.Count)
			{
				levelConfig = GetConfig(StartingLevels[startingLevelIndex]);
				return true;
			}
			levelConfig = null;
			return false;
		}

		// [recovered]
		public bool TryGetRandomLevelToSpawnConfig(int randomLevelIndex, out LevelConfig levelConfig)
		{
			if (randomLevelIndex >= 0 && randomLevelIndex < RandomLevels.Count)
			{
				levelConfig = GetConfig(RandomLevels[randomLevelIndex]);
				return true;
			}
			levelConfig = null;
			return false;
		}

		// [recovered]
		private bool TryGetLevelIdToSpawn(int levelIndex, out LevelConfig levelConfig)
		{
			if (StartingLevels.Count == 0 && RandomLevels.Count == 0)
			{
				levelConfig = null;
				return false;
			}
			LevelId levelId;
			if (levelIndex >= 0 && levelIndex < StartingLevels.Count)
			{
				levelId = StartingLevels[levelIndex];
			}
			else if (RandomLevels.Count > 0)
			{
				int randomIndex = levelIndex - StartingLevels.Count;
				if (randomIndex < 0)
				{
					randomIndex = 0;
				}
				EnsureRandomLevelsPrecalculated(randomIndex + 1);
				levelId = RandomLevels[precalculatedRandomLevelIndices[randomIndex]];
			}
			else
			{
				levelId = StartingLevels[levelIndex % StartingLevels.Count];
			}
			levelConfig = GetConfig(levelId);
			return true;
		}

		// [recovered] (PrecalculateNextRandomCycle inlined in the original; the empty-list guard is added so the loop cannot spin)
		private void EnsureRandomLevelsPrecalculated(int requiredCount)
		{
			while (precalculatedRandomLevelIndices.Count < requiredCount)
			{
				if (RandomLevels.Count == 0)
				{
					return;
				}
				PrecalculateNextRandomCycle();
			}
		}

		// [recovered]
		private void PrecalculateNextRandomCycle()
		{
			if (RandomLevels.Count == 0)
			{
				return;
			}
			List<int> cycle = new List<int>(RandomLevels.Count);
			List<int> indices = new List<int>(RandomLevels.Count);
			for (int i = 0; i < RandomLevels.Count; i++)
			{
				indices.Add(i);
			}
			if (indices.Count > 1 && lastPrecalculatedRandomLevelIndex >= 0)
			{
				// Do not repeat the last level of the previous cycle as the first one of this cycle.
				indices.Remove(lastPrecalculatedRandomLevelIndex);
				indices.Shuffle();
				cycle.Add(indices[0]);
				indices.RemoveAt(0);
				indices.Add(lastPrecalculatedRandomLevelIndex);
				indices.Shuffle();
			}
			else
			{
				indices.Shuffle();
			}
			cycle.AddRange(indices);
			precalculatedRandomLevelIndices.AddRange(cycle);
			lastPrecalculatedRandomLevelIndex = cycle[cycle.Count - 1];
		}

		// [recovered]
		private bool IsValidStartingLevelIndex(int index)
		{
			return index >= 0 && index < StartingLevels.Count;
		}

		// [recovered]
		private bool IsValidRandomLevelIndex(int index)
		{
			return index >= 0 && index < RandomLevels.Count;
		}

		// [recovered]
		private void ResetRandomLevelsCache()
		{
			precalculatedRandomLevelIndices.Clear();
			lastPrecalculatedRandomLevelIndex = -1;
		}
	}
}
