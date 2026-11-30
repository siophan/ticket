using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Pause
{
	public class QuitToMenuButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private LocalizedString questionTitle = new LocalizedString();

		[SerializeField]
		private LocalizedString questionMessage = new LocalizedString();

		private GameStateMachine gameStateMachine;

		private IUIService uiService;

		private PausePopup pause;

		private PausePopup Pause // [recovered]
		{
			get
			{
				if ((bool)pause)
				{
					return pause;
				}
				return pause = GetComponentInParent<PausePopup>(true);
			}
		}

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IUIService uiService) // [recovered]
		{
			this.gameStateMachine = gameStateMachine;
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
			AskToQuit(this.GetCancellationTokenOnDestroy()).Forget();
		}

		private async UniTaskVoid AskToQuit(CancellationToken cancellationToken) // [recovered]
		{
			ConfirmPopup popup = await uiService.GetUIElement<ConfirmPopup>(UIElementId.ConfirmPopup).AttachExternalCancellation(cancellationToken);
			popup.Ask(questionTitle.GetLocalizedString(), questionMessage.GetLocalizedString(), QuitToMenu);
		}

		private void QuitToMenu() // [recovered]
		{
			if (gameStateMachine.CurrentState is LevelLoopState)
			{
				gameStateMachine.Enter<MainMenuLoadingState>();
				Pause.Hide();
			}
		}
	}
}
