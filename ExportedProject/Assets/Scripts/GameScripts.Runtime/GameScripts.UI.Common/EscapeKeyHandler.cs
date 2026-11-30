using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.DebugMenu.Common;
using GameScripts.UI.Windows.DebugMenu.Report;
using GameScripts.UI.Windows.Pause;
using GameScripts.UI.Windows.Settings;
using GameScripts.UI.Windows.Upgrades;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class EscapeKeyHandler : MonoBehaviour, IInjectable
	{
		private IInputService inputService;

		private IUIService uiService;

		private GameStateMachine gameStateMachine;

		private IBugReportService bugReportService;

		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, GameStateMachine gameStateMachine, IBugReportService bugReportService) // [recovered]
		{
			this.inputService = inputService;
			this.uiService = uiService;
			this.gameStateMachine = gameStateMachine;
			this.bugReportService = bugReportService;
		}

		private void Update() // [recovered] (IInputService slot 27 = WasPausePressedThisFrame, 29 = WasBackPressedThisFrame)
		{
			if (inputService.WasPausePressedThisFrame)
			{
				StepBackOrPause();
			}
			else if (inputService.WasBackPressedThisFrame)
			{
				CloseTopMenu();
			}
		}

		private void StepBackOrPause() // [recovered]
		{
			if (!CloseTopMenu() && gameStateMachine.CurrentState is LevelLoopState)
			{
				OpenPause(this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		// [recovered] (DemoQuitPopup (29) is closed as a ConfirmPopup: same generic instantiation as id 20)
		private bool CloseTopMenu()
		{
			if (TryClose<DebugMenuPopup>(UIElementId.DebugMenu))
			{
				return true;
			}
			if (TryClose<CrashReportPopup>(UIElementId.CrashReportPopup))
			{
				return true;
			}
			if (TryClose<ConfirmPopup>(UIElementId.ConfirmPopup))
			{
				return true;
			}
			if (TryClose<ConfirmPopup>(UIElementId.DemoQuitPopup))
			{
				return true;
			}
			if (TryClose<SettingsPopup>(UIElementId.SettingsPopup))
			{
				return true;
			}
			if (TryCloseUpgradeBoard())
			{
				return true;
			}
			return TryClose<PausePopup>(UIElementId.PausePopup);
		}

		private bool TryClose<T>(UIElementId id) where T : UIPopup // [recovered]
		{
			T popup = uiService.GetUIElementSync<T>(id);
			if (!popup || !popup.IsOpen)
			{
				return false;
			}
			popup.Hide();
			return true;
		}

		private bool TryCloseUpgradeBoard() // [recovered]
		{
			UpgradeBoard board = uiService.GetUIElementSync<UpgradeBoard>(UIElementId.UpgradeBoard);
			if (!board || !board.IsOpen)
			{
				return false;
			}
			board.Close();
			return true;
		}

		private async UniTaskVoid OpenPause(CancellationToken cancellationToken) // [recovered] (IBugReportService slot 3 = KeepThisFrame)
		{
			PausePopup pause = await uiService.GetUIElement<PausePopup>(UIElementId.PausePopup).AttachExternalCancellation(cancellationToken);
			if (!pause.IsOpen)
			{
				await bugReportService.KeepThisFrame(cancellationToken);
				if (!pause.IsOpen)
				{
					pause.Show();
				}
			}
		}
	}
}
