using GameScripts.Core.Common;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerHands))]
	public class PlayerStats : MonoBehaviour, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private PlayerHands hands;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService) // [recovered]
		{
			this.playerProgressService = playerProgressService;
		}

		private void Awake() // [recovered]
		{
			hands = GetComponent<PlayerHands>();
		}

		private void OnEnable() // [recovered]
		{
			hands.OnTicketRevealed += CountRevealedTicket;
		}

		private void OnDisable() // [recovered]
		{
			hands.OnTicketRevealed -= CountRevealedTicket;
		}

		private void CountRevealedTicket(Ticket ticket) // [recovered]
		{
			if (!ticket.IsCodeTicket)
			{
				playerProgressService.PlayerProgress.Stats.CountPlayerScratch(ticket.FoilArea);
			}
		}
	}
}
