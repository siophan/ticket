using GameScripts.Core.Common;
using GameScripts.FloorMaps;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.TicketScanners.Common;
using UnityEngine;

namespace GameScripts.Croupiers
{
	public class CroupierLobby : MonoBehaviour, IInjectable
	{
		[field: SerializeField]
		public TicketRoom Room { get; private set; }

		[field: SerializeField]
		public FloorMap FloorMap { get; private set; }

		[field: SerializeField]
		public TicketScannerStack ScannerStack { get; private set; }

		[field: SerializeField]
		public FoundTray FoundTray { get; private set; }

		[field: SerializeField]
		public Transform UnloadPoint { get; private set; }

		// [recovered] the shipped body is literally "return false"
		public bool IsReserved(PileTicket card)
		{
			return false;
		}
	}
}
