using System;
using System.Collections.Generic;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SteamService;
using GameScripts.Services.UpdateProvider;
using GameScripts.StoryNotes;
using GameScripts.TicketRooms;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Achievements
{
	public class AchievementsService : IAchievementsService, IService, IInjectable
	{
		private readonly List<AchievementConfig> waiting = new List<AchievementConfig>(); // [recovered]

		private readonly Dictionary<string, int> sentStats = new Dictionary<string, int>(); // [recovered]

		private IConfigsProvider configsProvider;

		private IPlayerProgressService playerProgressService;

		private IUpdateProvider updateProvider;

		private ISteamService steamService;

		private IUpgradesService upgradesService;

		private ILevelsService levelsService;

		private AchievementsConfig config;

		private float nextCheckTime;

		private bool isWatching;

		private bool isWaitingListRead;

		private bool hasUnstoredChanges;

		// [recovered]
		private PlayerProgress Progress => playerProgressService.PlayerProgress;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, IUpdateProvider updateProvider, ISteamService steamService, IUpgradesService upgradesService, ILevelsService levelsService)
		{
			this.configsProvider = configsProvider;
			this.playerProgressService = playerProgressService;
			this.updateProvider = updateProvider;
			this.steamService = steamService;
			this.upgradesService = upgradesService;
			this.levelsService = levelsService;
		}

		// [recovered] achievements are off in the demo build
		public void Initialize()
		{
			if (configsProvider.GetConfig<GameConfig>().IsDemo)
			{
				return;
			}
			config = configsProvider.GetConfig<AchievementsConfig>();
			isWatching = true;
			updateProvider.OnUpdate += Update;
			playerProgressService.OnSaving += StoreChanges;
		}

		// [recovered]
		public void ReportMoment(AchievementCondition moment)
		{
			if (!IsReady())
			{
				return;
			}
			for (int i = waiting.Count - 1; i >= 0; i--)
			{
				if (waiting[i].Condition == moment)
				{
					Unlock(i);
				}
			}
			StoreChanges();
		}

		// [recovered]
		private void Update()
		{
			if (nextCheckTime > Time.unscaledTime)
			{
				return;
			}
			nextCheckTime = Time.unscaledTime + config.CheckInterval;
			CheckAchievements();
		}

		// [recovered]
		private void CheckAchievements()
		{
			if (!IsReady())
			{
				return;
			}
			bool hasUnlocked = false;
			for (int i = waiting.Count - 1; i >= 0; i--)
			{
				AchievementConfig achievement = waiting[i];
				long count = GetCount(achievement);
				SendProgress(achievement, count);
				if (IsEarned(achievement, count))
				{
					Unlock(i);
					hasUnlocked = true;
				}
			}
			if (hasUnlocked)
			{
				StoreChanges();
			}
		}

		// [recovered]
		private bool IsReady()
		{
			if (!isWatching || !steamService.AreAchievementsReady)
			{
				return false;
			}
			if (!isWaitingListRead)
			{
				ReadWaitingList();
			}
			return true;
		}

		// [recovered]
		private void ReadWaitingList()
		{
			isWaitingListRead = true;
			for (int i = 0; i < config.Achievements.Count; i++)
			{
				if (!steamService.IsAchievementUnlocked(config.Achievements[i].SteamName))
				{
					waiting.Add(config.Achievements[i]);
				}
			}
		}

		// [recovered] switch reconstructed from the jump table
		private long GetCount(AchievementConfig achievement)
		{
			switch (achievement.Condition)
			{
			case AchievementCondition.TicketsCleared:
			case AchievementCondition.RoomCleared:
				return GetClearedTicketCount();
			case AchievementCondition.TierCleared:
				return Progress.Stats.GetClearedCount(achievement.Tier);
			case AchievementCondition.LuckyGlintsCaught:
				return Progress.Stats.LuckyGlintsCaught;
			case AchievementCondition.BillsEarned:
				return (long)Progress.Stats.Earned.Amount;
			case AchievementCondition.BiggestWin:
				return (long)Progress.Stats.BiggestWin.Amount;
			case AchievementCondition.JackpotsWon:
				return Progress.Stats.JackpotCount;
			case AchievementCondition.UpgradeLevel:
				return upgradesService.GetLevel(achievement.Upgrade);
			case AchievementCondition.NotesRead:
			case AchievementCondition.AllNotesRead:
				return Progress.StoryNotes.ReadCount;
			case AchievementCondition.CodePiecesFound:
				return CountFoundCodePieces();
			case AchievementCondition.VaultOpened:
				return Progress.Vault.IsOpen ? 1 : 0;
			default:
				return 0L;
			}
		}

		// [recovered]
		private bool IsEarned(AchievementConfig achievement, long count)
		{
			switch (achievement.Condition)
			{
			case AchievementCondition.RoomCleared:
				return IsRoomCleared(count);
			case AchievementCondition.AllNotesRead:
				return count >= configsProvider.GetConfig<StoryNotesConfig>().Notes.Count;
			case AchievementCondition.VaultOpened:
				return count > 0;
			case AchievementCondition.PileTopReached:
				return false;
			default:
				return count >= achievement.Threshold;
			}
		}

		// [recovered]
		private long GetClearedTicketCount()
		{
			if (TryGetRestoredRoom(out TicketRoom room))
			{
				return room.PaidTicketCount;
			}
			return Progress.TicketRooms.PaidTicketCount;
		}

		// [recovered]
		private bool IsRoomCleared(long clearedCount)
		{
			if (!TryGetRestoredRoom(out TicketRoom room))
			{
				return false;
			}
			return clearedCount >= room.GetComponent<CodeTicketDealer>().PrizeTicketCount;
		}

		// [recovered]
		private bool TryGetRestoredRoom(out TicketRoom room)
		{
			room = null;
			if (levelsService.CurrentLevel == null)
			{
				return false;
			}
			room = levelsService.CurrentLevel.Room;
			return room.IsRestored;
		}

		// [recovered]
		private int CountFoundCodePieces()
		{
			List<CodeFragmentData> fragments = Progress.Vault.Fragments;
			int count = 0;
			for (int i = 0; i < fragments.Count; i++)
			{
				if (fragments[i].IsFound)
				{
					count++;
				}
			}
			return count;
		}

		// [recovered]
		private void SendProgress(AchievementConfig achievement, long count)
		{
			if (string.IsNullOrEmpty(achievement.ProgressStat))
			{
				return;
			}
			long value = Math.Min(count, int.MaxValue);
			if (sentStats.TryGetValue(achievement.ProgressStat, out int sent) && sent == value)
			{
				return;
			}
			sentStats[achievement.ProgressStat] = (int)value;
			steamService.SetStat(achievement.ProgressStat, (int)value);
			hasUnstoredChanges = true;
		}

		// [recovered]
		private void Unlock(int waitingIndex)
		{
			steamService.UnlockAchievement(waiting[waitingIndex].SteamName);
			waiting.RemoveAt(waitingIndex);
			hasUnstoredChanges = true;
		}

		// [recovered]
		private void StoreChanges()
		{
			if (hasUnstoredChanges)
			{
				hasUnstoredChanges = false;
				steamService.StoreStats();
			}
		}
	}
}
