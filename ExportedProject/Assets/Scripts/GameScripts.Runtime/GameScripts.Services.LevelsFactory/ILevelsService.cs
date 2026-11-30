using System;
using System.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Levels;

namespace GameScripts.Services.LevelsFactory
{
	public interface ILevelsService : IService, IInjectable
	{
		Level CurrentLevel { get; }

		bool IsLevelSpawned { get; }

		event Action<Level> OnLevelSpawned;

		event Action<Level> OnLevelUnloading;

		Task RespawnCurrentLevel();

		Task SpawnNextLevel();

		Task SpawnStartingLevel(int startingLevelIndex);

		Task SpawnRandomLevel(int randomLevelIndex);

		void IncrementCurrentLevelNumber();

		void AdvanceToNextLevelIndex();

		Task DestroyCurrentLevel();
	}
}
