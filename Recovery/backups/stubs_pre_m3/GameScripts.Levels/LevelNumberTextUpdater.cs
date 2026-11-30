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
		private string pattern;

		private IPlayerProgressService playerProgressService;

		private GameStateMachine gameStateMachine;

		private bool isSubscribed;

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

		private void Subscribe()
		{
		}

		private void Unsubscribe()
		{
		}

		private void GameStateMachineOnOnStateChanged(IState state)
		{
		}

		private void UpdateNumber()
		{
		}
	}
}
