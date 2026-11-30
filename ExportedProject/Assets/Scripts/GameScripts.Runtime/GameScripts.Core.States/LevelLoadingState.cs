using GameScripts.Core.Common;
using GameScripts.Levels;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.Core.States
{
	public class LevelLoadingState : IState, IInjectable
	{
		public enum LevelLoadingAction
		{
			LoadNextLevel,
			RestartCurrentLevel,
			LoadLevelAtIndex
		}

		private GameStateMachine gameStateMachine;

		private IUIService uiFactory;

		private ILoadingCurtainService loadingCurtainService;

		private ICameraService cameraService;

		private ILevelsService levelsService;

		private IAudioService audioService;

		private ThreadPriority loadingPriorityBefore;

		// [recovered] ctor initial value
		public LevelLoadingAction CurrentLevelLoadingAction { get; set; } = LevelLoadingAction.RestartCurrentLevel;

		// [recovered]
		[Inject]
		private void Construct(IUIService uiFactory, ILoadingCurtainService loadingCurtainService, ICameraService cameraService, GameStateMachine gameStateMachine, ILevelsService levelsService, IAudioService audioService)
		{
			this.uiFactory = uiFactory;
			this.loadingCurtainService = loadingCurtainService;
			this.cameraService = cameraService;
			this.gameStateMachine = gameStateMachine;
			this.levelsService = levelsService;
			this.audioService = audioService;
		}

		// [recovered]
		public void Enter()
		{
			levelsService.OnLevelSpawned += LevelsServiceOnLevelSpawned;
			loadingCurtainService.Show();
			audioService.Stop(SoundId.RoomAmbience);
			audioService.PlayMusic(SoundId.LoadingMusic);
			SpeedUpBackgroundLoading();
			TryLoadNextLevel();
		}

		// [recovered]
		public void Exit()
		{
			RestoreBackgroundLoading();
			loadingCurtainService.Hide();
			levelsService.OnLevelSpawned -= LevelsServiceOnLevelSpawned;
		}

		// [recovered]
		private void SpeedUpBackgroundLoading()
		{
			loadingPriorityBefore = Application.backgroundLoadingPriority;
			Application.backgroundLoadingPriority = ThreadPriority.High;
		}

		// [recovered]
		private void RestoreBackgroundLoading()
		{
			Application.backgroundLoadingPriority = loadingPriorityBefore;
		}

		// [recovered]
		private void LevelsServiceOnLevelSpawned(Level level)
		{
			StartLevelPreparationState();
		}

		// [recovered] the spawn tasks are not awaited; OnLevelSpawned drives the transition.
		private void TryLoadNextLevel()
		{
			if (CurrentLevelLoadingAction == LevelLoadingAction.LoadNextLevel)
			{
				levelsService.SpawnNextLevel();
			}
			else
			{
				levelsService.RespawnCurrentLevel();
			}
		}

		// [recovered]
		private void StartLevelPreparationState()
		{
			gameStateMachine.Enter<LevelPreparationState>();
		}
	}
}
