using UnityEngine;

namespace GameScripts.TicketPiles
{
	public class TicketPilePour : MonoBehaviour
	{
		[field: SerializeField]
		public PileTicket[] CardVariants { get; private set; }

		[field: SerializeField]
		public int CardCount { get; private set; }

		[field: SerializeField]
		public int Seed { get; private set; }

		[field: SerializeField]
		public TicketPileSpread Spread { get; private set; }

		[field: SerializeField]
		public bool IsRound { get; private set; }

		[field: SerializeField]
		public float DropHeight { get; private set; }

		[field: SerializeField]
		public float TiltRange { get; private set; }

		[field: SerializeField]
		public float Spin { get; private set; }

		[field: SerializeField]
		public float FaceGap { get; private set; }

		[field: SerializeField]
		public float EdgeGap { get; private set; }

		[field: SerializeField]
		public float Grip { get; private set; }

		private void OnDrawGizmos()
		{
		}
	}
}
