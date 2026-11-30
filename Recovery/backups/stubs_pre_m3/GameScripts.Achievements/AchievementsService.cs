using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SteamService;
using GameScripts.Services.UpdateProvider;
using GameScripts.TicketRooms;
using GameScripts.Upgrades;

namespace GameScripts.Achievements
{
	public class AchievementsService : IAchievementsService, IService, IInjectable
	{
		private readonly List<AchievementConfig> waiting;

		private readonly Dictionary<string, int> sentStats;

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

		private PlayerProgress Progress => null;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, IUpdateProvider updateProvider, ISteamService steamService, IUpgradesService upgradesService, ILevelsService levelsService)
		{
		}

		public void Initialize()
		{
		}

		public void ReportMoment(AchievementCondition moment)
		{
		}

		private void Update()
		{
		}

		private void CheckAchievements()
		{
		}

		private bool IsReady()
		{
			return false;
		}

		private void ReadWaitingList()
		{
		}

		private long GetCount(AchievementConfig achievement)
		{
			return 0L;
		}

		private bool IsEarned(AchievementConfig achievement, long count)
		{
			return false;
		}

		private long GetClearedTicketCount()
		{
			return 0L;
		}

		private bool IsRoomCleared(long clearedCount)
		{
			return false;
		}

		private bool TryGetRestoredRoom(out TicketRoom room)
		{
			room = null;
			return false;
		}

		private int CountFoundCodePieces()
		{
			return 0;
		}

		private void SendProgress(AchievementConfig achievement, long count)
		{
		}

		private void Unlock(int waitingIndex)
		{
		}

		private void StoreChanges()
		{
		}
	}
}
