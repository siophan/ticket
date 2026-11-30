using System;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.StoryNotes;
using GameScripts.TicketRooms;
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
		private LocalizedString countFormat = new LocalizedString(); // [recovered] initializer from .ctor

		[SerializeField]
		private LocalizedString outOfFormat = new LocalizedString(); // [recovered] initializer from .ctor

		[SerializeField]
		private LocalizedString areaFormat = new LocalizedString(); // [recovered] initializer from .ctor

		[SerializeField]
		private LocalizedString multiplierFormat = new LocalizedString(); // [recovered] initializer from .ctor

		[SerializeField]
		private LocalizedString tierMultiplierFormat = new LocalizedString(); // [recovered] initializer from .ctor

		[SerializeField]
		private LocalizedString hoursFormat = new LocalizedString(); // [recovered] initializer from .ctor

		[SerializeField]
		private LocalizedString minutesFormat = new LocalizedString(); // [recovered] initializer from .ctor

		private IPlayerProgressService playerProgressService;

		private IUpgradesService upgradesService;

		private IAnalyticsService analyticsService;

		private ILevelsService levelsService;

		private TicketTiersConfig tiersConfig;

		private StoryNotesConfig notesConfig;

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IUpgradesService upgradesService, IAnalyticsService analyticsService, ILevelsService levelsService, IConfigsProvider configsProvider)
		{
			this.playerProgressService = playerProgressService;
			this.upgradesService = upgradesService;
			this.analyticsService = analyticsService;
			this.levelsService = levelsService;
			tiersConfig = configsProvider.GetConfig<TicketTiersConfig>();
			notesConfig = configsProvider.GetConfig<StoryNotesConfig>();
		}

		// [recovered]
		public void Show(int boughtUpgradeCount, int upgradeCount)
		{
			PlayerProgress progress = playerProgressService.PlayerProgress;
			ShowTickets(progress.Stats);
			ShowBills(progress.Stats);
			ShowGame(progress, boughtUpgradeCount, upgradeCount);
			ShowRoot();
		}

		// [recovered]
		public void Hide()
		{
			HideRoot();
		}

		// [recovered]
		private void ShowTickets(StatsData stats)
		{
			TicketRoom room = levelsService.CurrentLevel.Room;
			int clearedCount = room.PaidTicketCount;
			int prizeTicketCount = room.GetComponent<CodeTicketDealer>().PrizeTicketCount;
			ticketsCleared.Show(outOfFormat.GetLocalizedString(clearedCount, prizeTicketCount));
			clearedBar.UpdateFillNow(prizeTicketCount > 0 ? Mathf.Clamp01((float)clearedCount / prizeTicketCount) : 0f);
			for (int i = 0; i < tierRows.Length; i++)
			{
				StatTierRowView row = tierRows[i];
				TicketTiersConfig.TicketTierConfig tierConfig = tiersConfig.GetConfig(row.Tier);
				row.Show(tierConfig, FormatCount(stats.GetClearedCount(row.Tier)));
			}
			scratchedByYou.Show(FormatCount(stats.ScratchedByPlayer));
			if (upgradesService.GetLevel(UpgradeId.Croupiers) <= 0)
			{
				scratchedByCroupiers.Hide();
			}
			else
			{
				scratchedByCroupiers.Show(FormatCount(stats.ScratchedByCroupiers));
			}
			luckyGlintsCaught.Show(FormatCount(stats.LuckyGlintsCaught));
			foilScratchedOff.Show(areaFormat.GetLocalizedString(stats.FoilScratchedOff));
		}

		// [recovered]
		private void ShowBills(StatsData stats)
		{
			earned.Show(FormatCount(stats.Earned.Amount));
			spent.Show(FormatCount(stats.Spent.Amount));
			ShowBiggestWin(stats);
			jackpots.Show(FormatCount(stats.JackpotCount));
			bestMultiplier.Show(stats.BestMultiplier > 0 ? multiplierFormat.GetLocalizedString(stats.BestMultiplier) : FormatCount(0));
		}

		// [recovered]
		private void ShowBiggestWin(StatsData stats)
		{
			if (stats.BiggestWin.Amount == 0)
			{
				biggestWin.Show(FormatCount(0));
				return;
			}
			TicketTiersConfig.TicketTierConfig tierConfig = tiersConfig.GetConfig(stats.BiggestWinTier);
			string detailText = tierMultiplierFormat.GetLocalizedString(tierConfig.DisplayName.GetLocalizedString(), stats.BiggestWinMultiplier);
			biggestWin.Show(FormatCount(stats.BiggestWin.Amount), detailText, tierConfig.Color);
		}

		// [recovered]
		private void ShowGame(PlayerProgress progress, int boughtUpgradeCount, int upgradeCount)
		{
			timePlayed.Show(FormatTime(TimeSpan.FromSeconds(analyticsService.RunPlaytimeSeconds)));
			upgradesBought.Show(outOfFormat.GetLocalizedString(boughtUpgradeCount, upgradeCount));
			storyNotesFound.Show(outOfFormat.GetLocalizedString(progress.StoryNotes.HandedOutCount, notesConfig.Notes.Count));
			codePiecesFound.Show(outOfFormat.GetLocalizedString(CountFoundCodePieces(progress.Vault), progress.Vault.Fragments.Count));
		}

		// [recovered]
		private string FormatCount(object count)
		{
			return countFormat.GetLocalizedString(count);
		}

		// [recovered]
		private string FormatTime(TimeSpan time)
		{
			if (time.TotalHours >= 1.0)
			{
				return hoursFormat.GetLocalizedString((int)time.TotalHours, time.Minutes);
			}
			return minutesFormat.GetLocalizedString(time.Minutes);
		}

		// [recovered]
		private static int CountFoundCodePieces(VaultData vault)
		{
			int count = 0;
			for (int i = 0; i < vault.Fragments.Count; i++)
			{
				if (vault.Fragments[i].IsFound)
				{
					count++;
				}
			}
			return count;
		}
	}
}
