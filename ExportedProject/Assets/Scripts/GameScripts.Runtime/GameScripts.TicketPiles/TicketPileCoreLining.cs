using UnityEngine;

namespace GameScripts.TicketPiles
{
	public class TicketPileCoreLining : MonoBehaviour
	{
		[field: SerializeField]
		public PileTicket[] CardVariants { get; private set; }

		[field: SerializeField]
		public float Spacing { get; private set; } = 0.18f; // [recovered]

		[field: SerializeField]
		public float Inset { get; private set; } = 0.2f; // [recovered]

		[field: SerializeField]
		public float TiltRange { get; private set; } = 12f; // [recovered]

		[field: SerializeField]
		public int Seed { get; private set; } = 1; // [recovered]

		// [recovered:inferred] vector math lost; the core passes the running sink offset (Lower(0) once the core
		// itself has moved), so the offset is assigned, not accumulated.
		public void Lower(float distance)
		{
			transform.localPosition = Vector3.down * distance;
		}
	}
}
