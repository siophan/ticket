using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Players
{
	public class PlayerStreakBreaker : MonoBehaviour, IInjectable
	{
		private IUpgradesService upgradesService;

		private StreakBreakerConfig config;

		private int ticketsInARowBelowLowestTier;

		public TicketTierId LowestTier => TicketTierId.Common;

		private bool IsBought => false;

		private int LongestRun => 0;

		[Inject]
		private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
		}

		public void CountTakenTicket(Ticket ticket)
		{
		}
	}
}
