using UnityEngine;

namespace GameScripts.TicketPiles
{
	public class TicketPileCascade
	{
		private int wakesLeft;

		public Collider Taker { get; }

		public bool IsFromTake { get; }

		public TicketPileCascade(Collider taker, int maxWakes)
		{
		}

		private TicketPileCascade(Collider taker, int maxWakes, bool isFromTake)
		{
		}

		public static TicketPileCascade OfTake(Collider taker, int maxWakes)
		{
			return null;
		}

		public bool TryUseWake()
		{
			return false;
		}
	}
}
