using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Croupiers;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.TicketScanners.Common
{
	[RequireComponent(typeof(TicketStack))]
	public class TicketScannerStack : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private float sendInterval = 0.2f; // [recovered]

		private CroupierConfig croupierConfig;

		private TicketStack stack;

		private TicketRoom room;

		private float nextSendTime;

		public IReadOnlyList<Ticket> Tickets => Stack.Tickets; // [recovered]

		// [recovered]
		private TicketStack Stack
		{
			get
			{
				if ((bool)stack)
				{
					return stack;
				}
				return stack = GetComponent<TicketStack>();
			}
		}

		// [recovered]
		private TicketRoom Room
		{
			get
			{
				if ((bool)room)
				{
					return room;
				}
				return room = GetComponentInParent<TicketRoom>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			croupierConfig = configsProvider.GetConfig<CroupierConfig>();
		}

		// [recovered]
		private void Update()
		{
			SendTopTicketToMachineShortOfTickets();
		}

		// [recovered]
		public void Add(Ticket ticket)
		{
			Stack.Push(ticket);
		}

		// [recovered]
		public void RestoreTicket(Ticket ticket)
		{
			ticket.PlaceAt(transform.position, transform.rotation);
			Stack.Push(ticket);
		}

		// [recovered] TicketStack.HasPrizeTicket / TakeTopPrizeTicket and TicketScanner.Accept were inlined.
		private void SendTopTicketToMachineShortOfTickets()
		{
			if (!Stack.HasPrizeTicket)
			{
				return;
			}
			if (nextSendTime > Time.time)
			{
				return;
			}
			if (!Room.IsRestored)
			{
				return;
			}
			if (Room.TryFindTicketScannerHoldingFewerThan(croupierConfig.TicketsKeptPerMachine, transform.position, out TicketScanner nearest))
			{
				Ticket ticket = Stack.TakeTopPrizeTicket();
				nearest.Accept(ticket);
				nextSendTime = Time.time + sendInterval;
			}
		}
	}
}
