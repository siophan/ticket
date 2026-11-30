using GameScripts.Core.Common;
using GameScripts.FloorMaps;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.TicketScanners.Common;
using UnityEngine;

namespace GameScripts.Croupiers;

public class CroupierLobby : MonoBehaviour, IInjectable
{
	public TicketRoom Room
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

	public FloorMap FloorMap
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

	public TicketScannerStack ScannerStack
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

	public FoundTray FoundTray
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

	public Transform UnloadPoint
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

	public bool IsReserved(PileTicket card)
	{
		return false;
	}
}
