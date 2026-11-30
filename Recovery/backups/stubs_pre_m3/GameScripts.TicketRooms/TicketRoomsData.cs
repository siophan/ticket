using System;
using System.Collections.Generic;
using GameScripts.Levels;
using UnityEngine;

namespace GameScripts.TicketRooms
{
	[Serializable]
	public class TicketRoomsData
	{
		[field: SerializeField]
		public List<TicketRoomData> Rooms { get; private set; }

		public int PaidTicketCount => 0;

		public bool TryGetRoom(LevelId levelId, out TicketRoomData room)
		{
			room = null;
			return false;
		}

		public void SetRoom(TicketRoomData room)
		{
		}
	}
}
