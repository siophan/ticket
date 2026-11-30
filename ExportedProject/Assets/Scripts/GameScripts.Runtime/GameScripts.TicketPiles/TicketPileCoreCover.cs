using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.TicketPiles
{
	[RequireComponent(typeof(TicketPile))]
	public class TicketPileCoreCover : MonoBehaviour
	{
		[Serializable]
		public class PutAwayCards
		{
			[field: SerializeField]
			public int PileId { get; private set; }

			[field: SerializeField]
			public int PourFingerprint { get; private set; }

			[field: SerializeField]
			public int[] CardIndices { get; private set; }

			// [recovered]
			public PutAwayCards(int pileId, int pourFingerprint, int[] cardIndices)
			{
				PileId = pileId;
				PourFingerprint = pourFingerprint;
				CardIndices = cardIndices;
			}
		}

		[SerializeField]
		private PileTicket[] cardVariants;

		[SerializeField]
		private float smallestPatch = 0.01f; // [recovered]

		[SerializeField]
		private float outlineOverSlope = 0.65f; // [recovered]

		[SerializeField]
		private float pointRadius = 0.5f; // [recovered]

		[SerializeField]
		private float shoulderPerMeterDown = 0.2f; // [recovered]

		[SerializeField]
		private int seed = 1; // [recovered]

		[SerializeField]
		private PutAwayCards[] cardsPutAway = Array.Empty<PutAwayCards>(); // [recovered]

		public IReadOnlyList<PutAwayCards> CardsPutAway => cardsPutAway; // [recovered]

		internal PileTicket[] CardVariants => cardVariants; // [recovered]

		internal float SmallestPatch => smallestPatch;

		internal float OutlineOverSlope => outlineOverSlope;

		internal float PointRadius => pointRadius;

		internal float ShoulderPerMeterDown => shoulderPerMeterDown;

		internal int Seed => seed;
	}
}
