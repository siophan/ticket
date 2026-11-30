using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PaperDrapeService;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GameScripts.PaperDrape;

public class TicketRoomDrape : MonoBehaviour, IInjectable
{
	private class Reshape
	{
		public readonly int Sheet;

		public readonly float[] From;

		public readonly float[] To;

		public readonly float[] Current;

		public float Elapsed;

		public Reshape(int sheet)
		{
			float[] array = new float[210];
			From = array;
			float[] to = new float[210];
			To = to;
			float[] current = new float[210];
			Current = current;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			Sheet = sheet;
		}
	}

	private sealed class _003C_003Ec__DisplayClass42_0
	{
		public int sheet;

		internal bool _003CStopDraping_003Eb__0(Reshape reshape)
		{
			//IL_0053: Expected I4, but got Obj
			//IL_0031: Expected Obj, but got I4
			if (reshape != null)
			{
				object obj = reshape.Sheet - sheet;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private sealed class _003C_003Ec__DisplayClass50_0
	{
		public int sheet;

		internal bool _003CShowShape_003Eb__0(Reshape reshape)
		{
			//IL_0053: Expected I4, but got Obj
			//IL_0031: Expected Obj, but got I4
			if (reshape != null)
			{
				object obj = reshape.Sheet - sheet;
				return obj == null;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private const int MaxHitsPerRay = 3;

	private const int MaxSupports = 4;

	private const int MaxOverlaps = 24;

	private const int RaysBatchSheets = 2048;

	private const int MaxEasingCards = 256;

	private const float OverlapDepth = 0.03f;

	private TicketRoom room;

	private readonly List<TicketPile> piles;

	private readonly Dictionary<TicketPile, int> pileFirstSheets;

	private readonly HashSet<int> pendingSheets;

	private readonly List<int> pendingList;

	private readonly List<Reshape> reshapes;

	private readonly HashSet<int> sheetsWithOwnSlot;

	private NativeArray<PaperSheet> sheets;

	private NativeHashMap<ulong, int> colliderSheets;

	private PileTicket[] cards;

	private int[] supports;

	private int[] restingCounts;

	private bool[] settled;

	private int[] sheetSlots;

	private int firstSlot;

	private int pouredSlotCount;

	private IPaperDrapeService paperDrapeService;

	private PaperDrapeConfig config;

	private int SheetCount
	{
		get
		{
			//IL_000a: Expected I4, but got Obj
			//IL_003d: Expected I4, but got Obj
			int num = (int)cards;
			if (cards != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnVal2 @ rax_v1 (System.Int32)+18]");
				return 0;
			}
			return (int)cards;
		}
	}

	private void Construct(IPaperDrapeService paperDrapeService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.paperDrapeService = paperDrapeService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v122 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v4+8]");
		PaperDrapeConfig paperDrapeConfig = ((IConfigsProvider)0).GetConfig<PaperDrapeConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rax_v5 (GameScripts.PaperDrape.PaperDrapeConfig)+8] (should have been resolved before IL gen)");
		PaperDrapeConfig paperDrapeConfig2 = default;
		config = paperDrapeConfig2;
	}

	private void Start()
	{
		TicketRoom ticketRoom = room;
		if (!ticketRoom.IsRestored__BackingField)
		{
			Action value = DrapeEveryCard;
			ticketRoom.OnRestored += value;
		}
		else
		{
			DrapeEveryCard();
		}
	}

	private void Update()
	{
		AdvanceReshapes();
	}

	private void LateUpdate()
	{
		DrapePendingCards();
	}

	private unsafe void OnDestroy()
	{
		//IL_027d: Expected Obj, but got I
		//IL_0286: Expected Obj, but got I4
		//IL_0237: Expected Obj, but got I4
		//IL_05aa: Invalid comparison between VT and I4
		//IL_0420: Invalid comparison between VT and I4
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Expected VT, but got Unknown
		//IL_0410: Expected Ref, but got VT
		//IL_0447: Invalid comparison between VT and I4
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Expected VT, but got Unknown
		//IL_046f: Expected Ref, but got VT
		//IL_0311: Expected I, but got Obj
		//IL_059a: Expected Obj, but got I4
		//IL_0349: Expected Obj, but got I
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_03bf: Expected Obj, but got I
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected Obj, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected Obj, but got Unknown
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected Obj, but got Unknown
		Action action = DrapeEveryCard;
		bool flag = (object)room == null;
		Action action2 = action;
		if (!flag)
		{
			room.OnRestored -= action;
			List<TicketPile> list = piles;
			bool flag2 = piles == null;
			Action action3 = null;
			int num = 0;
			Action action4 = null;
			action2 = null;
			if (!flag2)
			{
				TicketPile ticketPile = default;
				HashSet<int>.Enumerator enumerator = default;
				object obj10 = default;
				while (true)
				{
					if ((nint)action4 < list._size)
					{
						action2 = (Action)(object)piles;
						if (piles == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						Action<PileTicket> action5 = FollowMadeCard;
						bool flag3 = (object)ticketPile == null;
						action2 = (Action)(object)action5;
						if (flag3)
						{
							break;
						}
						ticketPile.OnCardMade -= action5;
						Action<PileTicket> value = ReleaseSupportsOf;
						ticketPile.OnCardWoken -= value;
						Action<PileTicket> value2 = RedrapeWhereItLies;
						ticketPile.OnCardFrozen -= value2;
						Action<IReadOnlyList<PileTicket>, Vector3> value3 = (Action<IReadOnlyList<PileTicket>, Vector3>)new Action<System.__Canon, Vector3>(FollowShiftedCards);
						ticketPile.OnCardsShifted -= value3;
						Action<PileTicket, Ticket> value4 = HandOverShape;
						ticketPile.OnCardTaken -= value4;
						Action<PileTicket> value5 = StopDraping;
						ticketPile.OnCardReturnedToCone -= value5;
						action3 = (Action)(action3 + 1);
						list = piles;
						bool flag4 = piles == null;
						action2 = action3;
						if (flag4)
						{
							break;
						}
						num = 0;
						action4 = action3;
						continue;
					}
					if (pouredSlotCount > 0)
					{
						bool flag5 = this.paperDrapeService == null;
						action2 = action4;
						if (flag5)
						{
							break;
						}
						num = firstSlot;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
						action4 = (Action)2;
					}
					bool flag6 = sheetsWithOwnSlot == null;
					action2 = action4;
					if (flag6)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E9740");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rax_v19+10]");
					object obj = 0;
					object obj2 = 0;
					while (true)
					{
						object obj9;
						if (enumerator.MoveNext())
						{
							IPaperDrapeService paperDrapeService = this.paperDrapeService;
							action2 = (Action)(object)sheetSlots;
							if (sheetSlots != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rax_v19+10]");
								if (0 < (nint)((Delegate)action2).invoke_impl)
								{
									if (this.paperDrapeService == null)
									{
										break;
									}
									nint num2 = (nint)paperDrapeService;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ r10_v5 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+126]");
									if ((nint)0 < (nint)0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ r10_v5 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+90]");
										object obj3 = 0;
										Action action6 = null;
										while (true)
										{
											object obj4 = action6 + action6;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ r8_v15+v586 @ rcx_v27*8]");
											if (0 == (nint)typeof(IPaperDrapeService))
											{
												break;
											}
											action6 = (Action)(action6 + 1);
											Action action7 = action6;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ r10_v5 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+126]");
											if ((nint)action7 < 0)
											{
												continue;
											}
											goto IL_0385;
										}
										object obj5 = action6 + action6;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ r8_v15+8+v664 @ rcx_v29*8]");
										object obj6 = (nint)0 + (nint)2;
										object obj7 = obj6 + 19;
										object obj8 = obj7 << 4;
										obj9 = obj8 + num2;
										goto IL_0577;
									}
									goto IL_0385;
								}
								throw new IndexOutOfRangeException();
							}
							throw new NullReferenceException();
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
						if (sheets != (NativeArray<PaperSheet>)(object)0)
						{
							NativeArray<PaperSheet> nativeArray = (NativeArray<PaperSheet>)(this + 88);
							((NativeArray<PaperSheet>*)nativeArray)->Dispose();
						}
						if (colliderSheets != (NativeHashMap<ulong, int>)(object)0)
						{
							NativeHashMap<ulong, int> nativeHashMap = colliderSheets;
							if (nativeHashMap != (NativeHashMap<ulong, int>)(object)0)
							{
								NativeHashMap<ulong, int> nativeHashMap2 = (NativeHashMap<ulong, int>)(this + 104);
								((NativeHashMap<ulong, int>*)nativeHashMap2)->Dispose();
							}
						}
						return;
						IL_0577:
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v673 @ r9_v10+8]");
						num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v673 @ r9_v10] (should have been resolved before IL gen)");
						obj2 = 1;
						continue;
						IL_0385:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
						obj9 = obj10;
						goto IL_0577;
					}
					throw new NullReferenceException();
				}
			}
		}
		throw new NullReferenceException();
	}

	private void DrapeEveryCard()
	{
		//IL_0038: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I4
		//IL_014e: Expected Obj, but got I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_01d2: Expected I4, but got I8
		//IL_01e6: Expected I4, but got I8
		//IL_020d: Expected VT, but got I4
		//IL_05c6: Expected Obj, but got I4
		//IL_05cf: Expected Obj, but got I4
		//IL_05d8: Expected Obj, but got I4
		//IL_02c8: Expected Obj, but got I4
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected Obj, but got Unknown
		//IL_02df: Expected Obj, but got I4
		//IL_0378: Expected Obj, but got I4
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Expected Obj, but got Unknown
		//IL_03c5: Expected Obj, but got I4
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected Obj, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected Obj, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Expected Obj, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Expected Obj, but got Unknown
		//IL_0444: Expected Obj, but got I4
		Action value = DrapeEveryCard;
		room.OnRestored -= value;
		GetComponentsInChildren(piles);
		List<TicketPile> list = piles;
		object obj = 0;
		int num = 0;
		object obj2 = 0;
		System.__Canon key = default;
		TicketPile ticketPile = default;
		TicketPile ticketPile2 = default;
		while ((nint)obj2 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			((Dictionary<System.__Canon, int>)(object)pileFirstSheets).set_Item(key, num);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			int cardCount = ticketPile.CardCount;
			num += cardCount;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			int pouredCardCount = ticketPile2.PouredCardCount;
			int num2 = pouredCardCount + pouredSlotCount;
			obj++;
			pouredSlotCount = num2;
			list = piles;
			obj2 = obj;
		}
		if (num == 0)
		{
			return;
		}
		PileTicket[] array = new PileTicket[num];
		cards = array;
		object obj3 = num * 4;
		int[] array2 = new int[obj3];
		supports = array2;
		int[] array3 = new int[num];
		restingCounts = array3;
		bool[] array4 = new bool[num];
		settled = array4;
		int[] array5 = new int[num];
		sheetSlots = array5;
		Array.Fill(supports, -1);
		Array.Fill(sheetSlots, -1);
		NativeArray<PaperSheet> nativeArray = new NativeArray<PaperSheet>(num, Allocator.Persistent);
		sheets = (NativeArray<PaperSheet>)0;
		AllocatorManager.AllocatorHandle allocatorHandle = Allocator.Persistent;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E1BE00");
		NativeHashMap<ulong, int> nativeHashMap = default;
		colliderSheets = nativeHashMap;
		int num3 = default;
		if (pouredSlotCount > 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		}
		else
		{
			num3 = 0;
		}
		firstSlot = num3;
		List<int> list2 = new List<int>(num);
		List<TicketPile> list3 = piles;
		int num4 = firstSlot;
		object obj4 = 0;
		object obj5 = 0;
		object obj6 = 0;
		TicketPile key2 = default;
		TicketPile ticketPile3 = default;
		TicketPile ticketPile4 = default;
		TicketPile ticketPile5 = default;
		TicketPile pile = default;
		bool flag;
		do
		{
			if ((nint)obj6 < list3._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				int num5 = pileFirstSheets.get_Item(key2);
				object obj7 = num5 * 4;
				object obj8 = obj7 + 32;
				object obj9 = 0;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					int pouredCardCount2 = ticketPile3.PouredCardCount;
					if ((nint)obj9 >= pouredCardCount2)
					{
						break;
					}
					int[] array6 = sheetSlots;
					int num6 = num4 + 1;
					obj9++;
					obj8 += 4;
					num4 = num6;
				}
				object obj10 = num5 * 4;
				object obj11 = obj10 + 32;
				int num7 = -num5;
				int num8 = num5;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					int placedCardCount = ticketPile4.PlacedCardCount;
					object obj12 = num8 + num7;
					if ((nint)obj12 >= placedCardCount)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					int cardIndex = num8 + num7;
					PileTicket card = ticketPile5.GetCard(cardIndex);
					if (obj4 == null)
					{
						obj4 = 1;
					}
					if (card != null)
					{
						int[] array7 = sheetSlots;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ r14_v11+v192 @ rax_v51 (System.Int32[])]");
						if ((nint)0 < (nint)0)
						{
							GiveOwnSlot(num8);
						}
						Follow(card, num8);
						list2.Add(num8);
					}
					num8++;
					obj11 += 4;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				StartFollowing(pile);
				list3 = piles;
				obj5++;
				flag = piles != null;
				obj6 = obj5;
				continue;
			}
			Drape(list2, reshapeGradually: false);
			return;
		}
		while (flag);
		throw new NullReferenceException();
	}

	private void StartFollowing(TicketPile pile)
	{
		Action<PileTicket> value = FollowMadeCard;
		pile.OnCardMade += value;
		Action<PileTicket> value2 = ReleaseSupportsOf;
		pile.OnCardWoken += value2;
		Action<PileTicket> value3 = RedrapeWhereItLies;
		pile.OnCardFrozen += value3;
		Action<IReadOnlyList<PileTicket>, Vector3> value4 = (Action<IReadOnlyList<PileTicket>, Vector3>)new Action<System.__Canon, Vector3>(FollowShiftedCards);
		pile.OnCardsShifted += value4;
		Action<PileTicket, Ticket> value5 = HandOverShape;
		pile.OnCardTaken += value5;
		Action<PileTicket> value6 = StopDraping;
		pile.OnCardReturnedToCone += value6;
	}

	private void StopFollowing(TicketPile pile)
	{
		Action<PileTicket> value = FollowMadeCard;
		pile.OnCardMade -= value;
		Action<PileTicket> value2 = ReleaseSupportsOf;
		pile.OnCardWoken -= value2;
		Action<PileTicket> value3 = RedrapeWhereItLies;
		pile.OnCardFrozen -= value3;
		Action<IReadOnlyList<PileTicket>, Vector3> value4 = (Action<IReadOnlyList<PileTicket>, Vector3>)new Action<System.__Canon, Vector3>(FollowShiftedCards);
		pile.OnCardsShifted -= value4;
		Action<PileTicket, Ticket> value5 = HandOverShape;
		pile.OnCardTaken -= value5;
		Action<PileTicket> value6 = StopDraping;
		pile.OnCardReturnedToCone -= value6;
	}

	private unsafe void Follow(PileTicket card, int sheet)
	{
		//IL_007f: Expected Obj, but got I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected VT, but got Unknown
		//IL_0142: Expected I8, but got VT
		//IL_0142: Expected Ref, but got VT
		//IL_0167: Expected Obj, but got Ref
		//IL_0175: Expected Obj, but got I4
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_01f3: Expected Obj, but got VT
		//IL_021d: Expected Obj, but got I
		//IL_0225: Expected Obj, but got Ref
		//IL_023a: Expected F4, but got I
		//IL_024f: Expected F4, but got I
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected Obj, but got Unknown
		//IL_02d0: Expected Obj, but got I
		//IL_02fa: Expected Obj, but got I
		//IL_030f: Expected F4, but got I
		//IL_0324: Expected F4, but got I
		//IL_0338: Expected I4, but got Obj
		PileTicket[] array = cards;
		bool flag = cards == null;
		int num = sheet;
		PileTicket pileTicket = card;
		PileTicket pileTicket2 = (PileTicket)(object)this;
		if (!flag)
		{
			if ((object)card != null)
			{
				nint num2 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ rdx_v16 (Il2CppClass<GameScripts.TicketPiles.PileTicket[]>)+40]");
				pileTicket = (PileTicket)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj = default;
				bool flag2 = obj == null;
				num = sheet;
				pileTicket2 = card;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj2 = default;
					throw obj2;
				}
			}
			object obj3 = sheet + 4;
			array[sheet] = card;
			object obj4 = obj3 * 8;
			pileTicket2 = (PileTicket)(object)((object)cards + obj4);
			bool flag3 = (object)card == null;
			num = sheet;
			pileTicket = card;
			if (!flag3)
			{
				BoxCollider collider = card.Collider;
				bool flag4 = (object)collider == null;
				num = sheet;
				pileTicket = null;
				pileTicket2 = card;
				if (!flag4)
				{
					EntityId entityId = collider.GetEntityId();
					NativeHashMap<ulong, int> nativeHashMap = (NativeHashMap<ulong, int>)(this + 104);
					((NativeHashMap<ulong, int>*)nativeHashMap)->set_Item((ulong)(long)entityId, sheet);
					PaperSheet paperSheet = DescribeSheet(card, sheet);
					object obj5 = default;
					pileTicket2 = (PileTicket)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 128));
					object obj6 = sheet * 208;
					_ = paperSheet.ModelToWorld;
					object obj7 = obj6 + sheets;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+10]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+30]");
					_ = 0;
					_ = paperSheet.WorldToModel;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+60]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+70]");
					_ = 0;
					pileTicket2 = (PileTicket)paperSheet.SinkDirection;
					PileTicket pileTicket3 = pileTicket2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+90]");
					((UnityEngine.Object)pileTicket3).m_CachedPtr = (IntPtr)0;
					PileTicket pileTicket4 = pileTicket2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+A0]");
					pileTicket4.TicketPrefab__BackingField = (Ticket)0;
					object obj8 = (object)(&obj5);
					PileTicket pileTicket5 = pileTicket2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+B0]");
					pileTicket5.releaseShift = 0f;
					PileTicket pileTicket6 = pileTicket2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ rax_v15 (GameScripts.PaperDrape.PaperSheet)+C0]");
					pileTicket6.maxDepenetrationSpeed = 0f;
					obj7 = obj8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+10]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+20]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+30]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+40]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+50]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+60]");
					_ = 0;
					pileTicket = (PileTicket)(obj7 - -128);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+70]");
					_ = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+80]");
					pileTicket = (PileTicket)0;
					PileTicket pileTicket7 = pileTicket;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+90]");
					((UnityEngine.Object)pileTicket7).m_CachedPtr = (IntPtr)0;
					PileTicket pileTicket8 = pileTicket;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+A0]");
					pileTicket8.TicketPrefab__BackingField = (Ticket)0;
					PileTicket pileTicket9 = pileTicket;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+B0]");
					pileTicket9.releaseShift = 0f;
					PileTicket pileTicket10 = pileTicket;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rax_v16+C0]");
					pileTicket10.maxDepenetrationSpeed = 0f;
					int[] array2 = sheetSlots;
					num = (int)paperDrapeService;
					bool flag5 = sheetSlots == null;
					nint num3 = sheet;
					if (!flag5)
					{
						bool flag6 = paperDrapeService == null;
						num3 = sheet;
						if (!flag6)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
							uint userValue = default;
							card.ApplyDrapeSlot(userValue);
							return;
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private void FollowMadeCard(PileTicket card)
	{
		TicketPile pile = card.Pile;
		int num = pileFirstSheets.get_Item(pile);
		int[] array = sheetSlots;
		int num2 = card.Index__BackingField + num;
		if (array[num2] < 0)
		{
			GiveOwnSlot(num2);
		}
		Follow(card, num2);
	}

	private void GiveOwnSlot(int sheet)
	{
		//IL_0025: Expected I4, but got Obj
		int[] array = sheetSlots;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		array[sheet] = (int)obj;
		bool flag = sheetsWithOwnSlot.Add(sheet);
	}

	private int SheetOf(PileTicket card)
	{
		//IL_0069: Expected I4, but got Obj
		if ((object)card != null)
		{
			TicketPile pile = card.Pile;
			if (pileFirstSheets != null)
			{
				int num = pileFirstSheets.get_Item(pile);
				return num + card.Index__BackingField;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private void ReleaseSupportsOf(PileTicket card)
	{
		//IL_003c: Expected Obj, but got I4
		//IL_0045: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00ea: Expected I4, but got I8
		//IL_01eb: Expected Obj, but got I4
		//IL_01b8: Expected Obj, but got I4
		TicketPile pile = card.Pile;
		int num = pileFirstSheets.get_Item(pile);
		object obj = card.Index__BackingField + num;
		object obj2 = 0;
		object obj3 = 0;
		TicketPile ticketPile = pile;
		do
		{
			int[] array = supports;
			object obj4 = obj * 4;
			object obj5 = obj4 + obj3;
			int num2 = array[obj5];
			if (array[obj5] >= 0)
			{
				int[] array2 = supports;
				object obj6 = obj * 4;
				object obj7 = obj6 + obj3;
				array2[obj7] = -1;
				ticketPile = (TicketPile)(object)restingCounts;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v286 @ rdx_v6 (GameScripts.TicketPiles.TicketPile)+20+v115 @ rdi_v7 (System.Int32)*4]");
				_ = -1;
				int[] array3 = restingCounts;
				if (array3[num2] == 0)
				{
					bool[] array4 = settled;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ rdi_v7 (System.Int32)+20+v103 @ rcx_v13 (System.Boolean[])]");
					if ((nint)0 == 0)
					{
						PileTicket[] array5 = cards;
						if (obj2 == null)
						{
							obj2 = 1;
						}
						bool flag = array5[num2] != null;
						bool flag2 = !flag;
						ticketPile = null;
						if (!flag2)
						{
							bool flag3 = pendingSheets.Add(array[obj5]);
							ticketPile = (TicketPile)array[obj5];
						}
					}
				}
			}
			obj3++;
		}
		while ((nint)obj3 < 4);
	}

	private unsafe void RedrapeWhereItLies(PileTicket card)
	{
		//IL_0061: Expected Obj, but got Ref
		//IL_00d0: Expected Obj, but got VT
		//IL_0112: Expected Obj, but got I4
		//IL_011a: Expected Obj, but got Ref
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_01aa: Expected Obj, but got I
		TicketPile pile = card.Pile;
		int num = pileFirstSheets.get_Item(pile);
		int num2 = card.Index__BackingField + num;
		PaperSheet paperSheet = DescribeSheet(card, num2);
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 128));
		_ = paperSheet.ModelToWorld;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+30]");
		_ = 0;
		_ = paperSheet.WorldToModel;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+60]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+70]");
		_ = 0;
		obj = paperSheet.SinkDirection;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ rax_v7 (GameScripts.PaperDrape.PaperSheet)+C0]");
		_ = 0;
		object obj3 = num2 * 208;
		object obj4 = (object)(&obj2);
		object obj5 = obj3 + sheets;
		obj5 = obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+10]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+20]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+30]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+40]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+50]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+60]");
		_ = 0;
		object obj6 = obj5 - -128;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+70]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+80]");
		obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+90]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+A0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v9+C0]");
		_ = 0;
		bool flag = pendingSheets.Add(num2);
	}

	private unsafe void FollowShiftedCards(IReadOnlyList<PileTicket> shiftedCards, Vector3 shift)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0016: Expected Obj, but got I4
		//IL_002c: Expected Obj, but got I4
		//IL_0699: Expected I, but got Obj
		//IL_0041: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I4
		//IL_00c1: Expected I, but got Obj
		//IL_05bf: Expected Obj, but got I
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_00f9: Expected Obj, but got I
		//IL_0102: Expected Obj, but got I4
		//IL_018e: Expected Obj, but got I4
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01a4: Expected Obj, but got Ref
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected Obj, but got Unknown
		//IL_0217: Expected Obj, but got Ref
		//IL_0234: Expected Obj, but got I
		//IL_025c: Expected VT, but got Ref
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected Obj, but got Unknown
		//IL_0602: Expected Obj, but got I
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Expected Obj, but got Unknown
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Expected Obj, but got Unknown
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Expected Obj, but got Unknown
		//IL_0458: Expected Obj, but got Ref
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Expected Obj, but got Unknown
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Expected Obj, but got Unknown
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Expected Obj, but got Unknown
		//IL_0542: Expected Obj, but got I
		//IL_056c: Expected F4, but got I
		//IL_058f: Expected VT, but got I4
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		object obj2 = default;
		object obj = (object)(&obj2);
		object obj3 = 0;
		float x = shift.x;
		object obj4 = 0;
		object obj13 = default;
		PileTicket pileTicket = default;
		object obj25 = default;
		object obj29 = default;
		object obj31 = default;
		object obj32 = default;
		object obj33 = default;
		object obj34 = default;
		object obj37 = default;
		object obj40 = default;
		while (true)
		{
			nint num = (nint)shiftedCards;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0081;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+90]");
			object obj5 = 0;
			object obj6 = 0;
			while (true)
			{
				object obj7 = obj6 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r8_v14+v229 @ rax_v36*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<PileTicket>))
				{
					break;
				}
				obj6++;
				object obj8 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+126]");
				if ((nint)obj8 < 0)
				{
					continue;
				}
				goto IL_0081;
			}
			object obj9 = obj6 + obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ r8_v14+8+v364 @ rcx_v26*8]");
			object obj10 = (nint)0 + (nint)19;
			object obj11 = obj10 << 4;
			object obj12 = obj11 + num;
			goto IL_0090;
			IL_0090:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v361 @ rax_v6] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
			{
				break;
			}
			nint num2 = (nint)shiftedCards;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0139;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+90]");
			object obj14 = 0;
			object obj15 = 0;
			while (true)
			{
				object obj16 = obj15 + obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v398 @ r8_v11+v401 @ rax_v27*8]");
				if (0 == (nint)typeof(IReadOnlyList<PileTicket>))
				{
					break;
				}
				obj15++;
				object obj17 = obj15;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketPiles.PileTicket>>)+126]");
				if ((nint)obj17 < 0)
				{
					continue;
				}
				goto IL_0139;
			}
			object obj18 = obj15 + obj15;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v398 @ r8_v11+8+v459 @ rcx_v20*8]");
			object obj19 = (nint)0 + (nint)19;
			object obj20 = obj19 << 4;
			object obj21 = obj20 + num2;
			goto IL_0148;
			IL_0139:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0148;
			IL_0148:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v456 @ rax_v8] (should have been resolved before IL gen)");
			TicketPile pile = pileTicket.Pile;
			int num3 = pileFirstSheets.get_Item(pile);
			object obj22 = pileTicket.Index__BackingField + num3;
			object obj23 = obj22 * 208;
			object obj24 = (object)(&obj25);
			object obj26 = obj23 + sheets;
			obj24 = obj26;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+60]");
			_ = 0;
			object obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj25, -128));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+70]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+80]");
			obj27 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+90]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+A0]");
			_ = 0;
			float4x4 f4x = (float4x4)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 48));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+B0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ rdx_v13+C0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-70]");
			float num4 = 0f + shift.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-6C]");
			object obj28 = 0 + obj29;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-68]");
			float num5 = 0f + shift.z;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-60]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-40]");
			_ = 0;
			float3x3 float3x4 = new float3x3(f4x);
			object obj30 = obj31 * obj29;
			float num6 = 0f * shift.x;
			float num7 = (float)obj32 * shift.z;
			float num8 = (float)obj30 + num6;
			float num9 = (float)obj33 * shift.x;
			float num10 = num8 + num7;
			float num11 = (float)obj34 * shift.z;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-30]");
			float num12 = 0f - num10;
			object obj35 = 0 * obj29;
			float num13 = (float)obj35 + num9;
			float num14 = num13 + num11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-2C]");
			float num15 = 0f - num14;
			float num16 = 0f * shift.z;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-C]");
			float num17 = 0f + shift.z;
			object obj36 = obj22 * 208;
			float num18 = (float)obj37 * shift.x;
			object obj38 = (object)(&obj25);
			object obj39 = obj40 * obj29;
			object obj41 = obj36 + sheets;
			float num19 = (float)obj39 + num18;
			float num20 = num19 + num16;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1-28]");
			float num21 = 0f - num20;
			obj41 = obj38;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+60]");
			_ = 0;
			object obj42 = obj41 - -128;
			obj3++;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+70]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+80]");
			obj42 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+90]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+A0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+C0]");
			x = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+B0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ rax_v21+C0]");
			_ = 0;
			float3x4 = (float3x3)0;
			obj4 = obj3;
			continue;
			IL_0081:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0090;
		}
	}

	private void HandOverShape(PileTicket card, Ticket ticket)
	{
		//IL_0084: Expected Obj, but got I4
		if (ticket != null)
		{
			TicketDrape drape = ticket.Drape;
			int[] array = sheetSlots;
			TicketPile pile = card.Pile;
			int num = pileFirstSheets.get_Item(pile);
			object obj = num + card.Index__BackingField;
			drape.BendLike(array[obj]);
		}
		StopDraping(card);
	}

	private unsafe void StopDraping(PileTicket card)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected VT, but got Unknown
		//IL_008f: Expected I8, but got VT
		//IL_008f: Expected Ref, but got VT
		//IL_01ad: Expected I4, but got I8
		_003C_003Ec__DisplayClass42_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass42_0();
		TicketPile pile = card.Pile;
		int num = pileFirstSheets.get_Item(pile);
		int sheet = num + card.Index__BackingField;
		CS_0024_003C_003E8__locals7.sheet = sheet;
		ReleaseSupportsOf(card);
		BoxCollider collider = card.Collider;
		EntityId entityId = collider.GetEntityId();
		NativeHashMap<ulong, int> nativeHashMap = (NativeHashMap<ulong, int>)(this + 104);
		bool flag = ((NativeHashMap<ulong, int>*)nativeHashMap)->Remove((ulong)(long)entityId);
		PileTicket[] array = cards;
		int sheet2 = CS_0024_003C_003E8__locals7.sheet;
		array[sheet2] = null;
		bool flag2 = pendingSheets.Remove(CS_0024_003C_003E8__locals7.sheet);
		Predicate<Reshape> match = (Reshape reshape) =>
		{
			//IL_0053: Expected I4, but got Obj
			//IL_0031: Expected Obj, but got I4
			if (reshape == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			object obj = reshape.Sheet - CS_0024_003C_003E8__locals7.sheet;
			return obj == null;
		};
		int num2 = ((List<System.__Canon>)(object)reshapes).RemoveAll((Predicate<System.__Canon>)match);
		if (sheetsWithOwnSlot.Remove(CS_0024_003C_003E8__locals7.sheet))
		{
			int[] array2 = sheetSlots;
			int sheet3 = CS_0024_003C_003E8__locals7.sheet;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015BC0");
			int[] array3 = sheetSlots;
			int sheet4 = CS_0024_003C_003E8__locals7.sheet;
			array3[sheet4] = -1;
		}
	}

	private void DrapePendingCards()
	{
		//IL_00b3: Expected Obj, but got I4
		//IL_00b8: Expected I, but got Obj
		//IL_0413: Expected Obj, but got I
		//IL_0427: Expected I, but got Obj
		//IL_0140: Expected Obj, but got I4
		//IL_02ef: Expected Obj, but got I
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Expected Obj, but got Unknown
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected Obj, but got Unknown
		//IL_01c1: Expected Obj, but got I
		//IL_01e0: Expected Obj, but got I
		//IL_01e9: Expected I, but got Obj
		HashSet<int> hashSet = pendingSheets;
		bool flag = pendingSheets == null;
		TicketRoomDrape ticketRoomDrape = this;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v3 (System.Collections.Generic.HashSet`1<System.Int32>)+20]");
			if ((nint)0 == 0)
			{
				return;
			}
			ticketRoomDrape = (TicketRoomDrape)(object)pendingList;
			if (pendingList != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rcx_v4 (GameScripts.PaperDrape.TicketRoomDrape)+1C]");
				_ = (nint)0 + (nint)1;
				((MonoBehaviour)ticketRoomDrape).m_CancellationTokenSource = null;
				if (pendingSheets != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E9740");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v378 @ rax_v21+10]");
					int num = 0;
					object obj = 0;
					nint num2 = unchecked((nint)null);
					HashSet<int>.Enumerator enumerator = default;
					while (enumerator.MoveNext())
					{
						ticketRoomDrape = (TicketRoomDrape)(object)cards;
						if (cards != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v378 @ rax_v21+10]");
							if (0 < (nint)((MonoBehaviour)ticketRoomDrape).m_CancellationTokenSource)
							{
								if (obj == null)
								{
									obj = 1;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rcx_v4 (GameScripts.PaperDrape.TicketRoomDrape)+20+v84 @ xmm1_v9 (System.Int32)*8]");
								bool flag2 = (UnityEngine.Object)0 != null;
								bool flag3 = !flag2;
								num2 = unchecked((nint)null);
								if (flag3)
								{
									continue;
								}
								ticketRoomDrape = (TicketRoomDrape)(object)cards;
								if (cards != null)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v378 @ rax_v21+10]");
									if (0 < (nint)((MonoBehaviour)ticketRoomDrape).m_CancellationTokenSource)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rcx_v4 (GameScripts.PaperDrape.TicketRoomDrape)+20+v84 @ xmm1_v9 (System.Int32)*8]");
										bool flag4 = (nint)0 == 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rcx_v4 (GameScripts.PaperDrape.TicketRoomDrape)+20+v84 @ xmm1_v9 (System.Int32)*8]");
										ticketRoomDrape = (TicketRoomDrape)0;
										if (!flag4)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rcx_v4 (GameScripts.PaperDrape.TicketRoomDrape)+20+v84 @ xmm1_v9 (System.Int32)*8]");
											bool isAwake = ((PileTicket)0).IsAwake;
											num2 = unchecked((nint)null);
											if (!isAwake)
											{
												bool flag5 = pendingList == null;
												ticketRoomDrape = (TicketRoomDrape)(object)pendingList;
												if (flag5)
												{
													throw new NullReferenceException();
												}
												List<int> list = pendingList;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v378 @ rax_v21+10]");
												list.Add(0);
												num2 = 0;
											}
											continue;
										}
										throw new NullReferenceException();
									}
									throw new IndexOutOfRangeException();
								}
								throw new NullReferenceException();
							}
							throw new IndexOutOfRangeException();
						}
						throw new NullReferenceException();
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					if (pendingSheets != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
						List<int> list2 = pendingList;
						if (pendingList != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rax_v26 (System.Collections.Generic.List`1<System.Int32>)+18]");
							if ((nint)0 <= (nint)0)
							{
								return;
							}
							List<Reshape> list3 = reshapes;
							if (reshapes != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rax_v26 (System.Collections.Generic.List`1<System.Int32>)+18]");
								object obj2 = (nint)0 + (nint)list3._size;
								object obj3 = obj2 - 256;
								object obj4 = obj2 ^ 0x100;
								object obj5 = obj2 ^ obj3;
								object obj6 = obj4 & obj5;
								bool flag6 = (nint)obj6 < 0;
								bool flag7 = (nint)obj3 < 0;
								bool flag8 = obj3 == null;
								bool flag9 = flag7 != flag6;
								bool reshapeGradually = flag9 | flag8;
								Drape(pendingList, reshapeGradually);
								return;
							}
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private unsafe PaperSheet DescribeSheet(PileTicket card, int sheet)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0066: Expected VT, but got Ref
		//IL_00d7: Expected I, but got Obj
		//IL_00e7: Expected Obj, but got I
		//IL_00fc: Expected VT, but got Obj
		//IL_014c: Expected VT, but got Ref
		//IL_014c: Expected Obj, but got I
		//IL_0191: Expected I, but got Obj
		//IL_01a1: Expected Obj, but got I
		//IL_0205: Expected VT, but got Ref
		//IL_0298: Expected native int or pointer, but got VT
		//IL_02d5: Expected native int or pointer, but got VT
		//IL_02ec: Expected native int or pointer, but got VT
		//IL_0334: Expected VT, but got Ref
		//IL_0340: Expected native int or pointer, but got VT
		//IL_03b1: Expected native int or pointer, but got VT
		//IL_03f7: Expected Obj, but got I
		//IL_0414: Expected Obj, but got I
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Expected Obj, but got Unknown
		//IL_043e: Expected Obj, but got I
		//IL_0446: Expected native int or pointer, but got VT
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Expected Obj, but got Unknown
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Expected Obj, but got Unknown
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected Obj, but got Unknown
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Expected Obj, but got Unknown
		//IL_04e2: Expected native int or pointer, but got VT
		//IL_0531: Expected native int or pointer, but got VT
		//IL_0796: Expected I, but got Obj
		//IL_0806: Expected I, but got Obj
		//IL_05ed: Expected VT, but got I4
		//IL_05e8: Expected native int or pointer, but got VT
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Expected F4, but got Unknown
		//IL_066b: Expected Obj, but got I
		//IL_0674: Invalid comparison between I4 and F4
		//IL_0686: Expected F4, but got I4
		//IL_062f: Expected F8, but got I4
		//IL_0882: Expected Obj, but got I
		//IL_088a: Expected native int or pointer, but got VT
		//IL_06c8: Expected Obj, but got I
		//IL_06d0: Expected native int or pointer, but got VT
		//IL_08a7: Expected VT, but got Obj
		//IL_0711: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = obj2 - 216;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		BoxCollider collider = card.Collider;
		float4x4 float4x5 = default;
		Vector3 vector = card.Model__BackingField.TransformDirection((Vector3)(&float4x5));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
		float4x4 float4x6 = default;
		if (vector.x > 1E-05f)
		{
			float num = vector.z / vector.x;
			float4x5 = float4x6;
		}
		else
		{
			nint num2 = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v598 @ rax_v53 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v599 @ rcx_v54+8]");
			_ = 0;
			float4x5 = (float4x4)obj3;
		}
		float z = default;
		Vector3 vector2 = card.Model__BackingField.TransformPoint(0f, 0f, z);
		_ = vector2.x;
		_ = vector2.z;
		Vector3 vector3 = card.Model__BackingField.TransformPoint(0f, 0f, z);
		_ = vector3.x;
		_ = vector3.z;
		Transform transform = collider.transform;
		Vector3 center = collider.center;
		Vector3 size = collider.size;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+F0]");
		Transform transform2 = default;
		Vector3 vector4 = ((Transform)0).TransformPoint((Vector3)(&transform2));
		_ = vector4.x;
		_ = vector4.z;
		Transform transform3 = collider.transform;
		Vector3 center2 = collider.center;
		nint num3 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v671 @ rcx_v19 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj4 = 0;
		float num4 = collider.size.y * 0.5f;
		float num5 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v672 @ rdx_v16+20]");
		float num6 = num5 * 0f;
		float num7 = num6 + center2.z;
		Vector3 vector5 = transform3.TransformPoint((Vector3)(&transform2));
		TicketPile pile = card.Pile;
		_ = 0;
		_ = pile.Id__BackingField;
		_ = card.Index__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2sd xmm0,rcx\"");
		float num8 = 0f * 2.3283064E-10f;
		float num9 = num8 + num8;
		float num10 = num9 - 1f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803EB4A0");
		Matrix4x4 localToWorldMatrix = card.Model__BackingField.localToWorldMatrix;
		PaperSheet paperSheet = default;
		((PaperSheet*)(nint)paperSheet)->ModelToWorld = float4x6;
		Matrix4x4 worldToLocalMatrix = card.Model__BackingField.worldToLocalMatrix;
		((PaperSheet*)(nint)paperSheet)->WorldToModel = float4x6;
		((PaperSheet*)(nint)paperSheet)->SinkDirection = (float3)float4x6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E0]");
		_ = 0;
		Transform transform4 = collider.transform;
		Vector3 center3 = collider.center;
		Vector3 vector6 = transform4.TransformPoint((Vector3)(&float4x5));
		((PaperSheet*)(nint)paperSheet)->ColliderCenter = (float3)float4x6;
		_ = vector6.z;
		float num11 = collider.size.z * 0.5f;
		Transform transform5 = collider.transform;
		float num12 = transform5.lossyScale.z * num11;
		((PaperSheet*)(nint)paperSheet)->ColliderHalfSize = (float3)float4x6;
		Transform transform6 = collider.transform;
		Quaternion rotation = transform6.rotation;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1-30]");
		nint num13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1-20]");
		object obj5 = num13 - 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+F0]");
		nint num14 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1-48]");
		object obj6 = num14 - 0;
		object obj7 = obj5 * float4x5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1-2C]");
		nint num15 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1-1C]");
		object obj8 = num15 - 0;
		((PaperSheet*)(nint)paperSheet)->ColliderRotation = (quaternion)float4x6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1-C]");
		object obj10 = default;
		object obj9 = 0 - obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E0]");
		object obj11 = obj6 * 0;
		object obj13 = default;
		object obj12 = obj8 * obj13;
		object obj14 = obj9 * obj13;
		object obj15 = obj12 + obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1-10]");
		object obj17 = default;
		object obj16 = 0 - obj17;
		float colliderBelowBack = (float)obj15 + (float)obj11;
		object obj18 = obj16 * float4x5;
		object obj19 = obj14 + obj18;
		((PaperSheet*)(nint)paperSheet)->ColliderBelowBack = colliderBelowBack;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1-44]");
		float num16 = 0f - vector5.z;
		float num17 = num16;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E0]");
		float num18 = num17 * 0f;
		float colliderAboveFront = (float)obj19 + num18;
		((PaperSheet*)(nint)paperSheet)->ColliderAboveFront = colliderAboveFront;
		Vector3 vector7 = card.Model__BackingField.TransformVector(0.01453f, 0f, z);
		nint num19 = (nint)typeof(Math);
		object obj21 = default;
		object obj20 = obj21 * obj21;
		float num20 = vector7.x * vector7.x;
		float num21 = vector7.z * vector7.z;
		float num22 = (float)obj20 + num20;
		float num23 = num22 + num21;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm8\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1210 @ rcx_v45 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm8\"");
		}
		else
		{
			double num24 = Math.Sqrt(num23);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm9,xmm0\"");
		Vector3 vector8 = card.Model__BackingField.TransformVector(0f, 0.015195555f, z);
		nint num25 = (nint)typeof(Math);
		object obj22 = obj21 * obj21;
		float num26 = vector8.x * vector8.x;
		float num27 = vector8.z * vector8.z;
		float num28 = (float)obj22 + num26;
		float num29 = num28 + num27;
		((PaperSheet*)(nint)paperSheet)->NodeSpacing = (float2)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm8\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1259 @ rcx_v48 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 <= (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm8\"");
			double num30 = 0.0;
		}
		else
		{
			double num30 = Math.Sqrt(num29);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		float num31 = obj13 ^ 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ rbp_v1+E8]");
		object obj23 = 0;
		bool flag = !(0f < num31);
		float gravity = 0f;
		if (!flag)
		{
			gravity = num31;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ rcx_v49+A8]");
		object obj24 = 0;
		((PaperSheet*)(nint)paperSheet)->Gravity = gravity;
		float num32 = num10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rax_v47+20]");
		float curl = num32 * 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v262 @ rcx_v49+90]");
		object obj25 = 0;
		((PaperSheet*)(nint)paperSheet)->Curl = curl;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ rcx_v50+18]");
		if ((nint)sheet < (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ rcx_v50+20+sheet @ r9 (System.Int32)*4]");
			((PaperSheet*)(nint)paperSheet)->Slot = 0;
			return paperSheet;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (PaperSheet)ex;
	}

	private unsafe void Drape(List<int> sheetList, bool reshapeGradually)
	{
		//IL_0692: Expected Obj, but got I
		//IL_06b2: Expected Obj, but got I
		//IL_006f: Expected Obj, but got I4
		//IL_0094: Expected Obj, but got I
		//IL_00b4: Expected Obj, but got I
		//IL_00d9: Expected Obj, but got I
		//IL_0108: Expected Obj, but got I
		//IL_0128: Expected Obj, but got I
		//IL_014d: Expected Obj, but got I
		//IL_016b: Expected Obj, but got I4
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected Obj, but got Unknown
		//IL_0207: Expected VT, but got Ref
		//IL_0207: Expected VT, but got Ref
		//IL_0207: Expected VT, but got Ref
		//IL_0218: Expected VT, but got Ref
		//IL_0220: Expected VT, but got Ref
		//IL_0228: Expected VT, but got Ref
		//IL_0250: Expected VT, but got Ref
		//IL_026b: Expected VT, but got I4
		//IL_0273: Expected VT, but got I4
		//IL_027b: Expected VT, but got Ref
		//IL_02b8: Expected VT, but got Obj
		//IL_03f3: Expected Obj, but got I4
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Expected Obj, but got Unknown
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Expected VT, but got Unknown
		//IL_0346: Expected VT, but got I4
		//IL_05d6: Expected I4, but got Obj
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Expected I4, but got Unknown
		//IL_05fe: Expected I4, but got VT
		//IL_05fe: Expected VT, but got Ref
		//IL_043a: Expected VT, but got Ref
		//IL_043a: Expected VT, but got Ref
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Expected Obj, but got Unknown
		//IL_0621: Expected VT, but got I4
		//IL_0629: Expected VT, but got Ref
		//IL_0631: Expected VT, but got I4
		//IL_0492: Expected Obj, but got Ref
		//IL_049a: Expected Obj, but got Ref
		//IL_04fe: Expected Obj, but got Ref
		//IL_051b: Expected Obj, but got I
		//IL_0545: Expected Obj, but got I
		//IL_0580: Expected F4, but got Obj
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Expected Obj, but got Unknown
		//IL_05a0: Expected VT, but got I4
		//IL_05b0: Expected VT, but got I
		//IL_05b9: Expected VT, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		PileTicket[] array = cards;
		if (cards != null)
		{
			TicketRoomDrape ticketRoomDrape = (TicketRoomDrape)array.Length;
		}
		else
		{
			TicketRoomDrape ticketRoomDrape = null;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj = (nint)0 * (nint)70;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj2 = (nint)0 * (nint)70;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj3 = (nint)0 * (nint)70;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj4 = (nint)0 * (nint)70;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA790");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj5 = (nint)0 * (nint)70;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DE3260");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj6 = (nint)0 * (nint)70;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj7 = (nint)0 * (nint)70;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj8 = (nint)0 * (nint)210;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		TicketRoomDrape ticketRoomDrape2 = null;
		while (true)
		{
			PileTicket[] array2 = cards;
			TicketRoomDrape ticketRoomDrape3 = ((cards == null) ? null : ((TicketRoomDrape)array2.Length));
			if (System.Runtime.CompilerServices.Unsafe.As<TicketRoomDrape, UIntPtr>(ref ticketRoomDrape2) >= System.Runtime.CompilerServices.Unsafe.As<TicketRoomDrape, UIntPtr>(ref ticketRoomDrape3))
			{
				break;
			}
			_ = 4294967295L;
			ticketRoomDrape2 = (TicketRoomDrape)(ticketRoomDrape2 + 1);
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num2 >= (nint)0)
			{
				break;
			}
			int num3 = sheetList.get_Item(num);
			int num4 = sheetList.get_Item(num);
			num++;
		}
		float num5 = default;
		float num6 = default;
		object obj9 = default;
		NativeArray<int> nativeArray = default;
		NativeArray<float2> nativeArray2 = default;
		NativeArray<int> touchedSheets = default;
		FindSupports((NativeArray<int>)(&num5), (NativeArray<float>)(&num6), (NativeArray<float>)(&obj9), nativeArray, nativeArray2, touchedSheets);
		int num7 = 0;
		NativeArray<int> nativeArray3 = (NativeArray<int>)(&num5);
		NativeArray<float> nativeArray4 = (NativeArray<float>)(&num6);
		NativeArray<float> nativeArray5 = (NativeArray<float>)(&obj9);
		while (true)
		{
			int num8 = num7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num8 >= (nint)0)
			{
				break;
			}
			int num9 = sheetList.get_Item(num7);
			RecordSupports(num9, num7, (NativeArray<int>)(&num5));
			num7++;
			nativeArray3 = (NativeArray<int>)num9;
			nativeArray4 = (NativeArray<float>)num7;
			nativeArray5 = (NativeArray<float>)(&num5);
		}
		int num10 = 0;
		while (true)
		{
			int num11 = num10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num11 >= (nint)0)
			{
				break;
			}
			int num12 = sheetList.get_Item(num10);
			bool[] array3 = settled;
			nativeArray4 = (NativeArray<float>)restingCounts;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v451 @ r8_v21 (Unity.Collections.NativeArray`1<System.Single>)+20+v775 @ rax_v72 (System.Int32)*4]");
			bool flag = (nint)0 == 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v775 @ rax_v72 (System.Int32)+20+v792 @ rdx_v37 (System.Boolean[])]");
			_ = (nuint)0u | (nuint)(flag ? 1 : 0);
			bool[] array4 = settled;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v775 @ rax_v72 (System.Int32)+20+v1224 @ rdx_v42 (System.Boolean[])]");
			bool flag2 = (nint)0 < (nint)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v775 @ rax_v72 (System.Int32)+20+v1224 @ rdx_v42 (System.Boolean[])]");
			bool flag3 = (nint)0 == 0;
			bool flag4 = !flag2;
			bool flag5 = !flag3;
			nativeArray3 = (NativeArray<int>)(flag5 & flag4);
			num10++;
		}
		object obj10 = default;
		if ((nint)obj10 > 0)
		{
			List<int> list = null;
			TicketRoomDrape ticketRoomDrape4 = null;
			list = sheetList;
			ticketRoomDrape4 = this;
			do
			{
				_ = 2139095039;
				ticketRoomDrape4 = (TicketRoomDrape)(ticketRoomDrape4 + 1);
				nativeArray3 = (NativeArray<int>)(list + 4);
			}
			while (System.Runtime.CompilerServices.Unsafe.As<TicketRoomDrape, UIntPtr>(ref ticketRoomDrape4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10));
		}
		PaperDrapeConfig paperDrapeConfig = config;
		if ((object)config != null)
		{
			float num13 = paperDrapeConfig.OverhangDroop__BackingField * 8f;
			object obj11 = default;
			obj9 = obj11;
			object obj13 = default;
			object obj12 = obj13;
			object obj14 = 0;
			object obj16 = default;
			object obj15 = obj16;
			object obj18 = default;
			NativeArray<PaperSheet> nativeArray6 = default;
			object obj21 = default;
			JobHandle jobHandle = default;
			float num16 = default;
			while (true)
			{
				if ((nint)obj14 <= 1)
				{
					if ((nint)obj14 == 1)
					{
						HoldAboveCardsUnder(sheetList, (NativeArray<byte>)(&obj12), (NativeArray<int>)(&obj9), (NativeArray<float>)nativeArray, (NativeArray<float>)nativeArray2);
					}
					if (paperDrapeService == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014E30");
					if ((object)config != null)
					{
						object obj17 = (object)(&obj18);
						object obj19 = (object)(&nativeArray6);
						obj17 = obj19;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+10]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+20]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+30]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+40]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+50]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+60]");
						_ = 0;
						object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj18, 128));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+70]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+80]");
						obj20 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+90]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+A0]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+B0]");
						obj15 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+B0]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1332 @ rax_v58+C0]");
						_ = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180964AB0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180964AB0");
						num13 = (float)obj21;
						jobHandle.Complete();
						obj14++;
						nativeArray3 = (NativeArray<int>)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
						nativeArray4 = (NativeArray<float>)0;
						nativeArray5 = (NativeArray<float>)16;
						continue;
					}
					throw new NullReferenceException();
				}
				TicketRoomDrape ticketRoomDrape5 = null;
				while (true)
				{
					TicketRoomDrape ticketRoomDrape6 = ticketRoomDrape5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
					if ((nint)ticketRoomDrape6 >= 0)
					{
						break;
					}
					int num14 = sheetList.get_Item((int)ticketRoomDrape5);
					int num15 = ticketRoomDrape5 * 210;
					ShowShape(num14, (NativeArray<float>)(&num5), num15, (byte)(int)nativeArray != 0);
					ticketRoomDrape5 = (TicketRoomDrape)(ticketRoomDrape5 + 1);
					num13 = num16;
					nativeArray3 = (NativeArray<int>)num14;
					nativeArray4 = (NativeArray<float>)(&num5);
					nativeArray5 = (NativeArray<float>)num15;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805BB110");
				return;
			}
			throw new NullReferenceException();
		}
		throw new NullReferenceException();
	}

	private unsafe void FindSupports(NativeArray<int> batchSheets, NativeArray<float> colliderGaps, NativeArray<float> paperDistances, NativeArray<int> paperSheets, NativeArray<float2> paperPoints, NativeArray<int> touchedSheets)
	{
		//IL_0062: Expected I4, but got VT
		//IL_007f: Expected VT, but got I4
		//IL_007f: Expected VT, but got Ref
		//IL_007f: Expected VT, but got Ref
		//IL_008d: Expected Obj, but got I4
		//IL_0096: Expected Obj, but got I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected Obj, but got Unknown
		//IL_00f6: Expected Obj, but got Ref
		//IL_0132: Expected VT, but got F4
		//IL_0132: Expected VT, but got Ref
		//IL_0132: Expected VT, but got Ref
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected Obj, but got Unknown
		//IL_024f: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18113C6C0");
		PaperDrapeConfig paperDrapeConfig = config;
		bool flag = default;
		QueryParameters queryParameters = new QueryParameters((int)paperDrapeConfig.SupportMask__BackingField, hitMultipleFaces: false, QueryTriggerInteraction.Ignore, flag);
		PhysicsScene physicsScene = default;
		object obj = default;
		object obj2 = default;
		float num = default;
		RaycastCommand raycastCommand = new RaycastCommand(physicsScene, (Vector3)(&obj), (Vector3)(&obj2), (QueryParameters)flag, num);
		object obj3 = 0;
		object obj4 = 2048;
		NativeArray<RaycastHit> nativeArray = default;
		JobHandle jobHandle2 = default;
		NativeArray<RaycastCommand> nativeArray2 = default;
		while (true)
		{
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [batchSheets @ rdx (Unity.Collections.NativeArray`1<System.Int32>)+8]");
			if ((nint)obj5 < 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [batchSheets @ rdx (Unity.Collections.NativeArray`1<System.Int32>)+8]");
				object obj6 = 0 - obj3;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
				{
					obj6 = obj4;
				}
				object obj7 = obj6 * 70;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD8EB0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDB560");
				object obj8 = obj7 * 2;
				object obj9 = obj7 + obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DE3530");
				bool flag2 = (object)config == null;
				object obj10 = (object)(&nativeArray);
				if (flag2)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"unpckhpd xmm0,xmm6\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180964AB0");
				JobHandle jobHandle = RaycastCommand.ScheduleBatch((NativeArray<RaycastCommand>)(&obj), (NativeArray<RaycastHit>)(&queryParameters), 64, flag ? 1 : 0, (JobHandle)num);
				object obj11 = obj3 * 70;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD8EB0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD8EB0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD8EB0");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD8E60");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD8EB0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"unpckhpd xmm2,xmm2\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180964AB0");
				jobHandle2.Complete();
				nativeArray2.Dispose();
				nativeArray.Dispose();
				obj3 += 2048;
				obj4 = 2048;
				continue;
			}
			return;
		}
		throw new NullReferenceException();
	}

	private unsafe void HoldAboveCardsUnder(List<int> sheetList, NativeArray<byte> batchSettled, NativeArray<int> sheetBatchIndices, NativeArray<float> batchNodes, NativeArray<float> nodeCaps)
	{
		//IL_0045: Expected Obj, but got I4
		//IL_0065: Expected Obj, but got VT
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_0133: Expected I4, but got VT
		//IL_0158: Expected Obj, but got I
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		//IL_01aa: Expected Obj, but got I4
		//IL_01df: Expected Obj, but got I4
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01f6: Expected Obj, but got Ref
		//IL_025a: Expected Obj, but got Ref
		//IL_0277: Expected Obj, but got I
		//IL_02b3: Expected Obj, but got Ref
		//IL_0317: Expected Obj, but got Ref
		//IL_0334: Expected Obj, but got I
		//IL_0370: Expected Obj, but got Ref
		//IL_03d4: Expected Obj, but got Ref
		//IL_03f1: Expected Obj, but got I
		//IL_042d: Expected Obj, but got Ref
		//IL_0491: Expected Obj, but got Ref
		//IL_04ae: Expected Obj, but got I
		//IL_0546: Expected I, but got Obj
		//IL_06ee: Expected VT, but got I4
		//IL_06ee: Expected VT, but got Ref
		//IL_06ee: Expected VT, but got Ref
		//IL_057e: Expected Obj, but got I
		//IL_0510: Expected Obj, but got I4
		//IL_05ef: Expected VT, but got Ref
		//IL_05ef: Expected VT, but got Ref
		//IL_0772: Expected Obj, but got I4
		//IL_064d: Expected Obj, but got I4
		//IL_0663: Expected Obj, but got I
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Expected Obj, but got Unknown
		List<int> list = new List<int>();
		object obj = 0;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [sheetList @ rdx (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num3 >= (nint)0)
			{
				break;
			}
			object obj2 = batchSettled;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ r14_v3+v339 @ rax_v55]");
			if ((nint)0 == 1)
			{
				int item = sheetList.get_Item(num);
				list.Add(item);
			}
			num++;
			obj++;
			num2 = num;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
		if ((nint)0 == 0)
		{
			return;
		}
		PaperDrapeConfig paperDrapeConfig = config;
		bool flag = default;
		QueryParameters queryParameters = new QueryParameters((int)paperDrapeConfig.SupportMask__BackingField, hitMultipleFaces: false, QueryTriggerInteraction.Ignore, flag);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DFFE20");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj3 = (nint)0 * (nint)2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
		object obj4 = 0 + obj3;
		object obj5 = obj4 << 3;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DE4520");
		int[] array = list.ToArray();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD9EB0");
		object obj6 = 0;
		int num4 = 0;
		NativeArray<int> nativeArray = default;
		int num5 = (int)(&nativeArray);
		object obj10 = default;
		object obj13 = default;
		object obj16 = default;
		object obj19 = default;
		PhysicsScene physicsScene = default;
		object obj21 = default;
		object obj22 = default;
		QueryParameters queryParameters2 = default;
		object obj24 = default;
		while (true)
		{
			int num6 = num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)num6 >= (nint)0)
			{
				break;
			}
			int num7 = list.get_Item(num4);
			object obj7 = num7 * 208;
			object obj8 = obj7 + sheets;
			object obj9 = (object)(&obj10);
			obj9 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+60]");
			_ = 0;
			object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj10, -128));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+70]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+80]");
			obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+90]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+A0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+B0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+C0]");
			_ = 0;
			object obj12 = (object)(&obj13);
			obj12 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+60]");
			_ = 0;
			object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj13, -128));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+70]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+80]");
			obj14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+90]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+A0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+B0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+C0]");
			_ = 0;
			object obj15 = (object)(&obj16);
			obj15 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+60]");
			_ = 0;
			object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj16, -128));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+70]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+80]");
			obj17 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+90]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+A0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+B0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+C0]");
			_ = 0;
			object obj18 = (object)(&obj19);
			obj18 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+10]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+20]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+30]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+40]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+50]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+60]");
			_ = 0;
			object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj19, -128));
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+70]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+80]");
			obj20 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+90]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+A0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+B0]");
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v742 @ rdx_v26+C0]");
			_ = 0;
			if (obj6 == null)
			{
				obj6 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18113C6C0");
			OverlapBoxCommand overlapBoxCommand = new OverlapBoxCommand(physicsScene, (Vector3)(&obj21), (Vector3)(&obj22), (Quaternion)flag, queryParameters2);
			num5 = num4 << 6;
			_ = 0;
			_ = 0;
			_ = 0;
			num4++;
			object obj23 = obj24;
		}
		IPaperDrapeService paperDrapeService = this.paperDrapeService;
		object obj30;
		if (this.paperDrapeService != null)
		{
			nint num8 = (nint)paperDrapeService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v563 @ r10_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_05be;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v563 @ r10_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+90]");
			object obj25 = 0;
			int num9 = 0;
			while (true)
			{
				object obj26 = num9 + num9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v874 @ r8_v17+v901 @ rax_v44*8]");
				if (0 == (nint)typeof(IPaperDrapeService))
				{
					break;
				}
				num9++;
				int num10 = num9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v563 @ r10_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+126]");
				if ((nint)num10 < (nint)0)
				{
					continue;
				}
				goto IL_05be;
			}
			object obj27 = num9 + num9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v874 @ r8_v17+8+v962 @ rcx_v27*8]");
			object obj28 = (nint)0 + (nint)19;
			object obj29 = obj28 << 4;
			obj30 = obj29 + num8;
			goto IL_079c;
		}
		throw new NullReferenceException();
		IL_05be:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		object obj31 = default;
		obj30 = obj31;
		goto IL_079c;
		IL_079c:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v967 @ r8_v10] (should have been resolved before IL gen)");
		NativeArray<OverlapBoxCommand> nativeArray2 = default;
		object obj32 = default;
		JobHandle jobHandle = OverlapBoxCommand.ScheduleBatch((NativeArray<OverlapBoxCommand>)(&nativeArray2), (NativeArray<ColliderHit>)(&obj32), 16, flag ? 1 : 0, (JobHandle)queryParameters2);
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"unpckhpd xmm6,xmm6\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180964AB0");
		JobHandle jobHandle2 = default;
		jobHandle2.Complete();
		NativeArray<OverlapBoxCommand> nativeArray3 = default;
		nativeArray3.Dispose();
		NativeArray<ColliderHit> nativeArray4 = default;
		nativeArray4.Dispose();
		nativeArray.Dispose();
	}

	private void RecordSupports(int sheet, int batchIndex, NativeArray<int> touchedSheets)
	{
		//IL_0011: Expected Obj, but got I4
		//IL_0025: Expected Obj, but got I4
		//IL_009e: Expected Obj, but got I4
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00d0: Expected I4, but got I8
		//IL_0073: Expected I4, but got Obj
		//IL_00fc: Expected Obj, but got I4
		//IL_011c: Expected Obj, but got I4
		//IL_0125: Expected Obj, but got I4
		//IL_0132: Expected Obj, but got VT
		//IL_0140: Expected Obj, but got I4
		//IL_015d: Expected Obj, but got I
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected Obj, but got Unknown
		//IL_01b0: Expected VT, but got Obj
		//IL_01be: Expected Obj, but got I4
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected Obj, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected Obj, but got Unknown
		int num = sheet;
		object obj = 0;
		do
		{
			int[] array = supports;
			object obj2 = sheet * 4;
			object obj3 = obj + obj2;
			int num2 = array[obj3];
			if (array[obj3] >= 0)
			{
				num = (int)restingCounts;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v351 @ rdx_v7 (System.Int32)+20+v31 @ r8_v5 (System.Int32)*4]");
				_ = -1;
			}
			int[] array2 = supports;
			object obj4 = sheet * 4;
			object obj5 = obj + obj4;
			obj++;
			array2[obj5] = -1;
		}
		while ((nint)obj < 4);
		object obj6 = sheet + 2;
		object obj7 = obj6 << 4;
		NativeArray<int> nativeArray = touchedSheets;
		object obj8 = 0;
		object obj9 = 0;
		while ((nint)obj8 < 4)
		{
			object obj10 = touchedSheets;
			object obj11 = batchIndex * 70;
			object obj12 = obj11 + obj9;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ rax_v12+v392 @ rcx_v8*4]");
			object obj13 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ rax_v12+v392 @ rcx_v8*4]");
			if ((nint)0 >= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ rax_v12+v392 @ rcx_v8*4]");
				if ((nint)0 != sheet)
				{
					nativeArray = (NativeArray<int>)supports;
					object obj14 = sheet + 2;
					object obj15 = obj14 << 4;
					object obj16 = obj15 + (object)supports;
					num = 0;
					while (true)
					{
						object obj17 = obj16;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ rax_v12+v392 @ rcx_v8*4]");
						if (obj17 == null)
						{
							break;
						}
						num++;
						obj16 += 4;
						if (num >= 4)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v390 @ rax_v12+v392 @ rcx_v8*4]");
							_ = 0;
							int[] array3 = restingCounts;
							int num3 = array3[obj13] + 1;
							array3[obj13] = num3;
							obj8++;
							obj7 += 4;
							break;
						}
					}
				}
			}
			obj9++;
			if ((nint)obj9 >= 70)
			{
				break;
			}
		}
	}

	private bool IsSupport(int sheet, int under)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_002f: Expected Obj, but got I4
		//IL_00f0: Expected I4, but got Obj
		//IL_006b: Expected Obj, but got I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		int[] array = supports;
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = sheet * 4;
			object obj4 = obj2 + obj3;
			if ((nint)obj4 >= array.Length)
			{
				break;
			}
			object obj5 = sheet * 4;
			object obj6 = obj + obj5;
			if (array[obj6] != under)
			{
				obj2++;
				obj++;
				if ((nint)obj >= 4)
				{
					return false;
				}
				continue;
			}
			return true;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	private void ShowShape(int sheet, NativeArray<float> batchNodes, int start, bool gradually)
	{
		//IL_021a: Expected I, but got Obj
		//IL_00c2: Invalid comparison between I4 and F4
		//IL_0252: Expected Obj, but got I
		//IL_025b: Expected Obj, but got I4
		//IL_02d3: Expected Obj, but got I
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected Obj, but got Unknown
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected Obj, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		_003C_003Ec__DisplayClass50_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass50_0();
		CS_0024_003C_003E8__locals3.sheet = sheet;
		int[] array = sheetSlots;
		List<Reshape> list = reshapes;
		if (list._size > 0)
		{
			Predicate<Reshape> match = (Reshape reshape2) =>
			{
				//IL_0053: Expected I4, but got Obj
				//IL_0031: Expected Obj, but got I4
				if (reshape2 == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				object obj11 = reshape2.Sheet - CS_0024_003C_003E8__locals3.sheet;
				return obj11 == null;
			};
			int num = ((List<System.__Canon>)(object)list).RemoveAll((Predicate<System.__Canon>)match);
		}
		object obj = default;
		if (obj != null)
		{
			PaperDrapeConfig paperDrapeConfig = config;
			if (0f < paperDrapeConfig.ReshapeDuration__BackingField)
			{
				Reshape reshape = new Reshape(0);
				float[] array2 = new float[210];
				reshape.From = array2;
				float[] to = new float[210];
				reshape.To = to;
				float[] current = new float[210];
				reshape.Current = current;
				reshape.Sheet = CS_0024_003C_003E8__locals3.sheet;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015C50");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD5F90");
				List<System.__Canon> list2 = (List<System.__Canon>)(object)reshapes;
				int version = list2._version + 1;
				list2._version = version;
				System.__Canon[] items = list2._items;
				if (list2._size >= items.Length)
				{
					list2.AddWithResize((System.__Canon)(object)reshape);
					return;
				}
				int size = list2._size + 1;
				list2._size = size;
				int num2 = default;
				items[num2] = (System.__Canon)(object)reshape;
				return;
			}
		}
		IPaperDrapeService paperDrapeService = this.paperDrapeService;
		nint num3 = (nint)paperDrapeService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ r9_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0292;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ r9_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r8_v8+v383 @ rax_v18*8]");
			if (0 == (nint)typeof(IPaperDrapeService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ r9_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.IPaperDrapeService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_0292;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ r8_v8+8+v449 @ rcx_v13*8]");
		object obj7 = (nint)0 + (nint)3;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num3;
		goto IL_02a1;
		IL_02a1:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v446 @ rax_v11] (should have been resolved before IL gen)");
		return;
		IL_0292:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02a1;
	}

	private void AdvanceReshapes()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0086: Invalid comparison between I4 and F4
		//IL_02a5: Expected Obj, but got I4
		//IL_00a6: Expected F4, but got I4
		//IL_02bb: Expected Obj, but got I
		//IL_00e9: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_0121: Expected Obj, but got I
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0196: Expected Obj, but got I
		//IL_01be: Invalid comparison between F4 and I4
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_021f: Expected Obj, but got I4
		List<Reshape> list = reshapes;
		bool flag = (nint)reshapes < 0;
		object obj = list._size - 1;
		if (flag)
		{
			return;
		}
		object obj8;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			float deltaTime = Time.deltaTime;
			PaperDrapeConfig paperDrapeConfig = config;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v9+30]");
			float num = 0f + deltaTime;
			float num2 = num / paperDrapeConfig.ReshapeDuration__BackingField;
			if (0f > num2)
			{
				num2 = 0f;
			}
			else if (num2 > 1f)
			{
				num2 = 1f;
			}
			float num3 = 1f - num2;
			float num4 = 1f - num2;
			float num5 = num3 * num3;
			float num6 = num5 * num4;
			float num7 = 1f - num6;
			object obj2 = 32;
			do
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v9+18]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v9+20]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v9+28]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r9_v6+v86 @ rdx_v7]");
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r9_v6+v93 @ r8_v7]");
				object obj6 = num8 - 0;
				float num9 = (float)obj6 * num7;
				float num10 = num9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r9_v6+v93 @ r8_v7]");
				float num11 = num10 + 0f;
				obj2 += 4;
			}
			while ((nint)obj2 < 872);
			int[] array = sheetSlots;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v9+10]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015C50");
			float num12 = num2 - 1f;
			bool flag2 = num12 < 0f;
			if (!(num2 < 1f))
			{
				flag2 = (nint)reshapes < 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
			}
			obj--;
			obj8 = !flag2;
		}
		while (obj8 != null);
	}

	public TicketRoomDrape()
	{
		List<TicketPile> list = new List<TicketPile>();
		piles = list;
		pileFirstSheets = new Dictionary<TicketPile, int>();
		pendingSheets = new HashSet<int>();
		pendingList = new List<int>();
		reshapes = new List<Reshape>();
		sheetsWithOwnSlot = new HashSet<int>();
		base._002Ector();
	}
}
