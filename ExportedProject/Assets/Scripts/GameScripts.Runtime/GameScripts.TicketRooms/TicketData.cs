using System;
using System.Collections.Generic;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketRooms
{
	[Serializable]
	public class TicketData
	{
		[field: SerializeField]
		public int PileId { get; private set; }

		[field: SerializeField]
		public int CardIndex { get; private set; }

		[field: SerializeField]
		public TicketTierId Tier { get; private set; }

		[field: SerializeField]
		public List<TicketTierId> Symbols { get; private set; }

		[field: SerializeField]
		public bool IsRevealed { get; private set; }

		[field: SerializeField]
		public byte[] Scratches { get; private set; }

		[field: SerializeField]
		public TicketPlace Place { get; private set; }

		[field: SerializeField]
		public Vector3 Position { get; private set; }

		[field: SerializeField]
		public Quaternion Rotation { get; private set; }

		[field: SerializeField]
		public int TicketScannerId { get; private set; }

		[field: SerializeField]
		public bool IsCodeTicket { get; private set; }

		[field: SerializeField]
		public int CodeFragmentIndex { get; private set; }

		[field: SerializeField]
		public int CodeStandSlot { get; private set; }

		[field: SerializeField]
		public int CroupierNumber { get; private set; }

		// [recovered]
		public TicketData(int pileId, int cardIndex, TicketTierId tier, List<TicketTierId> symbols, bool isRevealed, byte[] scratches, TicketPlace place, Vector3 position, Quaternion rotation, int ticketScannerId, bool isCodeTicket, int codeFragmentIndex, int codeStandSlot, int croupierNumber)
		{
			Symbols = symbols;
			PileId = pileId;
			CardIndex = cardIndex;
			Tier = tier;
			IsRevealed = isRevealed;
			Scratches = scratches;
			Place = place;
			Position = position;
			TicketScannerId = ticketScannerId;
			IsCodeTicket = isCodeTicket;
			CodeFragmentIndex = codeFragmentIndex;
			CodeStandSlot = codeStandSlot;
			CroupierNumber = croupierNumber;
			Rotation = rotation;
		}
	}
}
