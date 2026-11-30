using System;
using System.Collections.Generic;
using GameScripts.Players;
using GameScripts.Services.TutorialService;
using GameScripts.TicketRooms;
using GameScripts.TicketScanners.Common;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class SendTicketTutorial : SpotlightTutorial
	{
		// [recovered]
		public SendTicketTutorial()
		{
		}

		// [recovered]
		private SendTicketTutorial(SendTicketTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
			: base(authored, config, tutorialService)
		{
		}

		// [recovered]
		public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
			return new SendTicketTutorial(this, config, tutorialService);
		}

		// [recovered]
		protected override bool IsDone(TicketRoom room)
		{
			return room.PaidTicketCount > 0 || HasQueuedTicket(room);
		}

		// [recovered]
		protected override bool IsDue(TicketRoom room)
		{
			return HasStackedPrizeTicket(room.PlayerHands);
		}

		// [recovered]
		protected override Collider FindTarget(TicketRoom room)
		{
			Vector3 position = room.PlayerHands.transform.position;
			if (!room.TryFindTicketScannerHoldingFewerThan(int.MaxValue, position, out TicketScanner nearest))
			{
				return null;
			}
			return nearest.GetComponent<Collider>();
		}

		// [recovered]
		protected override bool IsStillTarget(TicketRoom room, Collider target)
		{
			if (target && target.TryGetComponent(out TicketScanner scanner))
			{
				return scanner.HasRoom;
			}
			return false;
		}

		// [recovered]
		private static bool HasQueuedTicket(TicketRoom room)
		{
			IReadOnlyList<TicketScanner> scanners = room.TicketScanners;
			for (int i = 0; i < scanners.Count; i++)
			{
				if (scanners[i].QueuedTickets.Count > 0)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		private static bool HasStackedPrizeTicket(PlayerHands hands)
		{
			IReadOnlyList<Ticket> tickets = hands.StackedTickets;
			for (int i = 0; i < tickets.Count; i++)
			{
				if (!tickets[i].IsCodeTicket)
				{
					return true;
				}
			}
			return false;
		}
	}
}
