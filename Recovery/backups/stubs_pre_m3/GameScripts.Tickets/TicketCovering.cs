using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Tickets
{
	public class TicketCovering : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer card;

		[SerializeField]
		private TrailRenderer flightTrail;

		private Ticket ticket;

		private ShadowCastingMode uncoveredShadowCasting;

		public bool IsCovered { get; private set; }

		private Ticket Ticket => null;

		public void Cover()
		{
		}

		public void Uncover()
		{
		}
	}
}
