using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Buttons
{
	public class QuitGameButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private LocalizedString questionTitle = new LocalizedString(); // [recovered] ctor

		[SerializeField]
		private LocalizedString questionMessage = new LocalizedString(); // [recovered] ctor

		private IUIService uiService;

		private IAnalyticsService analyticsService;

		private UIElementId questionPopupId;

		[Inject]
		private void Construct(IUIService uiService, IAnalyticsService analyticsService, IConfigsProvider configsProvider)
		{
			// [recovered]
			this.uiService = uiService;
			this.analyticsService = analyticsService;
			questionPopupId = configsProvider.GetConfig<GameConfig>().IsDemo ? UIElementId.DemoQuitPopup : UIElementId.ConfirmPopup;
		}

		private void OnEnable()
		{
			// [recovered]
			button.OnClickUp += OnClick;
		}

		private void OnDisable()
		{
			// [recovered]
			button.OnClickUp -= OnClick;
		}

		private void OnClick()
		{
			// [recovered]
			AskToQuit(this.GetCancellationTokenOnDestroy()).Forget();
		}

		// [recovered]
		private async UniTaskVoid AskToQuit(CancellationToken cancellationToken)
		{
			ConfirmPopup popup = await uiService.GetUIElement<ConfirmPopup>(questionPopupId).AttachExternalCancellation(cancellationToken);
			popup.Ask(questionTitle.GetLocalizedString(), questionMessage.GetLocalizedString(), Quit);
		}

		private void Quit()
		{
			// [recovered] (IAnalyticsManager slot 17 = SendQuitChosen)
			analyticsService.SendQuitChosen();
			Application.Quit();
		}
	}
}
