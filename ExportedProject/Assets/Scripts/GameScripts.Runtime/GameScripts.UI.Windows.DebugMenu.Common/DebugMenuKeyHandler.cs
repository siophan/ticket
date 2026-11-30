using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public class DebugMenuKeyHandler : MonoBehaviour, IInjectable
	{
		private IInputService inputService;

		private IUIService uiService;

		private IBugReportService bugReportService;

		private bool isOpening;

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, IBugReportService bugReportService)
		{
			this.inputService = inputService;
			this.uiService = uiService;
			this.bugReportService = bugReportService;
		}

		// [recovered] interface slot 32 = WasDebugMenuPressedThisFrame; IsTyping inlined
		private void Update()
		{
			if (inputService.WasDebugMenuPressedThisFrame && !IsTyping())
			{
				ToggleMenu();
			}
		}

		// [recovered]
		private void ToggleMenu()
		{
			DebugMenuPopup popup = uiService.GetUIElementSync<DebugMenuPopup>(UIElementId.DebugMenu);
			if ((bool)popup && popup.IsOpen)
			{
				popup.Hide();
			}
			else if (!isOpening)
			{
				OpenOverScreenshot(this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		// [recovered] interface slot 3 = IBugReportService.KeepThisFrame; isOpening reset in finally
		private async UniTaskVoid OpenOverScreenshot(CancellationToken cancellationToken)
		{
			isOpening = true;
			try
			{
				await bugReportService.KeepThisFrame(cancellationToken);
				DebugMenuPopup popup = await uiService.GetUIElement<DebugMenuPopup>(UIElementId.DebugMenu).AttachExternalCancellation(cancellationToken);
				if (!popup.IsOpen)
				{
					popup.Show();
				}
			}
			finally
			{
				isOpening = false;
			}
		}

		// [recovered] m_AllowInput = TMP_InputField.isFocused
		private static bool IsTyping()
		{
			GameObject selected = (EventSystem.current ? EventSystem.current.currentSelectedGameObject : null);
			if (!selected)
			{
				return false;
			}
			if (!selected.TryGetComponent<TMP_InputField>(out TMP_InputField inputField))
			{
				return false;
			}
			return inputField.isFocused;
		}
	}
}
