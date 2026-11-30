using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Vaults
{
	[RequireComponent(typeof(BoxCollider))]
	public class CodeStandSlot : MonoBehaviour
	{
		[SerializeField]
		private Transform ticketPoint;

		[SerializeField]
		private Transform liftPoint;

		private CodeStand stand;

		[field: SerializeField]
		public NumeralPlate Plate { get; private set; }

		// [recovered]
		public CodeStand Stand
		{
			get
			{
				if ((bool)stand)
				{
					return stand;
				}
				return stand = GetComponentInParent<CodeStand>();
			}
		}

		// [recovered]
		public Transform TicketPoint => ticketPoint;

		// [recovered]
		public Transform LiftPoint => liftPoint;

		public Ticket Ticket { get; private set; }

		// [recovered]
		public bool IsTaken => Ticket != null;

		// [recovered]
		public GameObject OutlineTarget => (Ticket != null) ? Ticket.gameObject : Plate.gameObject;

		// [recovered]
		public void Hold(Ticket ticket)
		{
			Ticket = ticket;
		}

		// [recovered]
		public void Empty()
		{
			Ticket = null;
		}
	}
}
