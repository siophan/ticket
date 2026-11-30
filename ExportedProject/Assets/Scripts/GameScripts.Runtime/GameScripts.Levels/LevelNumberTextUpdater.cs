using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.PlayerProgressService;
using TMPro;
using UnityEngine;

namespace GameScripts.Levels
{
	public class LevelNumberTextUpdater : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_Text textField;

		[SerializeField]
		private string pattern = "Level {0}";

		private IPlayerProgressService playerProgressService;

		private GameStateMachine gameStateMachine;

		private bool isSubscribed;

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, GameStateMachine gameStateMachine)
		{
			this.gameStateMachine = gameStateMachine;
			this.playerProgressService = playerProgressService;
			if (isActiveAndEnabled)
			{
				Subscribe();
				UpdateNumber();
			}
		}

		// [recovered]
		private void OnEnable()
		{
			Subscribe();
			UpdateNumber();
		}

		// [recovered] (Unsubscribe inlined in the original)
		private void OnDisable()
		{
			Unsubscribe();
		}

		// [recovered]
		private void Subscribe()
		{
			if (!isSubscribed && gameStateMachine != null)
			{
				isSubscribed = true;
				gameStateMachine.OnStateChanged += GameStateMachineOnOnStateChanged;
			}
		}

		// [recovered]
		private void Unsubscribe()
		{
			if (isSubscribed && gameStateMachine != null)
			{
				isSubscribed = false;
				gameStateMachine.OnStateChanged -= GameStateMachineOnOnStateChanged;
			}
		}

		// [recovered]
		private void GameStateMachineOnOnStateChanged(IState state)
		{
			UpdateNumber();
		}

		// [recovered:inferred] the int source is an unresolved call; read as PlayerProgress.CurrentLevelNumber
		private void UpdateNumber()
		{
			if (playerProgressService != null && (bool)textField)
			{
				string number = playerProgressService.PlayerProgress.CurrentLevelNumber.ToString();
				textField.text = string.Format(pattern, number);
			}
		}
	}
}
