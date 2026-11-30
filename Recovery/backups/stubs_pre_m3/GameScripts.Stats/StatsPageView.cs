using System;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.StoryNotes;
using GameScripts.TicketTiers;
using GameScripts.UI.Common;
using GameScripts.UI.ProgressBars;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Stats
{
	public class StatsPageView : UIPanel, IInjectable
	{
		[SerializeField]
		private StatRowView ticketsCleared;

		[SerializeField]
		private ProgressBar clearedBar;

		[SerializeField]
		private StatTierRowView[] tierRows;

		[SerializeField]
		private StatRowView scratchedByYou;

		[SerializeField]
		private StatRowView scratchedByCroupiers;

		[SerializeField]
		private StatRowView luckyGlintsCaught;

		[SerializeField]
		private StatRowView foilScratchedOff;

		[SerializeField]
		private StatRowView earned;

		[SerializeField]
		private StatRowView spent;

		[SerializeField]
		private StatRowView biggestWin;

		[SerializeField]
		private StatRowView jackpots;

		[SerializeField]
		private StatRowView bestMultiplier;

		[SerializeField]
		private StatRowView timePlayed;

		[SerializeField]
		private StatRowView upgradesBought;

		[SerializeField]
		private StatRowView storyNotesFound;

		[SerializeField]
		private StatRowView codePiecesFound;

		[SerializeField]
		private LocalizedString countFormat;

		[SerializeField]
		private LocalizedString outOfFormat;

		[SerializeField]
		private LocalizedString areaFormat;

		[SerializeField]
		private LocalizedString multiplierFormat;

		[SerializeField]
		private LocalizedString tierMultiplierFormat;

		[SerializeField]
		private LocalizedString hoursFormat;

		[SerializeField]
		private LocalizedString minutesFormat;

		private IPlayerProgressService playerProgressService;

		private IUpgradesService upgradesService;

		private IAnalyticsService analyticsService;

		private ILevelsService levelsService;

		private TicketTiersConfig tiersConfig;

		private StoryNotesConfig notesConfig;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IUpgradesService upgradesService, IAnalyticsService analyticsService, ILevelsService levelsService, IConfigsProvider configsProvider)
		{
		}

		public void Show(int boughtUpgradeCount, int upgradeCount)
		{
		}

		public void Hide()
		{
		}

		private void ShowTickets(StatsData stats)
		{
		}

		private void ShowBills(StatsData stats)
		{
		}

		private void ShowBiggestWin(StatsData stats)
		{
		}

		private void ShowGame(PlayerProgress progress, int boughtUpgradeCount, int upgradeCount)
		{
		}

		private string FormatCount(object count)
		{
			return null;
		}

		private string FormatTime(TimeSpan time)
		{
			return null;
		}

		private static int CountFoundCodePieces(VaultData vault)
		{
			return 0;
		}
	}
}
