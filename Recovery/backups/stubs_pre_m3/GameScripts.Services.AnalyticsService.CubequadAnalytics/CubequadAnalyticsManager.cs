using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.AnalyticsService.CubequadAnalytics.Client;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.Services.InputService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SettingsService;
using GameScripts.TicketTiers;
using GameScripts.UI.Buttons;
using GameScripts.Upgrades;
using UnityEngine.Localization;

namespace GameScripts.Services.AnalyticsService.CubequadAnalytics
{
	public class CubequadAnalyticsManager : IAnalyticsManager
	{
		private const int ChangedSettingsMaxLength = 200;

		private readonly CubequadAnalyticsClient client;

		private IConfigsProvider configsProvider;

		private IPlayerProgressService playerProgressService;

		private ICurrencyService currencyService;

		private IInputService inputService;

		private ISettingsService settingsService;

		private bool isSessionStarted;

		private string state;

		private int paidTicketCount;

		public bool IsReady => false;

		public string PlayerId => null;

		public float RunPlaytimeSeconds => 0f;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IPlayerProgressService playerProgressService, ICurrencyService currencyService, IInputService inputService, ISettingsService settingsService)
		{
		}

		public void Initialize(Action onInitialized = null)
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

		public void SendPaidTicketCount(int count)
		{
		}

		public void SendBoardOpened()
		{
		}

		public void SendUpgradeBought(UpgradeRank rank)
		{
		}

		private static string InEnglish(LocalizedString text)
		{
			return null;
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

		private void StartSessionOnce()
		{
		}

		private void SetHeartbeatGauges()
		{
		}

		private ulong Bills()
		{
			return 0uL;
		}

		private int CountPaidTicketsInSave()
		{
			return 0;
		}

		private int CountOwnedTiles()
		{
			return 0;
		}

		private string InputName()
		{
			return null;
		}

		private string ChangedSettings()
		{
			return null;
		}
	}
}
