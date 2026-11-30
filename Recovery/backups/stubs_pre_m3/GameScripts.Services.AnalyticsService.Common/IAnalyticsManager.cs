using System;
using System.Collections.Generic;
using GameScripts.TicketTiers;
using GameScripts.UI.Buttons;
using GameScripts.Upgrades;

namespace GameScripts.Services.AnalyticsService.Common
{
	public interface IAnalyticsManager
	{
		bool IsReady { get; }

		void Initialize(Action onInitialized = null);

		void EnableSending();

		void DisableSending();

		void SendMainMenuShown(bool hasGameInProgress);

		void SendNewGameStarted();

		void SendGameContinued();

		void SendLevelEntered();

		void SendLevelExited();

		void SendTicketTaken();

		void SendScratchStarted();

		void SendTicketRevealed(TicketTierId tier);

		void SendTicketsSent(int count);

		void SendTicketPaid(TicketTierId tier, int multiplier, ulong bills);

		void SendPaidTicketCount(int paidTicketCount);

		void SendBoardOpened();

		void SendUpgradeBought(UpgradeRank rank);

		void SendQuitChosen();

		void SendWishlistOpened(WishlistSource source);

		void SendCheatUsed(string cheat);

		void SendEvent(string eventName, Dictionary<string, object> properties);
	}
}
