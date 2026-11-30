using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.MainMenu
{
	public class PlayButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton button;

		private GameStateMachine gameStateMachine;

		private IAnalyticsService analyticsService;

		public CubequadButton Button => button; // [recovered]

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IAnalyticsService analyticsService) // [recovered]
		{
			this.gameStateMachine = gameStateMachine;
			this.analyticsService = analyticsService;
		}

		private void OnEnable() // [recovered]
		{
			button.OnClickUp += StartLevel;
		}

		private void OnDisable() // [recovered]
		{
			button.OnClickUp -= StartLevel;
		}

		private void StartLevel() // [recovered] (IAnalyticsManager slot 6 = SendGameContinued)
		{
			if (gameStateMachine.CurrentState is MainMenuState)
			{
				analyticsService.SendGameContinued();
				gameStateMachine.GetState<LevelLoadingState>().CurrentLevelLoadingAction = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
				gameStateMachine.Enter<LevelLoadingState>();
			}
		}
	}
}
