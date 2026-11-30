using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.SteamService;
using GameScripts.Services.TimeService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows.DebugMenu.Common;
using GameScripts.UI.Windows.DebugMenu.Report;
using GameScripts.UI.Windows.Settings;
using GameScripts.UI.Windows.Upgrades;
using UnityEngine;

namespace GameScripts.UI.Windows.Pause
{
	public class PauseOnFocusLoss : MonoBehaviour, IInjectable
	{
		private IUIService uiService;

		private GameStateMachine gameStateMachine;

		private IBugReportService bugReportService;

		private ISteamService steamService;

		private ITimeService timeService;

		private bool isOpening;

		private bool isHoldingTimeUnderBoard;

		private static bool IsGameWindowFocused => Application.isFocused; // [recovered]

		[Inject]
		private void Construct(IUIService uiService, GameStateMachine gameStateMachine, IBugReportService bugReportService, ISteamService steamService, ITimeService timeService) // [recovered]
		{
			this.uiService = uiService;
			this.gameStateMachine = gameStateMachine;
			this.bugReportService = bugReportService;
			this.steamService = steamService;
			this.timeService = timeService;
		}

		private void Update() // [recovered] (ISteamService slot 0 = IsOverlayOpen)
		{
			if (IsGameWindowFocused && !steamService.IsOverlayOpen)
			{
				ReleaseTimeUnderBoard();
				return;
			}
			PauseGameInPlay();
		}

		private void OnDisable() // [recovered]
		{
			ReleaseTimeUnderBoard();
		}

		private void PauseGameInPlay() // [recovered]
		{
			if (isOpening)
			{
				return;
			}
			if (gameStateMachine.CurrentState is LevelLoopState)
			{
				if (IsOpen<UpgradeBoard>(UIElementId.UpgradeBoard) && !IsAnyMenuOpen())
				{
					HoldTimeUnderBoard();
					return;
				}
				ReleaseTimeUnderBoard();
				if (!IsAnyMenuOpen())
				{
					OpenPause(this.GetCancellationTokenOnDestroy()).Forget();
				}
			}
			else
			{
				ReleaseTimeUnderBoard();
			}
		}

		private bool IsAnyMenuOpen() // [recovered]
		{
			if (!IsOpen<PausePopup>(UIElementId.PausePopup) && !IsOpen<SettingsPopup>(UIElementId.SettingsPopup) && !IsOpen<ConfirmPopup>(UIElementId.ConfirmPopup) && !IsOpen<DebugMenuPopup>(UIElementId.DebugMenu))
			{
				return IsOpen<CrashReportPopup>(UIElementId.CrashReportPopup);
			}
			return true;
		}

		private void HoldTimeUnderBoard() // [recovered]
		{
			if (!isHoldingTimeUnderBoard && !timeService.IsPaused)
			{
				timeService.PauseTime();
				isHoldingTimeUnderBoard = true;
			}
		}

		private void ReleaseTimeUnderBoard() // [recovered]
		{
			if (isHoldingTimeUnderBoard)
			{
				isHoldingTimeUnderBoard = false;
				timeService.PlayNormalTime();
			}
		}

		private bool IsOpen<T>(UIElementId id) where T : UIPopup // [recovered]
		{
			T popup = uiService.GetUIElementSync<T>(id);
			if (!popup)
			{
				return false;
			}
			return popup.IsOpen;
		}

		private async UniTaskVoid OpenPause(CancellationToken cancellationToken) // [recovered] (IBugReportService slot 3 = KeepThisFrame; finally-reset of isOpening inferred from state<0 branches)
		{
			isOpening = true;
			try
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
			finally
			{
				isOpening = false;
			}
		}
	}
}
