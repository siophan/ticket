using UnityEngine;

namespace GameScripts.TicketPiles
{
	public class TicketPileCoreLining : MonoBehaviour
	{
		[field: SerializeField]
		public PileTicket[] CardVariants { get; private set; }

		[field: SerializeField]
		public float Spacing { get; private set; }

		[field: SerializeField]
		public float Inset { get; private set; }

		[field: SerializeField]
		public float TiltRange { get; private set; }

		[field: SerializeField]
		public int Seed { get; private set; }

		public void Lower(float distance)
		{
		}
	}
}
