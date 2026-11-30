using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.Endings
{
	public class MainMenuButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		private GameStateMachine gameStateMachine;

		[Inject]
		// [recovered]
		private void Construct(GameStateMachine gameStateMachine)
		{
			this.gameStateMachine = gameStateMachine;
		}

		// [recovered]
		private void OnEnable()
		{
			button.OnClickUp += OnClick;
		}

		// [recovered]
		private void OnDisable()
		{
			button.OnClickUp -= OnClick;
		}

		// [recovered]
		private void OnClick()
		{
			if (gameStateMachine.CurrentState is LevelCompletedState)
			{
				gameStateMachine.Enter<MainMenuLoadingState>();
			}
		}
	}
}
