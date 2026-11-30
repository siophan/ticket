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

		// [recovered] after LongestRun tickets in a row below the config tier, the next take is forced to at least that tier
		public TicketTierId LowestTier
		{
			get
			{
				if (!IsBought || ticketsInARowBelowLowestTier < LongestRun)
				{
					return TicketTierId.Common;
				}
				return config.LowestTier;
			}
		}

		private bool IsBought => upgradesService.GetLevel(UpgradeId.StreakBreaker) > 0; // [recovered]

		// [recovered:inferred] GetValue base value constant lost; 0 assumed (upgrade ranks supply the run length)
		private int LongestRun => (int)upgradesService.GetValue(UpgradeId.StreakBreaker, 0f);

		[Inject]
		private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider) // [recovered]
		{
			this.upgradesService = upgradesService;
			config = configsProvider.GetConfig<StreakBreakerConfig>();
		}

		public void CountTakenTicket(Ticket ticket) // [recovered]
		{
			if (!ticket.IsCodeTicket)
			{
				if (ticket.Tier < config.LowestTier)
				{
					ticketsInARowBelowLowestTier++;
				}
				else
				{
					ticketsInARowBelowLowestTier = 0;
				}
			}
		}
	}
}
