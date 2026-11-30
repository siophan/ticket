using System;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.UI.Common;
using GameScripts.UI.Windows;
using GameScripts.Utilities.Extensions;
using GameScripts.Services.InputService;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.TimeService;
using GameScripts.Services.TutorialService;
using GameScripts.Services.UIService;
using GameScripts.TicketRooms;
using GameScripts.UI.Windows.Upgrades;
using GameScripts.Upgrades;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class UpgradeBoardTutorial : Tutorial
	{
		[SerializeField]
		private UpgradeRank rank;

		[SerializeField]
		private InputActionReference boardAction;

		[SerializeField]
		[Unit(Units.Second)]
		private float settleDelay = 1f; // [recovered] initializer from .ctor

		private IUpgradesService upgradesService;

		private IUIService uiService;

		private IInputService inputService;

		private ILevelsService levelsService;

		private ITimeService timeService;

		private bool hasFrozen;

		private bool isFrozen;

		private bool isGuiding;

		// [recovered]
		private TicketRoom Room
		{
			get
			{
				if (levelsService.CurrentLevel == null)
				{
					return null;
				}
				return levelsService.CurrentLevel.Room;
			}
		}

		// [recovered]
		private UpgradeBoard Board => uiService.GetUIElementSync<UpgradeBoard>(UIElementId.UpgradeBoard);

		// [recovered]
		public UpgradeBoardTutorial()
		{
		}

		// [recovered]
		private UpgradeBoardTutorial(UpgradeBoardTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
			: base(config, tutorialService)
		{
			rank = authored.rank;
			boardAction = authored.boardAction;
			settleDelay = authored.settleDelay;
		}

		// [recovered]
		public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
			return new UpgradeBoardTutorial(this, config, tutorialService);
		}

		// [recovered]
		[Inject]
		private void Construct(IUpgradesService upgradesService, IUIService uiService, IInputService inputService, ILevelsService levelsService, ITimeService timeService)
		{
			this.upgradesService = upgradesService;
			this.uiService = uiService;
			this.inputService = inputService;
			this.levelsService = levelsService;
			this.timeService = timeService;
		}

		// [recovered]
		public override void Stop()
		{
			base.Stop();
			UnfreezeNow();
			StopGuidingNow();
		}

		// [recovered]
		protected override async UniTask Routine()
		{
			await base.Routine();
			while (!IsOwned())
			{
				await UniTask.WaitUntil(() => IsOwned() || IsGuideDue() || IsFreezeDue(), PlayerLoopTiming.Update, CancellationToken);
				if (IsGuideDue())
				{
					await GuideOnBoard();
				}
				else if (IsFreezeDue())
				{
					await FreezeUntilBoardOpens();
				}
			}
			Complete();
		}

		// [recovered]
		private async UniTask FreezeUntilBoardOpens()
		{
			if (!hasFrozen)
			{
				await UniTask.Delay(TimeSpan.FromSeconds(settleDelay), ignoreTimeScale: false, PlayerLoopTiming.Update, CancellationToken);
				if (!IsFreezeDue())
				{
					return;
				}
			}
			Freeze();
			await UniTask.WaitUntil(() => IsBoardOpen() || !IsInPlayWithoutMenu(), PlayerLoopTiming.Update, CancellationToken);
			Unfreeze();
		}

		// [recovered]
		private async UniTask GuideOnBoard()
		{
			UpgradeBoard board = Board;
			isGuiding = true;
			board.Guide.Show(rank);
			await UniTask.WaitUntil(() => IsOwned() || !IsBoardOpen(), PlayerLoopTiming.Update, CancellationToken);
			isGuiding = false;
			if ((bool)board)
			{
				board.Guide.Hide();
			}
		}

		// [recovered]
		private bool IsOwned()
		{
			return upgradesService.GetState(rank) == UpgradeRankState.Owned;
		}

		// [recovered]
		private bool IsGuideDue()
		{
			return AreHintsShown && IsInPlay() && IsBoardOpen() && upgradesService.CanPurchase(rank);
		}

		// [recovered]
		private bool IsFreezeDue()
		{
			TicketRoom room = Room;
			if (!AreHintsShown || room == null || !IsInPlayWithoutMenu())
			{
				return false;
			}
			if (room.PlayerHands.IsHoldingTicket || room.PlayerHands.IsHoldingNote)
			{
				return false;
			}
			return upgradesService.CanPurchase(rank);
		}

		// [recovered]
		private bool IsInPlay()
		{
			return gameStateMachine.CurrentState is LevelLoopState && uiService.HUD != null;
		}

		// [recovered]
		private bool IsInPlayWithoutMenu()
		{
			return IsInPlay() && !timeService.IsPaused && !IsBoardOpen();
		}

		// [recovered]
		private bool IsBoardOpen()
		{
			UpgradeBoard board = Board;
			return (bool)board && board.IsOpen;
		}

		// [recovered]
		private void Freeze()
		{
			hasFrozen = true;
			isFrozen = true;
			inputService.FreezePlayerInput();
			HUD hud = uiService.HUD;
			UpgradeRankConfig rankConfig = configsProvider.GetConfig<UpgradesConfig>().GetRank(rank);
			string title = rankConfig.Title.GetLocalizedStringOrEmpty();
			hud.Spotlight.Show();
			hud.CentrePrompt.Show(config.Message.GetLocalizedStringOrEmpty(title), boardAction);
		}

		// [recovered]
		private void Unfreeze()
		{
			isFrozen = false;
			HUD hud = uiService.HUD;
			if (hud != null)
			{
				hud.Spotlight.Hide();
				hud.CentrePrompt.Hide();
			}
			HandBackControls();
		}

		// [recovered]
		private void UnfreezeNow()
		{
			if (!isFrozen)
			{
				return;
			}
			isFrozen = false;
			HUD hud = uiService.HUD;
			if (hud != null)
			{
				hud.Spotlight.HideNow();
				hud.CentrePrompt.HideNow();
			}
			HandBackControls();
		}

		// [recovered]
		private void HandBackControls()
		{
			if (IsInPlayWithoutMenu())
			{
				inputService.EnablePlayerInput();
			}
		}

		// [recovered]
		private void StopGuidingNow()
		{
			if (!isGuiding)
			{
				return;
			}
			isGuiding = false;
			UpgradeBoard board = Board;
			if ((bool)board)
			{
				board.Guide.HideNow();
			}
		}
	}
}
