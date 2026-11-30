using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.TicketPiles
{
	[Serializable]
	public class TicketPileData
	{
		[field: SerializeField]
		public int PileId { get; private set; }

		[field: SerializeField]
		public int PourFingerprint { get; private set; }

		[field: SerializeField]
		public List<int> TakenCards { get; private set; }

		[field: SerializeField]
		public byte[] MovedCardPoses { get; private set; }

		[field: SerializeField]
		public List<int> FallingCards { get; private set; }

		[field: SerializeField]
		public bool JoinedLate { get; private set; }

		// [recovered]
		public TicketPileData(int pileId, int pourFingerprint, List<int> takenCards, byte[] movedCardPoses, List<int> fallingCards, bool joinedLate)
		{
			PileId = pileId;
			PourFingerprint = pourFingerprint;
			TakenCards = takenCards;
			MovedCardPoses = movedCardPoses;
			FallingCards = fallingCards;
			JoinedLate = joinedLate;
		}
	}
}
