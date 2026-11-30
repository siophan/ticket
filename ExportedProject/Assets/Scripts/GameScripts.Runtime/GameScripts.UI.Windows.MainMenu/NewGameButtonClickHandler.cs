using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.MainMenu
{
	public class NewGameButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private LocalizedString questionTitle = new LocalizedString();

		[SerializeField]
		private LocalizedString questionMessage = new LocalizedString();

		private GameStateMachine gameStateMachine;

		private IPlayerProgressService playerProgressService;

		private ICurrencyService currencyService;

		private IUIService uiService;

		private IAnalyticsService analyticsService;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IPlayerProgressService playerProgressService, ICurrencyService currencyService, IUIService uiService, IAnalyticsService analyticsService) // [recovered]
		{
			this.analyticsService = analyticsService;
			this.gameStateMachine = gameStateMachine;
			this.playerProgressService = playerProgressService;
			this.currencyService = currencyService;
			this.uiService = uiService;
		}

		private void OnEnable() // [recovered]
		{
			button.OnClickUp += OnClick;
		}

		private void OnDisable() // [recovered]
		{
			button.OnClickUp -= OnClick;
		}

		private void OnClick() // [recovered]
		{
			if (playerProgressService.HasGameInProgress)
			{
				AskToClear(this.GetCancellationTokenOnDestroy()).Forget();
				return;
			}
			StartNewGame();
		}

		private async UniTaskVoid AskToClear(CancellationToken cancellationToken) // [recovered]
		{
			ConfirmPopup popup = await uiService.GetUIElement<ConfirmPopup>(UIElementId.ConfirmPopup).AttachExternalCancellation(cancellationToken);
			popup.Ask(questionTitle.GetLocalizedString(), questionMessage.GetLocalizedString(), StartNewGame);
		}

		private void StartNewGame() // [recovered] (slots: IAnalyticsManager 5 = SendNewGameStarted, IPlayerProgressService 6 = ClearGameProgress, ICurrencyService 1 = ResetBalancesToInitial)
		{
			if (gameStateMachine.CurrentState is MainMenuState)
			{
				analyticsService.SendNewGameStarted();
				playerProgressService.ClearGameProgress();
				currencyService.ResetBalancesToInitial();
				gameStateMachine.GetState<LevelLoadingState>().CurrentLevelLoadingAction = LevelLoadingState.LevelLoadingAction.RestartCurrentLevel;
				gameStateMachine.Enter<LevelLoadingState>();
			}
		}
	}
}
