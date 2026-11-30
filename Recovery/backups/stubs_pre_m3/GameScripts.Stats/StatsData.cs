using System;
using System.Collections.Generic;
using GameScripts.Currency.Common;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Stats
{
	[Serializable]
	public class StatsData
	{
		[Serializable]
		public class TierCount
		{
			[field: SerializeField]
			public TicketTierId Tier { get; private set; }

			[field: SerializeField]
			public int Count { get; set; }

			public TierCount(TicketTierId tier, int count)
			{
			}
		}

		[field: SerializeField]
		public List<TierCount> ClearedByTier { get; private set; }

		[field: SerializeField]
		public int ScratchedByPlayer { get; private set; }

		[field: SerializeField]
		public int ScratchedByCroupiers { get; private set; }

		[field: SerializeField]
		public int LuckyGlintsCaught { get; private set; }

		[field: SerializeField]
		public float FoilScratchedOff { get; private set; }

		[field: SerializeField]
		public CurrencyData Earned { get; private set; }

		[field: SerializeField]
		public CurrencyData Spent { get; private set; }

		[field: SerializeField]
		public CurrencyData BiggestWin { get; private set; }

		[field: SerializeField]
		public TicketTierId BiggestWinTier { get; private set; }

		[field: SerializeField]
		public int BiggestWinMultiplier { get; private set; }

		[field: SerializeField]
		public int JackpotCount { get; private set; }

		[field: SerializeField]
		public int BestMultiplier { get; private set; }

		public int GetClearedCount(TicketTierId tier)
		{
			return 0;
		}

		public void CountPaidTicket(TicketTierId tier, int multiplier, bool isJackpot, Price payout)
		{
		}

		public void CountPlayerScratch(float foilArea)
		{
		}

		public void CountCroupierScratch()
		{
		}

		public void CountLuckyGlint()
		{
		}

		public void CountSpent(Price price)
		{
		}

		public void Clear()
		{
		}

		private void CountClearedTicket(TicketTierId tier)
		{
		}

		private static ulong GetBills(Price price)
		{
			return 0uL;
		}
	}
}
