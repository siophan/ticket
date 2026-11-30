using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PaperDrapeService;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace GameScripts.PaperDrape
{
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
			}
		}

		private const int MaxHitsPerRay = 3;

		private const int MaxSupports = 4;

		private const int MaxOverlaps = 24;

		private const int RaysBatchSheets = 2048;

		private const int MaxEasingCards = 256;

		private const float OverlapDepth = 0.03f;

		[SerializeField]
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

		private int SheetCount => 0;

		[Inject]
		private void Construct(IPaperDrapeService paperDrapeService, IConfigsProvider configsProvider)
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		private void DrapeEveryCard()
		{
		}

		private void StartFollowing(TicketPile pile)
		{
		}

		private void StopFollowing(TicketPile pile)
		{
		}

		private void Follow(PileTicket card, int sheet)
		{
		}

		private void FollowMadeCard(PileTicket card)
		{
		}

		private void GiveOwnSlot(int sheet)
		{
		}

		private int SheetOf(PileTicket card)
		{
			return 0;
		}

		private void ReleaseSupportsOf(PileTicket card)
		{
		}

		private void RedrapeWhereItLies(PileTicket card)
		{
		}

		private void FollowShiftedCards(IReadOnlyList<PileTicket> shiftedCards, Vector3 shift)
		{
		}

		private void HandOverShape(PileTicket card, Ticket ticket)
		{
		}

		private void StopDraping(PileTicket card)
		{
		}

		private void DrapePendingCards()
		{
		}

		private PaperSheet DescribeSheet(PileTicket card, int sheet)
		{
			return default;
		}

		private void Drape(List<int> sheetList, bool reshapeGradually)
		{
		}

		private void FindSupports(NativeArray<int> batchSheets, NativeArray<float> colliderGaps, NativeArray<float> paperDistances, NativeArray<int> paperSheets, NativeArray<float2> paperPoints, NativeArray<int> touchedSheets)
		{
		}

		private void HoldAboveCardsUnder(List<int> sheetList, NativeArray<byte> batchSettled, NativeArray<int> sheetBatchIndices, NativeArray<float> batchNodes, NativeArray<float> nodeCaps)
		{
		}

		private void RecordSupports(int sheet, int batchIndex, NativeArray<int> touchedSheets)
		{
		}

		private bool IsSupport(int sheet, int under)
		{
			return false;
		}

		private void ShowShape(int sheet, NativeArray<float> batchNodes, int start, bool gradually)
		{
		}

		private void AdvanceReshapes()
		{
		}
	}
}
