using System;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Levels;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Utilities.Extensions;
using UnityEngine.SceneManagement;

namespace GameScripts.Services.LevelsFactory
{
	public class LevelsFactory : ILevelsService, IService, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private IAssetsProvider assetsProvider;

		private LevelsConfig levelsConfig;

		private readonly SemaphoreSlim levelOperationLock = new SemaphoreSlim(1, 1);

		// [recovered]
		private int CurrentLevelIndex
		{
			get
			{
				return playerProgressService.PlayerProgress.CurrentLevelIndex;
			}
			set
			{
				playerProgressService.PlayerProgress.CurrentLevelIndex = value;
			}
		}

		// [recovered]
		private int CurrentLevelNumber
		{
			get
			{
				return playerProgressService.PlayerProgress.CurrentLevelNumber;
			}
			set
			{
				playerProgressService.PlayerProgress.CurrentLevelNumber = value;
			}
		}

		// [recovered]
		public int StartingLevelsCount => levelsConfig != null ? levelsConfig.StartingLevelsCount : 0;

		// [recovered]
		public int RandomLevelsCount => levelsConfig != null ? levelsConfig.RandomLevelsCount : 0;

		// [recovered]
		public bool IsEmpty => levelsConfig == null || levelsConfig.IsEmpty;

		public bool IsLevelSpawned { get; private set; }

		public Level CurrentLevel { get; private set; }

		// [recovered]
		public event Action<Level> OnLevelSpawned;

		// [recovered]
		public event Action<Level> OnLevelUnloading;

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IAssetsProvider assetsProvider, IConfigsProvider configsProvider)
		{
			this.playerProgressService = playerProgressService;
			this.assetsProvider = assetsProvider;
			levelsConfig = configsProvider.GetConfig<LevelsConfig>();
		}

		// [recovered]
		public async Task RespawnCurrentLevel()
		{
			if (!IsEmpty && levelsConfig.TryGetLevelToSpawnConfig(CurrentLevelIndex, out LevelConfig levelConfig))
			{
				await SpawnLevel(levelConfig);
			}
		}

		// [recovered] (AdvanceToNextLevelIndex inlined in the original)
		public async Task SpawnNextLevel()
		{
			AdvanceToNextLevelIndex();
			if (!IsEmpty && levelsConfig.TryGetLevelToSpawnConfig(CurrentLevelIndex, out LevelConfig levelConfig))
			{
				await SpawnLevel(levelConfig);
			}
		}

		// [recovered]
		public async Task SpawnStartingLevel(int startingLevelIndex)
		{
			if (!IsEmpty && levelsConfig.TryGetStartingLevelToSpawnConfig(startingLevelIndex, out LevelConfig levelConfig))
			{
				CurrentLevelIndex = startingLevelIndex;
				CurrentLevelNumber = startingLevelIndex + 1;
				await SpawnLevel(levelConfig);
			}
		}

		// [recovered]
		public async Task SpawnRandomLevel(int randomLevelIndex)
		{
			if (!IsEmpty && levelsConfig.TryGetRandomLevelToSpawnConfig(randomLevelIndex, out LevelConfig levelConfig))
			{
				CurrentLevelIndex = randomLevelIndex + (levelsConfig != null ? levelsConfig.StartingLevelsCount : 0);
				await SpawnLevel(levelConfig);
			}
		}

		// [recovered]
		public void IncrementCurrentLevelNumber()
		{
			CurrentLevelNumber++;
		}

		// [recovered]
		public void AdvanceToNextLevelIndex()
		{
			int index = CurrentLevelIndex;
			if (index < 0)
			{
				index = 0;
			}
			CurrentLevelIndex = index + 1;
		}

		// [recovered] (the unresolved call before storing CurrentLevel read as Level.SetConfig, its only caller)
		private async Task SpawnLevel(LevelConfig levelConfig)
		{
			await levelOperationLock.WaitAsync();
			try
			{
				await UnloadCurrentLevel();
				Scene scene = await assetsProvider.LoadAdditiveSceneAsync(levelConfig.Scene);
				SceneManager.SetActiveScene(scene);
				Level level = scene.GetComponentInTopChildren<Level>();
				level.SetConfig(levelConfig);
				CurrentLevel = level;
				level.Initialize();
				IsLevelSpawned = true;
				OnLevelSpawned?.Invoke(level);
			}
			finally
			{
				levelOperationLock.Release();
			}
		}

		// [recovered]
		public async Task DestroyCurrentLevel()
		{
			await levelOperationLock.WaitAsync();
			try
			{
				await UnloadCurrentLevel();
			}
			finally
			{
				levelOperationLock.Release();
			}
		}

		// [recovered]
		private async Task UnloadCurrentLevel()
		{
			if (!CurrentLevel)
			{
				return;
			}
			OnLevelUnloading?.Invoke(CurrentLevel);
			LevelConfig config = CurrentLevel.Config;
			CurrentLevel = null;
			IsLevelSpawned = false;
			await assetsProvider.UnloadSceneAsync(config.Scene);
		}
	}
}
