using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Tickets
{
	public class TicketStack : MonoBehaviour
	{
		[SerializeField]
		private float ticketSpacing;

		[SerializeField]
		private float positionJitter;

		[SerializeField]
		private float angleJitter;

		[SerializeField]
		private float settleDuration;

		[SerializeField]
		private bool isInHands;

		private readonly List<Ticket> tickets;

		public int Count => 0;

		public bool IsEmpty => false;

		public bool HasPrizeTicket => false;

		public bool HasCodeTicket => false;

		public IReadOnlyList<Ticket> Tickets => null;

		public void Push(Ticket ticket)
		{
		}

		public Ticket TakeTopPrizeTicket()
		{
			return null;
		}

		public Ticket TakeTopCodeTicket()
		{
			return null;
		}

		private int FindTopIndex(bool isCodeTicket)
		{
			return 0;
		}

		private Ticket TakeAt(int index)
		{
			return null;
		}

		private void UncoverTopTicket()
		{
		}

		private void CoverTicketsUnder(Ticket ticket)
		{
		}

		private void SettleFrom(int index)
		{
		}

		private void Settle(Ticket ticket, Vector3 localPosition, Quaternion localRotation)
		{
		}
	}
}
