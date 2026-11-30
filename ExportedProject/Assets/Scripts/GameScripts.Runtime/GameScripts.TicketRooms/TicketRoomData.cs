using System;
using System.Collections.Generic;
using GameScripts.Croupiers;
using GameScripts.Levels;
using GameScripts.TicketPiles;
using UnityEngine;

namespace GameScripts.TicketRooms
{
	[Serializable]
	public class TicketRoomData
	{
		[field: SerializeField]
		public LevelId LevelId { get; private set; }

		[field: SerializeField]
		public int PaidTicketCount { get; private set; }

		[field: SerializeField]
		public List<TicketPileData> Piles { get; private set; }

		[field: SerializeField]
		public List<TicketData> Tickets { get; private set; }

		[field: SerializeField]
		public List<CroupierData> Croupiers { get; private set; }

		[field: SerializeField]
		public int SunkCoreSteps { get; private set; }

		[field: SerializeField]
		public float SunkCoreDepth { get; private set; }

		[field: SerializeField]
		public bool BuriedHiddenCardsReturned { get; private set; }

		[field: SerializeField]
		public bool HasPlayerPosition { get; private set; }

		[field: SerializeField]
		public Vector3 PlayerPosition { get; private set; }

		// [recovered] (SunkCoreSteps is not written by the ctor in the original)
		public TicketRoomData(LevelId levelId, int paidTicketCount, List<TicketPileData> piles, List<TicketData> tickets, List<CroupierData> croupiers, float sunkCoreDepth, bool buriedHiddenCardsReturned, Vector3 playerPosition)
		{
			LevelId = levelId;
			PaidTicketCount = paidTicketCount;
			Piles = piles;
			Tickets = tickets;
			Croupiers = croupiers;
			BuriedHiddenCardsReturned = buriedHiddenCardsReturned;
			SunkCoreDepth = sunkCoreDepth;
			HasPlayerPosition = true;
			PlayerPosition = playerPosition;
		}
	}
}
