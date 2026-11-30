using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Vaults
{
	[RequireComponent(typeof(TicketRoom))]
	public class CodeTicketDealer : MonoBehaviour, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private VaultCodeConfig config;

		private bool isDemo;

		private TicketRoom room;

		private bool isNextTakeForced;

		private VaultData Vault => null;

		public int CodeTicketCount => 0;

		public bool IsFragmentDue => false;

		public int PrizeTicketCount => 0;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		public void DealCodeFragmentIfDue(Ticket ticket)
		{
		}

		private bool TryFindNextFragment(out int fragmentIndex)
		{
			fragmentIndex = default;
			return false;
		}

		private bool IsDue(int fragmentIndex)
		{
			return false;
		}

		public void HandOutNextCodeTicketOnNextTake()
		{
		}
	}
}
