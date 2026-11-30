using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AnalyticsService.CubequadAnalytics;
using GameScripts.Services.SettingsService;
using GameScripts.TicketTiers;
using GameScripts.UI.Buttons;
using GameScripts.Upgrades;

namespace GameScripts.Services.AnalyticsService.Common
{
	public class AnalyticsService : IAnalyticsService, IAnalyticsManager, IService, IInjectable
	{
		private readonly List<IAnalyticsManager> analyticsManagers;

		private ISettingsService settingsService;

		private CubequadAnalyticsManager cubequadManager;

		public bool IsReady { get; private set; }

		public string PlayerId => null;

		public float RunPlaytimeSeconds => 0f;

		[Inject]
		private void Construct(ISettingsService settingsService)
		{
		}

		public void Initialize(Action onInitialized = null)
		{
		}

		private void FollowSharingSetting()
		{
		}

		private void ApplySharingSetting(SettingId id)
		{
		}

		public void EnableSending()
		{
		}

		public void DisableSending()
		{
		}

		public void SendMainMenuShown(bool hasGameInProgress)
		{
		}

		public void SendNewGameStarted()
		{
		}

		public void SendGameContinued()
		{
		}

		public void SendLevelEntered()
		{
		}

		public void SendLevelExited()
		{
		}

		public void SendTicketTaken()
		{
		}

		public void SendScratchStarted()
		{
		}

		public void SendTicketRevealed(TicketTierId tier)
		{
		}

		public void SendTicketsSent(int count)
		{
		}

		public void SendTicketPaid(TicketTierId tier, int multiplier, ulong bills)
		{
		}

		public void SendPaidTicketCount(int paidTicketCount)
		{
		}

		public void SendBoardOpened()
		{
		}

		public void SendUpgradeBought(UpgradeRank rank)
		{
		}

		public void SendQuitChosen()
		{
		}

		public void SendWishlistOpened(WishlistSource source)
		{
		}

		public void SendCheatUsed(string cheat)
		{
		}

		public void SendEvent(string eventName, Dictionary<string, object> properties)
		{
		}
	}
}
