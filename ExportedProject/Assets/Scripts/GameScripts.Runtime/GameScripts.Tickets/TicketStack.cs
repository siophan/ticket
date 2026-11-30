using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Tickets
{
	public class TicketStack : MonoBehaviour
	{
		[SerializeField]
		private float ticketSpacing = 0.0025f;

		[SerializeField]
		private float positionJitter = 0.006f;

		[SerializeField]
		private float angleJitter = 7f;

		[SerializeField]
		private float settleDuration = 0.3f;

		[SerializeField]
		private bool isInHands = true;

		private readonly List<Ticket> tickets = new List<Ticket>();

		// [recovered]
		public int Count => tickets.Count;

		// [recovered]
		public bool IsEmpty => tickets.Count == 0;

		// [recovered]
		public bool HasPrizeTicket => FindTopIndex(isCodeTicket: false) >= 0;

		// [recovered]
		public bool HasCodeTicket => FindTopIndex(isCodeTicket: true) >= 0;

		// [recovered]
		public IReadOnlyList<Ticket> Tickets => tickets;

		// [recovered:inferred] vector components lost: jitter on x/y, depth along -z (ticket face normal), spin about z
		public void Push(Ticket ticket)
		{
			float x = Random.Range(0f - positionJitter, positionJitter);
			float y = Random.Range(0f - positionJitter, positionJitter);
			float angle = Random.Range(0f - angleJitter, angleJitter);
			Quaternion localRotation = Quaternion.Euler(0f, 0f, angle);
			Vector3 localPosition = new Vector3(x, y, (float)(-tickets.Count) * ticketSpacing);
			tickets.Add(ticket);
			Settle(ticket, localPosition, localRotation);
		}

		// [recovered]
		public Ticket TakeTopPrizeTicket()
		{
			return TakeAt(FindTopIndex(isCodeTicket: false));
		}

		// [recovered]
		public Ticket TakeTopCodeTicket()
		{
			return TakeAt(FindTopIndex(isCodeTicket: true));
		}

		// [recovered] code tickets sit above prize tickets: a code search stops at the first prize ticket
		private int FindTopIndex(bool isCodeTicket)
		{
			for (int i = tickets.Count - 1; i >= 0; i--)
			{
				bool isCode = tickets[i].IsCodeTicket;
				if (isCode == isCodeTicket)
				{
					return i;
				}
				if ((isCode ? 1 : 0) < (isCodeTicket ? 1 : 0))
				{
					return -1;
				}
			}
			return -1;
		}

		// [recovered]
		private Ticket TakeAt(int index)
		{
			Ticket ticket = tickets[index];
			tickets.RemoveAt(index);
			ticket.Covering.Uncover();
			UncoverTopTicket();
			SettleFrom(index);
			return ticket;
		}

		// [recovered]
		private void UncoverTopTicket()
		{
			if (tickets.Count > 0)
			{
				tickets[tickets.Count - 1].Covering.Uncover();
			}
		}

		// [recovered]
		private void CoverTicketsUnder(Ticket ticket)
		{
			for (int i = tickets.LastIndexOf(ticket) - 1; i >= 0; i--)
			{
				if (tickets[i].Covering.IsCovered)
				{
					break;
				}
				tickets[i].Covering.Cover();
			}
		}

		// [recovered:inferred] keeps each ticket's jitter, re-stacks the depth (see Push)
		private void SettleFrom(int index)
		{
			for (int i = index; i < tickets.Count; i++)
			{
				Transform ticketTransform = tickets[i].transform;
				Vector3 localPosition = ticketTransform.localPosition;
				Quaternion localRotation = ticketTransform.localRotation;
				Settle(tickets[i], new Vector3(localPosition.x, localPosition.y, (float)(-i) * ticketSpacing), localRotation);
			}
		}

		// [recovered:inferred] Stow and Lay share one body (folded); hands stow, the table lays
		private void Settle(Ticket ticket, Vector3 localPosition, Quaternion localRotation)
		{
			if (isInHands)
			{
				ticket.Stow(base.transform, localPosition, localRotation, settleDuration, delegate
				{
					CoverTicketsUnder(ticket);
				});
			}
			else
			{
				ticket.Lay(base.transform, localPosition, localRotation, settleDuration, delegate
				{
					CoverTicketsUnder(ticket);
				});
			}
		}
	}
}
