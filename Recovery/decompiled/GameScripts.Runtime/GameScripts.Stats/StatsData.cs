using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Currency.Common;
using GameScripts.TicketTiers;

namespace GameScripts.Stats;

[Serializable]
public class StatsData
{
	[Serializable]
	public class TierCount
	{
		private TicketTierId Tier__BackingField;

		private int Count__BackingField;

		public TicketTierId Tier
		{
			get
			{
				return Tier__BackingField;
			}
			private set
			{
				Tier__BackingField = value;
			}
		}

		public int Count
		{
			get
			{
				return Count__BackingField;
			}
			set
			{
				Count__BackingField = value;
			}
		}

		public TierCount(TicketTierId tier, int count)
		{
			Tier__BackingField = tier;
			Count__BackingField = count;
		}
	}

	private List<TierCount> ClearedByTier__BackingField;

	private int ScratchedByPlayer__BackingField;

	private int ScratchedByCroupiers__BackingField;

	private int LuckyGlintsCaught__BackingField;

	private float FoilScratchedOff__BackingField;

	private CurrencyData Earned__BackingField;

	private CurrencyData Spent__BackingField;

	private CurrencyData BiggestWin__BackingField;

	private TicketTierId BiggestWinTier__BackingField;

	private int BiggestWinMultiplier__BackingField;

	private int JackpotCount__BackingField;

	private int BestMultiplier__BackingField;

	public List<TierCount> ClearedByTier
	{
		get
		{
			return ClearedByTier__BackingField;
		}
		private set
		{
			ClearedByTier__BackingField = value;
		}
	}

	public int ScratchedByPlayer
	{
		get
		{
			return ScratchedByPlayer__BackingField;
		}
		private set
		{
			ScratchedByPlayer__BackingField = value;
		}
	}

	public int ScratchedByCroupiers
	{
		get
		{
			return ScratchedByCroupiers__BackingField;
		}
		private set
		{
			ScratchedByCroupiers__BackingField = value;
		}
	}

	public int LuckyGlintsCaught
	{
		get
		{
			return LuckyGlintsCaught__BackingField;
		}
		private set
		{
			LuckyGlintsCaught__BackingField = value;
		}
	}

	public float FoilScratchedOff
	{
		get
		{
			return FoilScratchedOff__BackingField;
		}
		private set
		{
			FoilScratchedOff__BackingField = value;
		}
	}

	public CurrencyData Earned
	{
		get
		{
			return Earned__BackingField;
		}
		private set
		{
			Earned__BackingField = value;
		}
	}

	public CurrencyData Spent
	{
		get
		{
			return Spent__BackingField;
		}
		private set
		{
			Spent__BackingField = value;
		}
	}

	public CurrencyData BiggestWin
	{
		get
		{
			return BiggestWin__BackingField;
		}
		private set
		{
			BiggestWin__BackingField = value;
		}
	}

	public TicketTierId BiggestWinTier
	{
		get
		{
			return BiggestWinTier__BackingField;
		}
		private set
		{
			BiggestWinTier__BackingField = value;
		}
	}

	public int BiggestWinMultiplier
	{
		get
		{
			return BiggestWinMultiplier__BackingField;
		}
		private set
		{
			BiggestWinMultiplier__BackingField = value;
		}
	}

	public int JackpotCount
	{
		get
		{
			return JackpotCount__BackingField;
		}
		private set
		{
			JackpotCount__BackingField = value;
		}
	}

	public int BestMultiplier
	{
		get
		{
			return BestMultiplier__BackingField;
		}
		private set
		{
			BestMultiplier__BackingField = value;
		}
	}

