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
		private void Construct(IPlayerProgressService playerProgressService)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void CountRevealedTicket(Ticket ticket)
		{
		}
	}
}
