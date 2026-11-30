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
		private float sendInterval;

		private CroupierConfig croupierConfig;

		private TicketStack stack;

		private TicketRoom room;

		private float nextSendTime;

		public IReadOnlyList<Ticket> Tickets => null;

		private TicketStack Stack => null;

		private TicketRoom Room => null;

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void Update()
		{
		}

		public void Add(Ticket ticket)
		{
		}

		public void RestoreTicket(Ticket ticket)
		{
		}

		private void SendTopTicketToMachineShortOfTickets()
		{
		}
	}
}