	public int GetClearedCount(TicketTierId tier)
	{
		//IL_0024: Expected Obj, but got I4
		//IL_002d: Expected Obj, but got I4
		//IL_0174: Expected I4, but got Obj
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		List<TierCount> list = ClearedByTier__BackingField;
		bool flag = ClearedByTier__BackingField == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				if ((nint)obj < list._size)
				{
					if (ClearedByTier__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj3 == null)
					{
						break;
					}
					list = ClearedByTier__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v6+10]");
					if ((nint)0 != (nint)tier)
					{
						obj2++;
						if (ClearedByTier__BackingField == null)
						{
							break;
						}
						obj = obj2;
						continue;
					}
					if (ClearedByTier__BackingField == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj4 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ rax_v7+14]");
					return 0;
				}
				return 0;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public void CountPaidTicket(TicketTierId tier, int multiplier, bool isJackpot, Price payout)
	{
		//IL_02b3: Expected I8, but got I4
		//IL_02c4: Expected I8, but got I4
		//IL_01c8: Expected I8, but got I4
		List<TierCount> list = ClearedByTier__BackingField;
		ulong num = 0uL;
		int count = multiplier;
		ulong num2 = 0uL;
		int num3 = default;
		while (true)
		{
			List<System.__Canon> list2 = (List<System.__Canon>)(object)ClearedByTier__BackingField;
			if ((long)num2 < (long)list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				list = ClearedByTier__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rax_v20+10]");
				if ((nint)0 != (nint)tier)
				{
					num++;
					count = 0;
					num2 = num;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ rax_v21+14]");
				_ = (nint)0 + (nint)1;
				break;
			}
			TierCount tierCount = new TierCount(TicketTierId.Common, count);
			tierCount.Tier__BackingField = tier;
			tierCount.Count__BackingField = 1;
			int version = list2._version + 1;
			list2._version = version;
			System.__Canon[] items = list2._items;
			if (list2._size >= items.Length)
			{
				((List<System.__Canon>)(object)ClearedByTier__BackingField).AddWithResize((System.__Canon)(object)tierCount);
				break;
			}
			int size = list2._size + 1;
			list2._size = size;
			items[num3] = (System.__Canon)(object)tierCount;
			break;
		}
		Price price = default;
		bool flag = price.TryGet(CurrencyId.Bills, out var thisCurrency);
		bool flag2 = !flag;
		ulong num4 = 0uL;
		if (!flag2)
		{
			ulong amount = thisCurrency.Amount;
			num4 = amount;
		}
		CurrencyData currencyData = Earned__BackingField;
		ulong num5 = currencyData.Amount__BackingField + num4;
		currencyData.Amount__BackingField = num5;
		if (isJackpot)
		{
			int num6 = JackpotCount__BackingField + 1;
			JackpotCount__BackingField = num6;
		}
		CurrencyData currencyData2 = BiggestWin__BackingField;
		bool flag3 = BestMultiplier__BackingField <= multiplier;
		int num7 = multiplier;
		if (!flag3)
		{
			num7 = BestMultiplier__BackingField;
		}
		BestMultiplier__BackingField = num7;
		if ((long)num4 > (long)currencyData2.Amount__BackingField)
		{
			currencyData2.Amount__BackingField = num4;
			BiggestWinTier__BackingField = tier;
			BiggestWinMultiplier__BackingField = multiplier;
		}
	}

	public void CountPlayerScratch(float foilArea)
	{
		float num = foilArea + FoilScratchedOff__BackingField;
		int num2 = ScratchedByPlayer__BackingField + 1;
		ScratchedByPlayer__BackingField = num2;
		FoilScratchedOff__BackingField = num;
	}

	public void CountCroupierScratch()
	{
		int num = ScratchedByCroupiers__BackingField + 1;
		ScratchedByCroupiers__BackingField = num;
	}

	public void CountLuckyGlint()
	{
		int num = LuckyGlintsCaught__BackingField + 1;
		LuckyGlintsCaught__BackingField = num;
	}

	public void CountSpent(Price price)
	{
		//IL_0039: Expected I8, but got I4
		CurrencyData currencyData = Spent__BackingField;
		bool flag = price.TryGet(CurrencyId.Bills, out var thisCurrency);
		bool flag2 = !flag;
		ulong num = 0uL;
		if (!flag2)
		{
			ulong amount = thisCurrency.Amount;
			num = amount;
		}
		ulong num2 = num + currencyData.Amount__BackingField;
		currencyData.Amount__BackingField = num2;
	}

	public void Clear()
	{
		//IL_00b6: Expected I8, but got I4
		//IL_00d3: Expected I8, but got I4
		//IL_00f0: Expected I8, but got I4
		List<TierCount> list = ClearedByTier__BackingField;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		CurrencyData currencyData = Earned__BackingField;
		ScratchedByPlayer__BackingField = 0;
		LuckyGlintsCaught__BackingField = 0;
		currencyData.Amount__BackingField = 0uL;
		CurrencyData currencyData2 = Spent__BackingField;
		currencyData2.Amount__BackingField = 0uL;
		CurrencyData currencyData3 = BiggestWin__BackingField;
		currencyData3.Amount__BackingField = 0uL;
		BiggestWinTier__BackingField = TicketTierId.Common;
		JackpotCount__BackingField = 0;
	}

	private void CountClearedTicket(TicketTierId tier)
	{
		//IL_01b1: Expected Obj, but got I4
		//IL_01c2: Expected Obj, but got I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		List<TierCount> list = ClearedByTier__BackingField;
		object obj = 0;
		IntPtr intPtr = default;
		int count = (int)(nint)intPtr;
		object obj2 = 0;
		List<System.__Canon> list2;
		while (true)
		{
			list2 = (List<System.__Canon>)(object)ClearedByTier__BackingField;
			if ((nint)obj2 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			list = ClearedByTier__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rax_v14+10]");
			if ((nint)0 != (nint)tier)
			{
				obj++;
				count = 0;
				obj2 = obj;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v15+14]");
			_ = (nint)0 + (nint)1;
			return;
		}
		TierCount tierCount = new TierCount(TicketTierId.Common, count);
		tierCount.Tier__BackingField = tier;
		tierCount.Count__BackingField = 1;
		int version = list2._version + 1;
		list2._version = version;
		System.__Canon[] items = list2._items;
		if (list2._size >= items.Length)
		{
			((List<System.__Canon>)(object)ClearedByTier__BackingField).AddWithResize((System.__Canon)(object)tierCount);
			return;
		}
		int size = list2._size + 1;
		list2._size = size;
		int num = default;
		items[num] = (System.__Canon)(object)tierCount;
	}

	private static ulong GetBills(Price price)
	{
		//IL_008f: Expected I8, but got Obj
		//IL_0081: Expected I8, but got I4
		if ((object)price != null)
		{
			if (!price.TryGet(CurrencyId.Bills, out var thisCurrency))
			{
				return 0uL;
			}
			if (thisCurrency != null)
			{
				return thisCurrency.Amount;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
	}

	public StatsData()
	{
		//IL_0014: Expected I8, but got I4
		//IL_0037: Expected I8, but got I4
		//IL_005f: Expected I8, but got I4
		List<TierCount> list = new List<TierCount>();
		ClearedByTier__BackingField = list;
		CurrencyData currencyData = new CurrencyData(CurrencyId.Bills, 0uL);
		Earned__BackingField = currencyData;
		CurrencyData currencyData2 = new CurrencyData(CurrencyId.Bills, 0uL);
		Spent__BackingField = currencyData2;
		CurrencyData currencyData3 = new CurrencyData(CurrencyId.Bills, 0uL);
		BiggestWin__BackingField = currencyData3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
