using UnityEngine;

namespace GameScripts.TicketPiles
{
	public class TicketPileCascade
	{
		private int wakesLeft;

		public Collider Taker { get; }

		public bool IsFromTake { get; }

		// [recovered]
		public TicketPileCascade(Collider taker, int maxWakes)
			: this(taker, maxWakes, isFromTake: false)
		{
		}

		// [recovered]
		private TicketPileCascade(Collider taker, int maxWakes, bool isFromTake)
		{
			Taker = taker;
			wakesLeft = maxWakes;
			IsFromTake = isFromTake;
		}

		// [recovered]
		public static TicketPileCascade OfTake(Collider taker, int maxWakes)
		{
			return new TicketPileCascade(taker, maxWakes, isFromTake: true);
		}

		// [recovered]
		public bool TryUseWake()
		{
			if (wakesLeft > 0)
			{
				wakesLeft--;
				return true;
			}
			return false;
		}
	}
}
