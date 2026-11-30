using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.DebugMenu.Common;
using GameScripts.UI.Windows.DebugMenu.Report;
using GameScripts.UI.Windows.Pause;
using GameScripts.UI.Windows.Settings;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeBoardKeyHandler : MonoBehaviour, IInjectable
	{
		private IInputService inputService;

		private IUIService uiService;

		private GameStateMachine gameStateMachine;

		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, GameStateMachine gameStateMachine)
		{
			// [recovered]
			this.inputService = inputService;
			this.uiService = uiService;
			this.gameStateMachine = gameStateMachine;
		}

		private void Update()
		{
			// [recovered]
			if (inputService.WasUpgradeBoardPressedThisFrame)
			{
				ToggleBoard();
			}
		}

		private void ToggleBoard()
		{
			// [recovered] closes an open board (refused while the guide is shown); opens it only during the level loop
			UpgradeBoard board = uiService.GetUIElementSync<UpgradeBoard>(UIElementId.UpgradeBoard);
			if (board && board.IsOpen)
			{
				if (!board.Guide.IsShown)
				{
					board.Hide();
				}
				else
				{
					board.Guide.Refuse();
				}
				return;
			}
			if (gameStateMachine.CurrentState is LevelLoopState && !IsAnotherMenuOpen())
			{
				OpenBoard(this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		private bool IsAnotherMenuOpen()
		{
			// [recovered]
			if (!IsOpen<PausePopup>(UIElementId.PausePopup) && !IsOpen<SettingsPopup>(UIElementId.SettingsPopup) && !IsOpen<ConfirmPopup>(UIElementId.ConfirmPopup) && !IsOpen<DebugMenuPopup>(UIElementId.DebugMenu))
			{
				return IsOpen<CrashReportPopup>(UIElementId.CrashReportPopup);
			}
			return true;
		}

		private bool IsOpen<T>(UIElementId id) where T : UIPopup
		{
			// [recovered]
			T popup = uiService.GetUIElementSync<T>(id);
			return popup && popup.IsOpen;
		}

		private async UniTaskVoid OpenBoard(CancellationToken cancellationToken)
		{
			// [recovered]
			UpgradeBoard board = await uiService.GetUIElement<UpgradeBoard>(UIElementId.UpgradeBoard).AttachExternalCancellation(cancellationToken);
			board.Show();
		}
	}
}
