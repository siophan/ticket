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

		public LevelLoadingAction CurrentLevelLoadingAction { get; set; }

		[Inject]
		private void Construct(IUIService uiFactory, ILoadingCurtainService loadingCurtainService, ICameraService cameraService, GameStateMachine gameStateMachine, ILevelsService levelsService, IAudioService audioService)
		{
		}

		public void Enter()
		{
		}

		public void Exit()
		{
		}

		private void SpeedUpBackgroundLoading()
		{
		}

		private void RestoreBackgroundLoading()
		{
		}

		private void LevelsServiceOnLevelSpawned(Level level)
		{
		}

		private void TryLoadNextLevel()
		{
		}

		private void StartLevelPreparationState()
		{
		}
	}
}
