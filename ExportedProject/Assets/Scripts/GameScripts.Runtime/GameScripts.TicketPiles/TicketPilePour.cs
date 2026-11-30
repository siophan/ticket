using UnityEngine;

namespace GameScripts.TicketPiles
{
	public class TicketPilePour : MonoBehaviour
	{
		[field: SerializeField]
		public PileTicket[] CardVariants { get; private set; }

		[field: SerializeField]
		public int CardCount { get; private set; } = 100; // [recovered]

		[field: SerializeField]
		public int Seed { get; private set; } = 1; // [recovered]

		[field: SerializeField]
		public TicketPileSpread Spread { get; private set; }

		[field: SerializeField]
		public bool IsRound { get; private set; }

		[field: SerializeField]
		public float DropHeight { get; private set; } = 0.3f; // [recovered]

		[field: SerializeField]
		public float TiltRange { get; private set; } = 45f; // [recovered]

		[field: SerializeField]
		public float Spin { get; private set; } = 180f; // [recovered]

		[field: SerializeField]
		public float FaceGap { get; private set; } = 0.005f; // [recovered]

		[field: SerializeField]
		public float EdgeGap { get; private set; } = 0.015f; // [recovered]

		[field: SerializeField]
		public float Grip { get; private set; }

		// [recovered:inferred] gizmo color/box were lost; draws the pour's local unit box (editor only).
		private void OnDrawGizmos()
		{
			Gizmos.matrix = transform.localToWorldMatrix;
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		}
	}
}
