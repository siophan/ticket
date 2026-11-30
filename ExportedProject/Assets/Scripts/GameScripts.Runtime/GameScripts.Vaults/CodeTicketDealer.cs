using System.Collections.Generic;
using GameScripts.Configs;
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

		// [recovered]
		private VaultData Vault => playerProgressService.PlayerProgress.Vault;

		// [recovered] number of code tickets this build hands out (demo: only the demo ones)
		public int CodeTicketCount
		{
			get
			{
				List<CodeFragmentData> fragments = Vault.Fragments;
				int count = 0;
				while (count < fragments.Count)
				{
					if (!fragments[count].IsHandedOut && isDemo && !config.IsInDemo(count))
					{
						break;
					}
					count++;
				}
				return count;
			}
		}

		// [recovered]
		public bool IsFragmentDue => TryFindNextFragment(out int fragmentIndex) && IsDue(fragmentIndex);

		// [recovered]
		public int PrizeTicketCount => room.TotalTicketCount - CodeTicketCount;

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
			this.playerProgressService = playerProgressService;
			config = configsProvider.GetConfig<VaultCodeConfig>();
			isDemo = configsProvider.GetConfig<GameConfig>().IsDemo;
		}

		// [recovered]
		private void Awake()
		{
			room = GetComponent<TicketRoom>();
		}

		// [recovered]
		public void DealCodeFragmentIfDue(Ticket ticket)
		{
			if (TryFindNextFragment(out int fragmentIndex) && IsDue(fragmentIndex))
			{
				isNextTakeForced = false;
				Vault.Fragments[fragmentIndex].HandOut();
				ticket.CarryCodeFragment(fragmentIndex);
				playerProgressService.Save();
			}
		}

		// [recovered]
		private bool TryFindNextFragment(out int fragmentIndex)
		{
			List<CodeFragmentData> fragments = Vault.Fragments;
			for (fragmentIndex = 0; fragmentIndex < fragments.Count; fragmentIndex++)
			{
				if (!fragments[fragmentIndex].IsHandedOut)
				{
					if (!isDemo)
					{
						return true;
					}
					return config.IsInDemo(fragmentIndex);
				}
			}
			return false;
		}

		// [recovered] Math.Ceiling confirmed from GameAssembly (roundsd imm 0xA)
		private bool IsDue(int fragmentIndex)
		{
			if (isNextTakeForced)
			{
				return true;
			}
			if (isDemo)
			{
				return room.PaidTicketCount >= Vault.Fragments[fragmentIndex].HandOutScan;
			}
			VaultCodeConfig.FragmentHandOut handOut = config.HandOuts[fragmentIndex];
			if (handOut.IsLastTicket)
			{
				return room.TicketsInPiles == 0;
			}
			return room.TakenCardCount >= Mathf.CeilToInt(PrizeTicketCount * handOut.ShareOfRoom);
		}

		// [recovered]
		public void HandOutNextCodeTicketOnNextTake()
		{
			isNextTakeForced = true;
		}
	}
}
