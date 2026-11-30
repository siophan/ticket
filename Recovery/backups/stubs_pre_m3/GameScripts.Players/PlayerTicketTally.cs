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
		private void Construct(IUIService uiService)
		{
		}

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		private void StartShowingTicket(Ticket ticket)
		{
		}

		private void StopShowingTicket()
		{
		}

		private void ForgetShownTicket()
		{
		}

		private void CountUp(TicketPrintSpot spot, int count)
		{
		}
	}
}
