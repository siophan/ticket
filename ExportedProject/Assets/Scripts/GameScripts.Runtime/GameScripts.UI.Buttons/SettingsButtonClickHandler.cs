using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Windows.Settings;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	[RequireComponent(typeof(CubequadButton))]
	public class SettingsButtonClickHandler : MonoBehaviour, IInjectable
	{
		private CubequadButton button;

		private IUIService uiFactory;

		[Inject]
		private void Construct(IUIService uiFactory)
		{
			// [recovered]
			this.uiFactory = uiFactory;
		}

		private void Awake()
		{
			// [recovered]
			button = GetComponent<CubequadButton>();
			button.OnClickUp += ButtonOnOnClickUp;
		}

		private void OnDestroy()
		{
			// [recovered]
			button.OnClickUp -= ButtonOnOnClickUp;
		}

		private void ButtonOnOnClickUp()
		{
			// [recovered]
			OpenSettings(this.GetCancellationTokenOnDestroy()).Forget();
		}

		// [recovered]
		private async UniTaskVoid OpenSettings(CancellationToken cancellationToken)
		{
			SettingsPopup popup = await uiFactory.GetUIElement<SettingsPopup>(UIElementId.SettingsPopup).AttachExternalCancellation(cancellationToken);
			if (!popup.IsOpen)
			{
				popup.Show();
			}
		}
	}
}
