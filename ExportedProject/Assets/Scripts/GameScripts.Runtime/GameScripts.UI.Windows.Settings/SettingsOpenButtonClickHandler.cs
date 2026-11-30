using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingsOpenButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton button;

		private IUIService uiService;

		[Inject]
		// [recovered]
		private void Construct(IUIService uiService)
		{
			this.uiService = uiService;
		}

		// [recovered]
		protected virtual void OnEnable()
		{
			button.OnClickUp += OnClick;
		}

		// [recovered]
		protected virtual void OnDisable()
		{
			button.OnClickUp -= OnClick;
		}

		// [recovered]
		private void OnClick()
		{
			OpenSettings(this.GetCancellationTokenOnDestroy()).Forget();
		}

		// [recovered]
		private async UniTaskVoid OpenSettings(CancellationToken cancellationToken)
		{
			SettingsPopup popup = await uiService.GetUIElement<SettingsPopup>(UIElementId.SettingsPopup).AttachExternalCancellation(cancellationToken);
			if (!popup.IsOpen)
			{
				popup.Show();
			}
		}
	}
}
