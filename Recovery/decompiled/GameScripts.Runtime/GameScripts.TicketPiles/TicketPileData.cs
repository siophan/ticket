using System;
using System.Collections.Generic;

namespace GameScripts.TicketPiles;

[Serializable]
public class TicketPileData
{
	public int PileId
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public int PourFingerprint
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public List<int> TakenCards
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public byte[] MovedCardPoses
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public List<int> FallingCards
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool JoinedLate
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public TicketPileData(int pileId, int pourFingerprint, List<int> takenCards, byte[] movedCardPoses, List<int> fallingCards, bool joinedLate)
	{
		PileId__BackingField = pileId;
		PourFingerprint__BackingField = pourFingerprint;
		TakenCards__BackingField = takenCards;
		byte[] array = default;
		MovedCardPoses__BackingField = array;
		List<int> list = default;
		FallingCards__BackingField = list;
		bool flag = default;
		JoinedLate__BackingField = flag;
	}
}
