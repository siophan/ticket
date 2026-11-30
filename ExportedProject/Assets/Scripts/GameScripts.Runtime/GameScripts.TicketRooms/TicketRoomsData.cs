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
		public List<TicketRoomData> Rooms { get; private set; } = new List<TicketRoomData>(); // [recovered]

		// [recovered]
		public int PaidTicketCount
		{
			get
			{
				int total = 0;
				for (int i = 0; i < Rooms.Count; i++)
				{
					total += Rooms[i].PaidTicketCount;
				}
				return total;
			}
		}

		// [recovered]
		public bool TryGetRoom(LevelId levelId, out TicketRoomData room)
		{
			for (int i = 0; i < Rooms.Count; i++)
			{
				if (Rooms[i].LevelId == levelId)
				{
					room = Rooms[i];
					return true;
				}
			}
			room = null;
			return false;
		}

		// [recovered]
		public void SetRoom(TicketRoomData room)
		{
			for (int i = 0; i < Rooms.Count; i++)
			{
				if (Rooms[i].LevelId == room.LevelId)
				{
					Rooms[i] = room;
					return;
				}
			}
			Rooms.Add(room);
		}
	}
}
