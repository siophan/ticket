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
		private void Construct(IPlayerProgressService playerProgressService, GameStateMachine gameStateMachine)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void GameStateMachineOnOnStateChanged(IState state)
		{
		}

		private void InitializeProgressBar()
		{
		}
	}
}
