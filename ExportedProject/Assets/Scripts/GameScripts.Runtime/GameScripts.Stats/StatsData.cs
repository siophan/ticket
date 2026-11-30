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

			// [recovered]
			public TierCount(TicketTierId tier, int count)
			{
				Tier = tier;
				Count = count;
			}
		}

		// [recovered] initializer from .ctor
		[field: SerializeField]
		public List<TierCount> ClearedByTier { get; private set; } = new List<TierCount>();

		[field: SerializeField]
		public int ScratchedByPlayer { get; private set; }

		[field: SerializeField]
		public int ScratchedByCroupiers { get; private set; }

		[field: SerializeField]
		public int LuckyGlintsCaught { get; private set; }

		[field: SerializeField]
		public float FoilScratchedOff { get; private set; }

		// [recovered] initializer from .ctor
		[field: SerializeField]
		public CurrencyData Earned { get; private set; } = new CurrencyData(CurrencyId.Bills, 0uL);

		// [recovered] initializer from .ctor
		[field: SerializeField]
		public CurrencyData Spent { get; private set; } = new CurrencyData(CurrencyId.Bills, 0uL);

		// [recovered] initializer from .ctor
		[field: SerializeField]
		public CurrencyData BiggestWin { get; private set; } = new CurrencyData(CurrencyId.Bills, 0uL);

		[field: SerializeField]
		public TicketTierId BiggestWinTier { get; private set; }

		[field: SerializeField]
		public int BiggestWinMultiplier { get; private set; }

		[field: SerializeField]
		public int JackpotCount { get; private set; }

		[field: SerializeField]
		public int BestMultiplier { get; private set; }

		// [recovered]
		public int GetClearedCount(TicketTierId tier)
		{
			for (int i = 0; i < ClearedByTier.Count; i++)
			{
				if (ClearedByTier[i].Tier == tier)
				{
					return ClearedByTier[i].Count;
				}
			}
			return 0;
		}

		// [recovered]
		public void CountPaidTicket(TicketTierId tier, int multiplier, bool isJackpot, Price payout)
		{
			CountClearedTicket(tier);
			ulong bills = GetBills(payout);
			Earned.Amount += bills;
			if (isJackpot)
			{
				JackpotCount++;
			}
			BestMultiplier = Mathf.Max(BestMultiplier, multiplier);
			if (bills > BiggestWin.Amount)
			{
				BiggestWin.Amount = bills;
				BiggestWinTier = tier;
				BiggestWinMultiplier = multiplier;
			}
		}

		// [recovered]
		public void CountPlayerScratch(float foilArea)
		{
			ScratchedByPlayer++;
			FoilScratchedOff += foilArea;
		}

		// [recovered]
		public void CountCroupierScratch()
		{
			ScratchedByCroupiers++;
		}

		// [recovered]
		public void CountLuckyGlint()
		{
			LuckyGlintsCaught++;
		}

		// [recovered]
		public void CountSpent(Price price)
		{
			Spent.Amount += GetBills(price);
		}

		// [recovered]
		public void Clear()
		{
			ClearedByTier.Clear();
			ScratchedByPlayer = 0;
			ScratchedByCroupiers = 0;
			LuckyGlintsCaught = 0;
			FoilScratchedOff = 0f;
			Earned.Amount = 0uL;
			Spent.Amount = 0uL;
			BiggestWin.Amount = 0uL;
			BiggestWinTier = TicketTierId.Common;
			BiggestWinMultiplier = 0;
			JackpotCount = 0;
			BestMultiplier = 0;
		}

		// [recovered]
		private void CountClearedTicket(TicketTierId tier)
		{
			for (int i = 0; i < ClearedByTier.Count; i++)
			{
				if (ClearedByTier[i].Tier == tier)
				{
					ClearedByTier[i].Count++;
					return;
				}
			}
			ClearedByTier.Add(new TierCount(tier, 1));
		}

		// [recovered]
		private static ulong GetBills(Price price)
		{
			if (!price.TryGet(CurrencyId.Bills, out GameScripts.Currency.Common.Currency bills))
			{
				return 0uL;
			}
			return bills.Amount;
		}
	}
}
