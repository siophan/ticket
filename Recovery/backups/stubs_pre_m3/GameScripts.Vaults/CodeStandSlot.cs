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

		public CodeStand Stand => null;

		public Transform TicketPoint => null;

		public Transform LiftPoint => null;

		public Ticket Ticket { get; private set; }

		public bool IsTaken => false;

		public GameObject OutlineTarget => null;

		public void Hold(Ticket ticket)
		{
		}

		public void Empty()
		{
		}
	}
}
