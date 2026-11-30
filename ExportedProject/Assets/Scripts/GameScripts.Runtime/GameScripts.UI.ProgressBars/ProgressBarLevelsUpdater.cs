using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.UI.ProgressBars
{
	public class ProgressBarLevelsUpdater : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private ProgressBarLevels progressBarLevels;

		private GameStateMachine gameStateMachine;

		private IPlayerProgressService playerProgressService;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, GameStateMachine gameStateMachine) // [recovered]
		{
			this.gameStateMachine = gameStateMachine;
			this.playerProgressService = playerProgressService;
		}

		private void OnEnable() // [recovered]
		{
			gameStateMachine.OnStateChanged += GameStateMachineOnOnStateChanged;
		}

		private void OnDisable() // [recovered]
		{
			gameStateMachine.OnStateChanged -= GameStateMachineOnOnStateChanged;
		}

		private void GameStateMachineOnOnStateChanged(IState state) // [recovered]
		{
			if (state is LevelPreparationState)
			{
				InitializeProgressBar();
			}
		}

		private void InitializeProgressBar() // [recovered]
		{
			int levelIndex = playerProgressService.PlayerProgress.CurrentLevelNumber - 1;
			progressBarLevels.CreateBars(5, levelIndex / 5 * 5 + 1);
			progressBarLevels.UpdateBarElements(levelIndex % 5 - 1);
		}
	}
}
