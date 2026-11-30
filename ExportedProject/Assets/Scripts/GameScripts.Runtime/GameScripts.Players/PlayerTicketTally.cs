using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerHands))]
	public class PlayerTicketTally : MonoBehaviour, IInjectable
	{
		private IUIService uiService;

		private PlayerHands hands;

		private Ticket shownTicket;

		[Inject]
		private void Construct(IUIService uiService) // [recovered]
		{
			this.uiService = uiService;
		}

		private void Awake() // [recovered]
		{
			hands = GetComponent<PlayerHands>();
		}

		// [recovered] (original inlines StopShowingTicket/StartShowingTicket)
		private void LateUpdate()
		{
			if (hands.HeldTicket != shownTicket)
			{
				StopShowingTicket();
				if (hands.HeldTicket != null)
				{
					StartShowingTicket(hands.HeldTicket);
				}
			}
		}

		private void OnDisable() // [recovered]
		{
			ForgetShownTicket();
			if (uiService.HUD != null)
			{
				uiService.HUD.SymbolTally.HideNow();
			}
		}

		private void StartShowingTicket(Ticket ticket) // [recovered]
		{
			shownTicket = ticket;
			if (!ticket.IsCodeTicket)
			{
				ticket.Print.OnSymbolFound += CountUp;
				uiService.HUD.SymbolTally.Show(ticket.Print.GetFoundCount);
			}
		}

		private void StopShowingTicket() // [recovered]
		{
			ForgetShownTicket();
			uiService.HUD.SymbolTally.Hide();
		}

		private void ForgetShownTicket() // [recovered]
		{
			if (shownTicket != null)
			{
				shownTicket.Print.OnSymbolFound -= CountUp;
			}
			shownTicket = null;
		}

		private void CountUp(TicketPrintSpot spot, int count) // [recovered]
		{
			uiService.HUD.SymbolTally.CountUp(spot.Symbol, count);
		}
	}
}
