using System;
using System.Collections.Generic;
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

namespace GameScripts.PaperDrape
{
	public class TicketRoomDrape : MonoBehaviour, IInjectable
	{
		private class Reshape
		{
			public readonly int Sheet;

			public readonly float[] From = new float[PaperDrapeGrid.SlotStride];

			public readonly float[] To = new float[PaperDrapeGrid.SlotStride];

			public readonly float[] Current = new float[PaperDrapeGrid.SlotStride];

			public float Elapsed;

			// [recovered]
			public Reshape(int sheet)
			{
				Sheet = sheet;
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

		private readonly List<TicketPile> piles = new List<TicketPile>();

		private readonly Dictionary<TicketPile, int> pileFirstSheets = new Dictionary<TicketPile, int>();

		private readonly HashSet<int> pendingSheets = new HashSet<int>();

		private readonly List<int> pendingList = new List<int>();

		private readonly List<Reshape> reshapes = new List<Reshape>();

		private readonly HashSet<int> sheetsWithOwnSlot = new HashSet<int>();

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

		// [recovered]
		private int SheetCount => cards != null ? cards.Length : 0;

		// [recovered]
		[Inject]
		private void Construct(IPaperDrapeService paperDrapeService, IConfigsProvider configsProvider)
		{
			this.paperDrapeService = paperDrapeService;
			config = configsProvider.GetConfig<PaperDrapeConfig>();
		}

		// [recovered]
		private void Start()
		{
			if (!room.IsRestored)
			{
				room.OnRestored += DrapeEveryCard;
			}
			else
			{
				DrapeEveryCard();
			}
		}

		// [recovered]
		private void Update()
		{
			AdvanceReshapes();
		}

		// [recovered]
		private void LateUpdate()
		{
			DrapePendingCards();
		}

		// [recovered]
		private void OnDestroy()
		{
			room.OnRestored -= DrapeEveryCard;
			for (int i = 0; i < piles.Count; i++)
			{
				StopFollowing(piles[i]);
			}
			if (pouredSlotCount > 0)
			{
				paperDrapeService.ReleaseSlots(firstSlot, pouredSlotCount);
			}
			foreach (int sheet in sheetsWithOwnSlot)
			{
				paperDrapeService.ReleaseSlots(sheetSlots[sheet], 1);
			}
			if (sheets.IsCreated)
			{
				sheets.Dispose();
			}
			if (colliderSheets.IsCreated)
			{
				colliderSheets.Dispose();
			}
		}

		// [recovered]
		private void DrapeEveryCard()
		{
			room.OnRestored -= DrapeEveryCard;
			GetComponentsInChildren(piles);
			int count = 0;
			for (int i = 0; i < piles.Count; i++)
			{
				pileFirstSheets[piles[i]] = count;
				count += piles[i].CardCount;
				pouredSlotCount += piles[i].PouredCardCount;
			}
			if (count == 0)
			{
				return;
			}
			cards = new PileTicket[count];
			supports = new int[count * MaxSupports];
			restingCounts = new int[count];
			settled = new bool[count];
			sheetSlots = new int[count];
			Array.Fill(supports, -1);
			Array.Fill(sheetSlots, -1);
			sheets = new NativeArray<PaperSheet>(count, Allocator.Persistent);
			colliderSheets = new NativeHashMap<ulong, int>(count, Allocator.Persistent);
			firstSlot = pouredSlotCount > 0 ? paperDrapeService.ReserveSlots(pouredSlotCount) : 0;
			List<int> sheetList = new List<int>(count);
			int slot = firstSlot;
			for (int i = 0; i < piles.Count; i++)
			{
				int first = pileFirstSheets[piles[i]];
				for (int j = 0; j < piles[i].PouredCardCount; j++)
				{
					sheetSlots[first + j] = slot++;
				}
				for (int sheet = first; sheet - first < piles[i].PlacedCardCount; sheet++)
				{
					PileTicket card = piles[i].GetCard(sheet - first);
					if (card == null)
					{
						continue;
					}
					if (sheetSlots[sheet] < 0)
					{
						GiveOwnSlot(sheet);
					}
					Follow(card, sheet);
					sheetList.Add(sheet);
				}
				StartFollowing(piles[i]);
			}
			Drape(sheetList, reshapeGradually: false);
		}

		// [recovered]
		private void StartFollowing(TicketPile pile)
		{
			pile.OnCardMade += FollowMadeCard;
			pile.OnCardWoken += ReleaseSupportsOf;
			pile.OnCardFrozen += RedrapeWhereItLies;
			pile.OnCardsShifted += FollowShiftedCards;
			pile.OnCardTaken += HandOverShape;
			pile.OnCardReturnedToCone += StopDraping;
		}

		// [recovered]
		private void StopFollowing(TicketPile pile)
		{
			pile.OnCardMade -= FollowMadeCard;
			pile.OnCardWoken -= ReleaseSupportsOf;
			pile.OnCardFrozen -= RedrapeWhereItLies;
			pile.OnCardsShifted -= FollowShiftedCards;
			pile.OnCardTaken -= HandOverShape;
			pile.OnCardReturnedToCone -= StopDraping;
		}

		// [recovered]
		private void Follow(PileTicket card, int sheet)
		{
			cards[sheet] = card;
			colliderSheets[EntityId.ToULong(card.Collider.GetEntityId())] = sheet;
			sheets[sheet] = DescribeSheet(card, sheet);
			card.ApplyDrapeSlot(paperDrapeService.UserValueOf(sheetSlots[sheet]));
		}

		// [recovered]
		private void FollowMadeCard(PileTicket card)
		{
			int sheet = pileFirstSheets[card.Pile] + card.Index;
			if (sheetSlots[sheet] < 0)
			{
				GiveOwnSlot(sheet);
			}
			Follow(card, sheet);
		}

		// [recovered]
		private void GiveOwnSlot(int sheet)
		{
			sheetSlots[sheet] = paperDrapeService.ReserveSlots(1);
			sheetsWithOwnSlot.Add(sheet);
		}

		// [recovered]
		private int SheetOf(PileTicket card)
		{
			return pileFirstSheets[card.Pile] + card.Index;
		}

		// [recovered] a woken card stops resting on its supports; a support nothing rests on any more is redraped
		private void ReleaseSupportsOf(PileTicket card)
		{
			int sheet = SheetOf(card);
			for (int i = 0; i < MaxSupports; i++)
			{
				int under = supports[sheet * MaxSupports + i];
				if (under < 0)
				{
					continue;
				}
				supports[sheet * MaxSupports + i] = -1;
				restingCounts[under]--;
				if (restingCounts[under] == 0 && !settled[under] && cards[under] != null)
				{
					pendingSheets.Add(under);
				}
			}
		}

		// [recovered]
		private void RedrapeWhereItLies(PileTicket card)
		{
			int sheet = SheetOf(card);
			sheets[sheet] = DescribeSheet(card, sheet);
			pendingSheets.Add(sheet);
		}

		// [recovered] move the cached sheet transforms along with the shifted cards
		private void FollowShiftedCards(IReadOnlyList<PileTicket> shiftedCards, Vector3 shift)
		{
			for (int i = 0; i < shiftedCards.Count; i++)
			{
				int sheet = SheetOf(shiftedCards[i]);
				PaperSheet paperSheet = sheets[sheet];
				float3 offset = shift;
				paperSheet.ModelToWorld.c3.xyz += offset;
				paperSheet.WorldToModel.c3.xyz -= math.mul(new float3x3(paperSheet.WorldToModel), offset);
				paperSheet.ColliderCenter += offset;
				sheets[sheet] = paperSheet;
			}
		}

		// [recovered]
		private void HandOverShape(PileTicket card, Ticket ticket)
		{
			if (ticket != null)
			{
				ticket.Drape.BendLike(sheetSlots[SheetOf(card)]);
			}
			StopDraping(card);
		}

		// [recovered]
		private void StopDraping(PileTicket card)
		{
			int sheet = SheetOf(card);
			ReleaseSupportsOf(card);
			colliderSheets.Remove(EntityId.ToULong(card.Collider.GetEntityId()));
			cards[sheet] = null;
			pendingSheets.Remove(sheet);
			reshapes.RemoveAll((Reshape reshape) => reshape.Sheet == sheet);
			if (sheetsWithOwnSlot.Remove(sheet))
			{
				paperDrapeService.ReleaseSlots(sheetSlots[sheet], 1);
				sheetSlots[sheet] = -1;
			}
		}

		// [recovered]
		private void DrapePendingCards()
		{
			if (pendingSheets.Count == 0)
			{
				return;
			}
			pendingList.Clear();
			foreach (int sheet in pendingSheets)
			{
				if (cards[sheet] != null && !cards[sheet].IsAwake)
				{
					pendingList.Add(sheet);
				}
			}
			pendingSheets.Clear();
			if (pendingList.Count > 0)
			{
				Drape(pendingList, pendingList.Count + reshapes.Count <= MaxEasingCards);
			}
		}

		// [recovered]
		private PaperSheet DescribeSheet(PileTicket card, int sheet)
		{
			BoxCollider box = card.Collider;
			Transform model = card.Model;
			Vector3 sinkDirection = model.TransformDirection(Vector3.forward).normalized;
			Vector3 back = model.TransformPoint(0f, 0f, PaperDrapeGrid.BackFaceZ);
			Vector3 front = model.TransformPoint(0f, 0f, PaperDrapeGrid.FrontFaceZ);
			Vector3 colliderBottom = box.transform.TransformPoint(box.center - Vector3.up * (box.size.y * 0.5f));
			Vector3 colliderTop = box.transform.TransformPoint(box.center + Vector3.up * (box.size.y * 0.5f));
			TicketPile pile = card.Pile;
			float curlShare = (float)math.hash(new int2(pile.Id, card.Index)) * 2.3283064E-10f * 2f - 1f;
			return new PaperSheet
			{
				ModelToWorld = model.localToWorldMatrix,
				WorldToModel = model.worldToLocalMatrix,
				SinkDirection = sinkDirection,
				ColliderCenter = box.transform.TransformPoint(box.center),
				ColliderHalfSize = Vector3.Scale(box.size * 0.5f, box.transform.lossyScale),
				ColliderRotation = box.transform.rotation,
				ColliderBelowBack = Vector3.Dot(colliderBottom - back, sinkDirection),
				ColliderAboveFront = Vector3.Dot(front - colliderTop, sinkDirection),
				NodeSpacing = new float2(model.TransformVector(PaperDrapeGrid.CellWidth, 0f, 0f).magnitude, model.TransformVector(0f, PaperDrapeGrid.CellLength, 0f).magnitude),
				Gravity = Mathf.Max(0f, 0f - sinkDirection.y),
				Curl = curlShare * config.MaxCurl,
				Slot = sheetSlots[sheet]
			};
		}

		// [recovered] find supports, then solve unsettled sheets (pass 0) and settled sheets held above the
		// cards under them (pass 1), and show the resulting shapes
		private void Drape(List<int> sheetList, bool reshapeGradually)
		{
			int count = sheetList.Count;
			NativeArray<int> batchSheets = new NativeArray<int>(count, Allocator.TempJob);
			NativeArray<int> sheetBatchIndices = new NativeArray<int>(SheetCount, Allocator.TempJob);
			NativeArray<float> colliderGaps = new NativeArray<float>(count * PaperDrapeGrid.NodeCount, Allocator.TempJob);
			NativeArray<float> paperDistances = new NativeArray<float>(count * PaperDrapeGrid.NodeCount, Allocator.TempJob);
			NativeArray<int> paperSheets = new NativeArray<int>(count * PaperDrapeGrid.NodeCount, Allocator.TempJob);
			NativeArray<float2> paperPoints = new NativeArray<float2>(count * PaperDrapeGrid.NodeCount, Allocator.TempJob);
			NativeArray<int> touchedSheets = new NativeArray<int>(count * PaperDrapeGrid.NodeCount, Allocator.TempJob);
			NativeArray<byte> batchSettled = new NativeArray<byte>(count, Allocator.TempJob);
			NativeArray<float> gaps = new NativeArray<float>(count * PaperDrapeGrid.NodeCount, Allocator.TempJob);
			NativeArray<float> nodeCaps = new NativeArray<float>(count * PaperDrapeGrid.NodeCount, Allocator.TempJob);
			NativeArray<float> batchNodes = new NativeArray<float>(count * PaperDrapeGrid.SlotStride, Allocator.TempJob);
			try
			{
				for (int i = 0; i < SheetCount; i++)
				{
					sheetBatchIndices[i] = -1;
				}
				for (int i = 0; i < count; i++)
				{
					batchSheets[i] = sheetList[i];
					sheetBatchIndices[sheetList[i]] = i;
				}
				FindSupports(batchSheets, colliderGaps, paperDistances, paperSheets, paperPoints, touchedSheets);
				for (int i = 0; i < count; i++)
				{
					RecordSupports(sheetList[i], i, touchedSheets);
				}
				for (int i = 0; i < count; i++)
				{
					int sheet = sheetList[i];
					settled[sheet] |= restingCounts[sheet] == 0;
					batchSettled[i] = (byte)(settled[sheet] ? 1 : 0);
				}
				for (int i = 0; i < nodeCaps.Length; i++)
				{
					nodeCaps[i] = float.MaxValue;
				}
				float stiffness = 0.000981f / (config.OverhangDroop * 8f);
				for (byte pass = 0; pass <= 1; pass++)
				{
					if (pass == 1)
					{
						HoldAboveCardsUnder(sheetList, batchSettled, sheetBatchIndices, batchNodes, nodeCaps);
					}
					PaperDrapeGapsJob gapsJob = new PaperDrapeGapsJob
					{
						Sheets = sheets,
						BatchSheets = batchSheets,
						BatchSettled = batchSettled,
						SheetBatchIndices = sheetBatchIndices,
						ColliderGaps = colliderGaps,
						PaperDistances = paperDistances,
						PaperSheets = paperSheets,
						PaperPoints = paperPoints,
						SlotNodes = paperDrapeService.Nodes,
						BatchNodes = batchNodes,
						NodeCaps = nodeCaps,
						Settled = pass,
						Clearance = config.Clearance,
						Gaps = gaps
					};
					PaperDrapeSolveJob solveJob = new PaperDrapeSolveJob
					{
						Sheets = sheets,
						BatchSheets = batchSheets,
						BatchSettled = batchSettled,
						Gaps = gaps,
						Settled = pass,
						Stiffness = stiffness,
						MaxSink = config.MaxSink,
						Iterations = config.SolverIterations,
						BatchNodes = batchNodes
					};
					JobHandle gapsHandle = gapsJob.Schedule(count, 64);
					solveJob.Schedule(count, 16, gapsHandle).Complete();
				}
				for (int i = 0; i < count; i++)
				{
					ShowShape(sheetList[i], batchNodes, i * PaperDrapeGrid.SlotStride, reshapeGradually);
				}
			}
			finally
			{
				batchSheets.Dispose();
				sheetBatchIndices.Dispose();
				colliderGaps.Dispose();
				paperDistances.Dispose();
				paperSheets.Dispose();
				paperPoints.Dispose();
				touchedSheets.Dispose();
				batchSettled.Dispose();
				gaps.Dispose();
				nodeCaps.Dispose();
				batchNodes.Dispose();
			}
		}

		// [recovered] cast MaxHitsPerRay rays per node along the sink direction, in batches of RaysBatchSheets sheets
		private void FindSupports(NativeArray<int> batchSheets, NativeArray<float> colliderGaps, NativeArray<float> paperDistances, NativeArray<int> paperSheets, NativeArray<float2> paperPoints, NativeArray<int> touchedSheets)
		{
			PhysicsScene physicsScene = Physics.defaultPhysicsScene;
			QueryParameters queryParameters = new QueryParameters(config.SupportMask, false, QueryTriggerInteraction.Ignore, false);
			RaycastCommand template = new RaycastCommand(physicsScene, Vector3.zero, Vector3.down, queryParameters, 1f);
			for (int start = 0; start < batchSheets.Length; start += RaysBatchSheets)
			{
				int sheetCount = Mathf.Min(batchSheets.Length - start, RaysBatchSheets);
				int rayCount = sheetCount * PaperDrapeGrid.NodeCount;
				NativeArray<int> batch = batchSheets.GetSubArray(start, sheetCount);
				NativeArray<RaycastCommand> commands = new NativeArray<RaycastCommand>(rayCount, Allocator.TempJob);
				NativeArray<RaycastHit> hits = new NativeArray<RaycastHit>(rayCount * MaxHitsPerRay, Allocator.TempJob);
				try
				{
					JobHandle raysHandle = new PaperDrapeRaysJob
					{
						Sheets = sheets,
						BatchSheets = batch,
						Template = template,
						Reach = config.SupportReach,
						Commands = commands
					}.Schedule(rayCount, 256);
					JobHandle castHandle = RaycastCommand.ScheduleBatch(commands, hits, 64, MaxHitsPerRay, raysHandle);
					int nodeStart = start * PaperDrapeGrid.NodeCount;
					new PaperDrapeSupportsJob
					{
						Hits = hits,
						MaxHits = MaxHitsPerRay,
						Sheets = sheets,
						BatchSheets = batch,
						ColliderSheets = colliderSheets,
						Reach = config.SupportReach,
						TouchDistance = config.TouchDistance,
						ColliderGaps = colliderGaps.GetSubArray(nodeStart, rayCount),
						PaperDistances = paperDistances.GetSubArray(nodeStart, rayCount),
						PaperSheets = paperSheets.GetSubArray(nodeStart, rayCount),
						PaperPoints = paperPoints.GetSubArray(nodeStart, rayCount),
						TouchedSheets = touchedSheets.GetSubArray(nodeStart, rayCount)
					}.Schedule(sheetCount, 16, castHandle).Complete();
				}
				finally
				{
					commands.Dispose();
					hits.Dispose();
				}
			}
		}

		// [recovered] overlap each settled sheet's collider box (deepened by OverlapDepth along the sink direction)
		// and cap its node gaps above the cards it overlaps
		private void HoldAboveCardsUnder(List<int> sheetList, NativeArray<byte> batchSettled, NativeArray<int> sheetBatchIndices, NativeArray<float> batchNodes, NativeArray<float> nodeCaps)
		{
			List<int> settledList = new List<int>();
			for (int i = 0; i < sheetList.Count; i++)
			{
				if (batchSettled[i] == 1)
				{
					settledList.Add(sheetList[i]);
				}
			}
			if (settledList.Count == 0)
			{
				return;
			}
			QueryParameters queryParameters = new QueryParameters(config.SupportMask, false, QueryTriggerInteraction.Ignore, false);
			NativeArray<OverlapBoxCommand> commands = new NativeArray<OverlapBoxCommand>(settledList.Count, Allocator.TempJob);
			NativeArray<ColliderHit> overlaps = new NativeArray<ColliderHit>(settledList.Count * MaxOverlaps, Allocator.TempJob);
			NativeArray<int> settledSheets = new NativeArray<int>(settledList.ToArray(), Allocator.TempJob);
			try
			{
				for (int i = 0; i < settledList.Count; i++)
				{
					PaperSheet sheet = sheets[settledList[i]];
					float3 center = sheet.ColliderCenter + sheet.SinkDirection * (OverlapDepth * 0.5f);
					float3 halfExtents = sheet.ColliderHalfSize + new float3(0f, OverlapDepth * 0.5f, 0f);
					commands[i] = new OverlapBoxCommand(Physics.defaultPhysicsScene, center, halfExtents, sheet.ColliderRotation, queryParameters);
				}
				JobHandle overlapHandle = OverlapBoxCommand.ScheduleBatch(commands, overlaps, 16, MaxOverlaps);
				new PaperDrapeOverlapsJob
				{
					Overlaps = overlaps,
					MaxOverlaps = MaxOverlaps,
					Sheets = sheets,
					SettledSheets = settledSheets,
					SheetBatchIndices = sheetBatchIndices,
					ColliderSheets = colliderSheets,
					SlotNodes = paperDrapeService.Nodes,
					BatchNodes = batchNodes,
					Reach = config.SupportReach,
					Clearance = config.Clearance,
					NodeCaps = nodeCaps
				}.Schedule(settledList.Count, 16, overlapHandle).Complete();
			}
			finally
			{
				commands.Dispose();
				overlaps.Dispose();
				settledSheets.Dispose();
			}
		}

		// [recovered] replace the sheet's supports with up to MaxSupports sheets its nodes touch
		private void RecordSupports(int sheet, int batchIndex, NativeArray<int> touchedSheets)
		{
			for (int i = 0; i < MaxSupports; i++)
			{
				int under = supports[sheet * MaxSupports + i];
				if (under >= 0)
				{
					restingCounts[under]--;
				}
				supports[sheet * MaxSupports + i] = -1;
			}
			int count = 0;
			for (int node = 0; node < PaperDrapeGrid.NodeCount && count < MaxSupports; node++)
			{
				int under = touchedSheets[batchIndex * PaperDrapeGrid.NodeCount + node];
				if (under < 0 || under == sheet || IsSupport(sheet, under))
				{
					continue;
				}
				supports[sheet * MaxSupports + count] = under;
				restingCounts[under]++;
				count++;
			}
		}

		// [recovered]
		private bool IsSupport(int sheet, int under)
		{
			for (int i = 0; i < MaxSupports; i++)
			{
				if (supports[sheet * MaxSupports + i] == under)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		private void ShowShape(int sheet, NativeArray<float> batchNodes, int start, bool gradually)
		{
			int slot = sheetSlots[sheet];
			if (reshapes.Count > 0)
			{
				reshapes.RemoveAll((Reshape reshape) => reshape.Sheet == sheet);
			}
			if (gradually && config.ReshapeDuration > 0f)
			{
				Reshape reshape = new Reshape(sheet);
				paperDrapeService.ReadSlot(slot, reshape.From, 0);
				NativeArray<float>.Copy(batchNodes, start, reshape.To, 0, PaperDrapeGrid.SlotStride);
				reshapes.Add(reshape);
			}
			else
			{
				paperDrapeService.WriteSlot(slot, batchNodes, start);
			}
		}

		// [recovered] ease (out-cubic) every reshaping sheet from its old to its new shape
		private void AdvanceReshapes()
		{
			for (int i = reshapes.Count - 1; i >= 0; i--)
			{
				Reshape reshape = reshapes[i];
				reshape.Elapsed += Time.deltaTime;
				float t = Mathf.Clamp01(reshape.Elapsed / config.ReshapeDuration);
				float eased = 1f - (1f - t) * (1f - t) * (1f - t);
				for (int k = 0; k < PaperDrapeGrid.SlotStride; k++)
				{
					reshape.Current[k] = reshape.From[k] + (reshape.To[k] - reshape.From[k]) * eased;
				}
				paperDrapeService.WriteSlot(sheetSlots[reshape.Sheet], reshape.Current, 0);
				if (t >= 1f)
				{
					reshapes.RemoveAt(i);
				}
			}
		}
	}
}
