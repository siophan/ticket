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

			public PutAwayCards(int pileId, int pourFingerprint, int[] cardIndices)
			{
			}
		}

		[SerializeField]
		private PileTicket[] cardVariants;

		[SerializeField]
		private float smallestPatch;

		[SerializeField]
		private float outlineOverSlope;

		[SerializeField]
		private float pointRadius;

		[SerializeField]
		private float shoulderPerMeterDown;

		[SerializeField]
		private int seed;

		[SerializeField]
		private PutAwayCards[] cardsPutAway;

		public IReadOnlyList<PutAwayCards> CardsPutAway => null;

		internal PileTicket[] CardVariants => null;

		internal float SmallestPatch => 0f;

		internal float OutlineOverSlope => 0f;

		internal float PointRadius => 0f;

		internal float ShoulderPerMeterDown => 0f;

		internal int Seed => 0;
	}
}
