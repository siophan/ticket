using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Levels;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.LoadingCurtainService;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.Core.States;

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

	private LevelLoadingAction CurrentLevelLoadingAction__BackingField = LevelLoadingAction.RestartCurrentLevel;

	public LevelLoadingAction CurrentLevelLoadingAction
	{
		get
		{
			return CurrentLevelLoadingAction__BackingField;
		}
		set
		{
			CurrentLevelLoadingAction__BackingField = value;
		}
	}

	private void Construct(IUIService uiFactory, ILoadingCurtainService loadingCurtainService, ICameraService cameraService, GameStateMachine gameStateMachine, ILevelsService levelsService, IAudioService audioService)
	{
		IAudioService audioService2 = default;
		this.audioService = audioService2;
		ILevelsService levelsService2 = default;
		this.levelsService = levelsService2;
		GameStateMachine gameStateMachine2 = default;
		this.gameStateMachine = gameStateMachine2;
		this.cameraService = cameraService;
		this.loadingCurtainService = loadingCurtainService;
		this.uiFactory = uiFactory;
	}

	public void Enter()
	{
		//IL_009e: Expected Obj, but got I4
		//IL_0090: Expected Obj, but got I4
		Action<Level> action = LevelsServiceOnLevelSpawned;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		ThreadPriority backgroundLoadingPriority = Application.backgroundLoadingPriority;
		loadingPriorityBefore = backgroundLoadingPriority;
		Application.backgroundLoadingPriority = ThreadPriority.High;
		if (CurrentLevelLoadingAction__BackingField != LevelLoadingAction.LoadNextLevel)
		{
			object obj = 0;
		}
		else
		{
			object obj = 1;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
	}

	public void Exit()
	{
		Application.backgroundLoadingPriority = loadingPriorityBefore;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Action<Level> action = LevelsServiceOnLevelSpawned;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void SpeedUpBackgroundLoading()
	{
		ThreadPriority backgroundLoadingPriority = Application.backgroundLoadingPriority;
		loadingPriorityBefore = backgroundLoadingPriority;
		Application.backgroundLoadingPriority = ThreadPriority.High;
	}

	private void RestoreBackgroundLoading()
	{
		Application.backgroundLoadingPriority = loadingPriorityBefore;
	}

	private void LevelsServiceOnLevelSpawned(Level level)
	{
		gameStateMachine.Enter<LevelPreparationState>();
	}

	private void TryLoadNextLevel()
	{
		if (CurrentLevelLoadingAction__BackingField != LevelLoadingAction.LoadNextLevel)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		}
	}

	private void StartLevelPreparationState()
	{
		gameStateMachine.Enter<LevelPreparationState>();
	}
}
