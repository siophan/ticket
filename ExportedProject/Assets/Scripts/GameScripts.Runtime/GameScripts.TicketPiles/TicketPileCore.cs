using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using GameScripts.Vaults;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace GameScripts.TicketPiles
{
	[RequireComponent(typeof(MeshCollider))]
	public class TicketPileCore : MonoBehaviour, IInjectable
	{
		[BurstCompile]
		internal struct SlideModelsJob : IJobParallelForTransform
		{
			[ReadOnly]
			public NativeArray<Vector3> Rests;

			[ReadOnly]
			public NativeArray<Vector3> Drops;

			public float Shift;

			// [recovered] (operands lost; model = rest + drop direction * shift)
			public void Execute(int index, TransformAccess model)
			{
				if (model.isValid)
				{
					model.localPosition = Rests[index] + Drops[index] * Shift;
				}
			}
		}

		private const float LooseReach = 2.5f;

		private const float LooseRestingHeight = 0.1f;

		private const float GoingUnderDepth = 0.01f;

		private const float UnderFloorMargin = 0.005f;

		private const double LandingMillisecondsPerFrame = 2.0;

		private const int LandingBatch = 250;

		private const float SupportReach = 0.02f;

		private const float SupportInset = 0.001f;

		private const int OnConePasses = 4;

		private const int CarriedCapacity = 50000;

		private static readonly RaycastHit[] SupportHits = new RaycastHit[32]; // [recovered]

		private static readonly Collider[] CardsAround = new Collider[64]; // [recovered]

		[SerializeField]
		private float footRadius = 8.28f; // [recovered]

		[SerializeField]
		private float height = 22.9f; // [recovered]

		[SerializeField]
		private float roundTopRadius = 0.7f; // [recovered]

		[SerializeField]
		private int stepCount = 38; // [recovered]

		[SerializeField]
		private TicketPileCoreLining lining;

		private readonly Dictionary<TicketPile, bool[]> lyingOnCone = new Dictionary<TicketPile, bool[]>();

		private readonly Dictionary<TicketPile, bool[]> startingInside = new Dictionary<TicketPile, bool[]>();

		private readonly List<PileTicket> carried = new List<PileTicket>();

		private readonly Dictionary<PileTicket, int> carriedSlots = new Dictionary<PileTicket, int>();

		private readonly List<float> carriedTops = new List<float>();

		private TransformAccessArray carriedModels;

		private NativeList<Vector3> carriedModelRests;

		private NativeList<Vector3> carriedModelDrops;

		private readonly HashSet<PileTicket> leaning = new HashSet<PileTicket>();

		private readonly List<PileTicket> settling = new List<PileTicket>();

		private readonly HashSet<PileTicket> changedWhileSinking = new HashSet<PileTicket>();

		private readonly Stack<PileTicket> cardsToLookAt = new Stack<PileTicket>();

		private readonly List<PileTicket> goneUnder = new List<PileTicket>();

		private readonly Dictionary<TicketPile, List<PileTicket>> shiftedByPile = new Dictionary<TicketPile, List<PileTicket>>();

		private TicketPileCoreConfig config;

		private TicketRoom room;

		private CodeTicketDealer codeTicketDealer;

		private MeshCollider coneCollider;

		private float floorHeight;

		private CancellationTokenSource watching;

		private int[] cardsAboveStep;

		private int cardsLeft;

		public float SunkDepth { get; private set; }

		public bool IsSinking { get; private set; }

		// [recovered]
		public float FloorRadius => RadiusAt(FloorInCone);

		public TicketPile HiddenTickets { get; private set; }

		internal float FootRadius => footRadius; // [recovered]

		internal float Height => height; // [recovered]

		// [recovered]
		internal MeshCollider ConeCollider
		{
			get
			{
				if ((bool)coneCollider)
				{
					return coneCollider;
				}
				return coneCollider = GetComponent<MeshCollider>();
			}
		}

		// [recovered] (the local point was lost; the tip of the round top on the cone axis)
		internal Vector3 Tip => transform.TransformPoint(new Vector3(0f, TopHeight, 0f));

		// [recovered]
		internal float TopHeight => RoundTopCentreHeight + roundTopRadius;

		internal float RoundTopRadius => roundTopRadius; // [recovered]

		// [recovered]
		internal float RoundTopCentreHeight => height - roundTopRadius * SlopeLength / footRadius;

		// [recovered]
		internal float RoundTopMeetsSlope => roundTopRadius * footRadius / SlopeLength + RoundTopCentreHeight;

		// [recovered]
		private float SlopeLength => (float)Math.Sqrt(footRadius * footRadius + height * height);

		// [recovered]
		public int HiddenCardCount
		{
			get
			{
				int count = 0;
				IReadOnlyList<TicketPile> piles = Room.Piles;
				for (int i = 0; i < piles.Count; i++)
				{
					count += piles[i].HiddenCardCount;
				}
				return count;
			}
		}

		// [recovered] the first non-hidden pile still holding hidden cards, else the hidden-tickets pile.
		public TicketPile PileGivingOutNext
		{
			get
			{
				IReadOnlyList<TicketPile> piles = Room.Piles;
				for (int i = 0; i < piles.Count; i++)
				{
					TicketPile pile = piles[i];
					if (pile != HiddenTickets && pile.HiddenCardCount > 0)
					{
						return pile;
					}
				}
				return HiddenTickets;
			}
		}

		private float StepHeight => height / (float)stepCount; // [recovered]

		private float FloorInCone => floorHeight - transform.position.y; // [recovered]

		// [recovered]
		private TicketRoom Room
		{
			get
			{
				if ((bool)room)
				{
					return room;
				}
				return room = GetComponentInParent<TicketRoom>();
			}
		}

		// [recovered]
		private CodeTicketDealer CodeTicketDealer
		{
			get
			{
				if ((bool)codeTicketDealer)
				{
					return codeTicketDealer;
				}
				return codeTicketDealer = GetComponentInParent<CodeTicketDealer>();
			}
		}

		public event Action OnSunk;

		[Inject]
		// [recovered]
		private void Construct(IConfigsProvider configsProvider)
		{
			config = configsProvider.GetConfig<TicketPileCoreConfig>();
		}

		// [recovered]
		private void Awake()
		{
			floorHeight = transform.position.y;
			carriedModels = new TransformAccessArray(CarriedCapacity, -1);
			carriedModelRests = new NativeList<Vector3>(CarriedCapacity, Allocator.Persistent);
			carriedModelDrops = new NativeList<Vector3>(CarriedCapacity, Allocator.Persistent);
		}

		// [recovered]
		private void Start()
		{
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				pile.OnCardTaken += CountTakenCard;
				pile.OnCardWoken += Forget;
				pile.OnCardReturnedToCone += Forget;
				pile.OnCardFrozen += LookAtFrozenCard;
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			if (watching != null)
			{
				watching.Cancel();
				watching.Dispose();
				watching = null;
			}
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				pile.OnCardTaken -= CountTakenCard;
				pile.OnCardWoken -= Forget;
				pile.OnCardReturnedToCone -= Forget;
				pile.OnCardFrozen -= LookAtFrozenCard;
			}
			if (carriedModels.isCreated)
			{
				carriedModels.Dispose();
			}
			if (carriedModelRests.IsCreated)
			{
				carriedModelRests.Dispose();
			}
			if (carriedModelDrops.IsCreated)
			{
				carriedModelDrops.Dispose();
			}
		}

		// [recovered] marks which poured cards lie on the cone (gripping ones always; loose ones that rest
		// on the cone or on cards already on it), then cards poured beside it, then counts the steps.
		public void FindCardsOnCone()
		{
			HideTicketsNotPoured();
			FindCardsKeptInside();
			lyingOnCone.Clear();
			List<PileTicket> loose = new List<PileTicket>();
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				if (pile == HiddenTickets)
				{
					continue;
				}
				bool[] onCone = new bool[pile.CardCount];
				bool[] inside = startingInside[pile];
				lyingOnCone[pile] = onCone;
				for (int j = 0; j < onCone.Length; j++)
				{
					if (inside[j])
					{
						continue;
					}
					onCone[j] = pile.WasPouredGripping(j);
					if (!onCone[j])
					{
						PileTicket card = pile.GetCard(j);
						if (card != null)
						{
							loose.Add(card);
						}
					}
				}
			}
			FindCardsRestingOnCone(loose, IsOnConeAsPoured, card => lyingOnCone[card.Pile][card.Index] = true);
			FindCardsPouredBesideCone();
			CountCardsAboveSteps();
		}

		// [recovered]
		private void HideTicketsNotPoured()
		{
			HiddenTickets = null;
			int poured = 0;
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				if (pile.HoldsHiddenCards)
				{
					HiddenTickets = pile;
				}
				else
				{
					poured += pile.PouredCardCount;
				}
			}
			if (HiddenTickets != null)
			{
				// [recovered:inferred] operand order lost: hidden = TicketCount - poured + code tickets
				int hidden = CodeTicketDealer.CodeTicketCount + (config.TicketCount - poured);
				if (hidden < 0)
				{
					Debug.LogError($"The piles were poured with {poured} cards, more than the {config.TicketCount} tickets the room should hold in all.", this);
				}
				HiddenTickets.HoldHiddenCards(hidden);
			}
		}

		// [recovered]
		private void FindCardsKeptInside()
		{
			startingInside.Clear();
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				if (pile != HiddenTickets)
				{
					startingInside[pile] = new bool[pile.CardCount];
				}
			}
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				if (pile == HiddenTickets)
				{
					continue;
				}
				if (pile.JoinedLate)
				{
					KeepGrippingCardsInside(pile);
				}
				else if (pile.TryGetComponent<TicketPileCoreCover>(out var cover))
				{
					KeepCardsPutAwayInside(cover);
				}
			}
		}

		// [recovered]
		private void KeepGrippingCardsInside(TicketPile pile)
		{
			bool[] inside = startingInside[pile];
			for (int i = 0; i < inside.Length; i++)
			{
				inside[i] = pile.WasPouredGripping(i);
			}
		}

		// [recovered]
		private void KeepCardsPutAwayInside(TicketPileCoreCover cover)
		{
			IReadOnlyList<TicketPileCoreCover.PutAwayCards> cardsPutAway = cover.CardsPutAway;
			for (int i = 0; i < cardsPutAway.Count; i++)
			{
				TicketPileCoreCover.PutAwayCards putAway = cardsPutAway[i];
				if (!TryFindPile(putAway.PileId, out var pile) || !startingInside.TryGetValue(pile, out var inside))
				{
					continue;
				}
				if (pile.PourFingerprint != putAway.PourFingerprint)
				{
					Debug.LogError(pile.name + " was poured anew since " + cover.name + " was laid over it, so the cover no longer fits it: lay the cover again.", cover);
					continue;
				}
				int[] cardIndices = putAway.CardIndices;
				for (int j = 0; j < cardIndices.Length; j++)
				{
					inside[cardIndices[j]] = true;
				}
			}
		}

		// [recovered]
		private bool TryFindPile(int pileId, out TicketPile pile)
		{
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				if (piles[i].Id == pileId)
				{
					pile = piles[i];
					return true;
				}
			}
			pile = null;
			return false;
		}

		// [recovered]
		private void FindCardsPouredBesideCone()
		{
			foreach (KeyValuePair<TicketPile, bool[]> pair in lyingOnCone)
			{
				TicketPile pile = pair.Key;
				bool[] onCone = pair.Value;
				bool[] inside = startingInside[pile];
				for (int i = 0; i < onCone.Length; i++)
				{
					PileTicket card = pile.GetCard(i);
					if (!inside[i] && !onCone[i] && card != null && LiesWithin(card.Centre, LooseReach))
					{
						onCone[i] = true;
					}
				}
			}
		}

		// [recovered] cardsAboveStep[s] = cards at or above step s (cards inside and hidden ones spread
		// over the steps by height, rounded).
		private void CountCardsAboveSteps()
		{
			int[] perStep = new int[stepCount];
			int insideCount = HiddenTickets != null ? HiddenTickets.HiddenCardCount : 0;
			foreach (KeyValuePair<TicketPile, bool[]> pair in lyingOnCone)
			{
				TicketPile pile = pair.Key;
				bool[] onCone = pair.Value;
				bool[] inside = startingInside[pile];
				for (int i = 0; i < onCone.Length; i++)
				{
					PileTicket card = pile.GetCard(i);
					if (card == null)
					{
						continue;
					}
					if (inside[i])
					{
						insideCount++;
					}
					else if (onCone[i])
					{
						Vector3 local = transform.InverseTransformPoint(card.Centre);
						int step = Mathf.Clamp(Mathf.FloorToInt(local.y / StepHeight), 0, stepCount - 1);
						perStep[step]++;
					}
				}
			}
			cardsAboveStep = new int[stepCount + 1];
			for (int s = stepCount - 1; s >= 0; s--)
			{
				cardsAboveStep[s] = cardsAboveStep[s + 1] + perStep[s];
			}
			for (int s = 0; s < stepCount; s++)
			{
				float share = 1f - (float)s / (float)stepCount;
				cardsAboveStep[s] += (int)Math.Round(share * insideCount);
			}
			cardsLeft = cardsAboveStep[0];
		}

		// [recovered]
		internal void FindCardsRestingOnCone(List<PileTicket> loose, Predicate<PileTicket> isOnCone, Action<PileTicket> markOnCone)
		{
			loose.Sort((card, other) => card.Centre.y.CompareTo(other.Centre.y));
			for (int pass = 0; pass < OnConePasses; pass++)
			{
				int kept = 0;
				for (int i = 0; i < loose.Count; i++)
				{
					PileTicket card = loose[i];
					if (!RestsOnCone(card, isOnCone))
					{
						loose[kept++] = card;
					}
					else
					{
						markOnCone(card);
					}
				}
				int found = loose.Count - kept;
				loose.RemoveRange(kept, found);
				if (found == 0)
				{
					break;
				}
			}
		}

		// [recovered] (half extent y lost: card's half thickness used) box cast just below the card.
		private bool RestsOnCone(PileTicket card, Predicate<PileTicket> isOnCone)
		{
			BoxCollider box = card.Collider;
			Vector3 size = Vector3.Scale(box.size, box.transform.lossyScale);
			Vector3 halfExtents = new Vector3(size.x * 0.5f - SupportInset, size.y * 0.5f, size.z * 0.5f - SupportInset);
			int layerMask = (1 << card.gameObject.layer) | (1 << gameObject.layer);
			int count = Physics.BoxCastNonAlloc(card.Centre, halfExtents, Vector3.down, SupportHits, box.transform.rotation, SupportReach, layerMask, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < count; i++)
			{
				Collider hit = SupportHits[i].collider;
				if (hit == ConeCollider)
				{
					return true;
				}
				if (hit.TryGetComponent<PileTicket>(out var other) && other != card && isOnCone(other))
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		private bool IsOnConeAsPoured(PileTicket card)
		{
			return IsOnConeAsPoured(card.Pile, card.Index);
		}

		// [recovered]
		private bool IsOnConeAsPoured(TicketPile pile, int cardIndex)
		{
			if (!lyingOnCone.TryGetValue(pile, out var onCone))
			{
				return false;
			}
			return onCone[cardIndex];
		}

		// [recovered]
		private bool IsCarried(PileTicket card)
		{
			return carriedSlots.ContainsKey(card);
		}

		// [recovered]
		public void RestoreSunkDepth(float depth, int steps)
		{
			float sunk = depth > 0f ? depth : StepHeight * (float)steps;
			sunk = Mathf.Clamp(sunk, 0f, height);
			if (!(0f < sunk))
			{
				return;
			}
			Vector3 drop = Vector3.down * sunk;
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				for (int j = 0; j < pile.PouredCardCount; j++)
				{
					PileTicket card = pile.GetCard(j);
					if (card != null && Rides(pile, j))
					{
						card.transform.position += drop;
					}
				}
			}
			transform.position += drop;
			SunkDepth = sunk;
		}

		// [recovered]
		public void ReturnCardsToCone()
		{
			cardsLeft = Room.TicketsInPiles;
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				for (int j = 0; j < pile.PlacedCardCount; j++)
				{
					PileTicket card = pile.GetCard(j);
					if (card != null && !card.IsAwake && (IsAllUnderFloor(card) || StartsInside(pile, j)))
					{
						pile.ReturnToCone(card);
					}
				}
			}
			FindCarriedCards();
			WatchIfOwed();
		}

		// [recovered]
		private bool StartsInside(TicketPile pile, int cardIndex)
		{
			if (startingInside.TryGetValue(pile, out var inside) && cardIndex < inside.Length && inside[cardIndex])
			{
				return !pile.HasMoved(cardIndex);
			}
			return false;
		}

		// [recovered]
		private void FindCarriedCards()
		{
			List<PileTicket> loose = new List<PileTicket>();
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				for (int j = 0; j < pile.PlacedCardCount; j++)
				{
					PileTicket card = pile.GetCard(j);
					if (card == null || card.IsAwake || IsCarried(card))
					{
						continue;
					}
					if (Rides(pile, j))
					{
						Carry(card);
					}
					else if (LiesWithin(card.Centre, LooseReach))
					{
						loose.Add(card);
					}
				}
			}
			loose.Sort((card, other) => card.Centre.y.CompareTo(other.Centre.y));
			for (int i = 0; i < loose.Count; i++)
			{
				LookAt(loose[i]);
			}
		}

		// [recovered]
		private void CountTakenCard(PileTicket card, Ticket ticket)
		{
			cardsLeft--;
			Forget(card);
			WatchIfOwed();
		}

		// [recovered]
		private void Forget(PileTicket card)
		{
			if (!IsSinking)
			{
				leaning.Remove(card);
				StopCarrying(card);
			}
			else
			{
				changedWhileSinking.Add(card);
			}
		}

		// [recovered] (the not-sinking branch's jump target was lost: LookAt)
		private void LookAtFrozenCard(PileTicket card)
		{
			if (!IsSinking)
			{
				LookAt(card);
			}
			else
			{
				changedWhileSinking.Add(card);
			}
		}

		// [recovered] decides for a still card and the cards lying on it whether it rides the cone.
		private void LookAt(PileTicket card)
		{
			cardsToLookAt.Push(card);
			while (cardsToLookAt.Count > 0)
			{
				PileTicket next = cardsToLookAt.Pop();
				if (next == null || !next.gameObject.activeInHierarchy || next.IsAwake || IsCarried(next))
				{
					continue;
				}
				leaning.Remove(next);
				if (IsAllUnderFloor(next))
				{
					next.Pile.ReturnToCone(next);
					continue;
				}
				Vector3 centre = next.Centre;
				if (!LiesWithin(centre, LooseReach))
				{
					continue;
				}
				if (!(-GoingUnderDepth > LowestCornerHeight(next)))
				{
					if (!RestsOnCone(next, IsCarried))
					{
						continue;
					}
					// [recovered:inferred] the compared height was lost; the card centre above the floor
					if (!(centre.y - floorHeight > LooseRestingHeight))
					{
						leaning.Add(next);
						continue;
					}
				}
				Carry(next);
			}
		}

		// [recovered]
		private void Carry(PileTicket card)
		{
			carriedSlots[card] = carried.Count;
			carried.Add(card);
			carriedTops.Add(card.Centre.y + HalfHeight(card.Collider, card.transform.rotation) - transform.position.y);
			if (carriedModels.length == carriedModels.capacity)
			{
				carriedModels.capacity = carriedModels.capacity + carriedModels.capacity;
			}
			carriedModels.Add(card.Model);
			carriedModelRests.Add(card.Model.localPosition);
			carriedModelDrops.Add(card.Model.parent.InverseTransformVector(Vector3.down));
			if (!Rides(card.Pile, card.Index))
			{
				QueueCardsLyingOn(card);
			}
		}

		// [recovered] (box extents partly lost: card box grown by SupportReach in thickness)
		private void QueueCardsLyingOn(PileTicket card)
		{
			BoxCollider box = card.Collider;
			Vector3 size = Vector3.Scale(box.size, box.transform.lossyScale);
			Vector3 centre = card.Centre;
			Vector3 halfExtents = new Vector3(size.x * 0.5f, size.y * 0.5f + SupportReach, size.z * 0.5f);
			int count = Physics.OverlapBoxNonAlloc(centre, halfExtents, CardsAround, box.transform.rotation, 1 << card.gameObject.layer, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < count; i++)
			{
				if (CardsAround[i].TryGetComponent<PileTicket>(out var other) && other != card && !other.IsAwake && !IsCarried(other) && other.Centre.y > centre.y)
				{
					cardsToLookAt.Push(other);
				}
			}
		}

		// [recovered]
		private void StopCarrying(PileTicket card)
		{
			if (!carriedSlots.Remove(card, out var slot))
			{
				return;
			}
			int last = carried.Count - 1;
			if (slot != last)
			{
				PileTicket moved = carried[last];
				carried[slot] = moved;
				carriedTops[slot] = carriedTops[last];
				carriedSlots[moved] = slot;
			}
			carried.RemoveAt(last);
			carriedTops.RemoveAt(last);
			carriedModels.RemoveAtSwapBack(slot);
			carriedModelRests.RemoveAtSwapBack(slot);
			carriedModelDrops.RemoveAtSwapBack(slot);
		}

		// [recovered]
		private void WatchIfOwed()
		{
			if (watching == null && SinkOwed() > 0f)
			{
				StartWatching();
			}
		}

		// [recovered] at least one sink step owed, or anything once no cards are left.
		private float SinkOwed()
		{
			float owed = TargetDepth() - SunkDepth;
			if (owed < config.SinkStep && (cardsLeft > 0 || !(owed > 0f)))
			{
				owed = 0f;
			}
			return owed;
		}

		// [recovered] (step/fraction combination partly lost) depth by how many cards have left the cone.
		private float TargetDepth()
		{
			if (cardsAboveStep == null || cardsLeft >= cardsAboveStep[0])
			{
				return 0f;
			}
			if (cardsLeft <= 0)
			{
				return TopHeight;
			}
			int step = 0;
			while (step < stepCount - 1 && !(cardsLeft > cardsAboveStep[step + 1]))
			{
				step++;
			}
			float fraction = cardsAboveStep[step] > cardsAboveStep[step + 1]
				? (float)(cardsAboveStep[step] - cardsLeft) / (float)(cardsAboveStep[step] - cardsAboveStep[step + 1])
				: 1f;
			return Mathf.Min(((float)step + fraction) * StepHeight, TopHeight - StepHeight);
		}

		// [recovered]
		private void StartWatching()
		{
			watching = new CancellationTokenSource();
			Watch(watching.Token).Forget();
		}

		// [recovered]
		private void StopWatching()
		{
			if (watching != null)
			{
				watching.Cancel();
				watching.Dispose();
				watching = null;
			}
		}

		// [recovered:inferred] loop shape from the state machine; the sink distance choice is partly lost
		private async UniTaskVoid Watch(CancellationToken cancellationToken)
		{
			while (true)
			{
				if (!(SinkOwed() > 0f))
				{
					StopWatching();
					return;
				}
				await WaitForFallsToEnd(cancellationToken);
				if (cancellationToken.IsCancellationRequested)
				{
					return;
				}
				float owed = SinkOwed();
				if (owed > 0f)
				{
					await Sink(owed, cancellationToken);
				}
				if (cancellationToken.IsCancellationRequested)
				{
					return;
				}
			}
		}

		// [recovered]
		private async UniTask WaitForFallsToEnd(CancellationToken cancellationToken)
		{
			await UniTask.WhenAny(
				UniTask.WaitUntil(IsRoomStill, PlayerLoopTiming.Update, cancellationToken),
				UniTask.Delay(TimeSpan.FromSeconds(config.MaxWaitForFalls), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken));
		}

		// [recovered] models (and lining) slide down visually, then the core and the carried cards move for real.
		private async UniTask Sink(float distance, CancellationToken cancellationToken)
		{
			IsSinking = true;
			try
			{
				await DOVirtual.Float(0f, distance, config.SinkDuration, MoveModels)
					.SetEase(config.SinkEase)
					.SetLink(gameObject)
					.AsyncWaitForCompletion();
				if (cancellationToken.IsCancellationRequested)
				{
					return;
				}
				Vector3 drop = Vector3.down * distance;
				transform.position += drop;
				if ((bool)lining)
				{
					lining.Lower(0f);
				}
				SunkDepth += distance;
				OnSunk?.Invoke();
				await LandCarriedCards(drop, cancellationToken);
			}
			finally
			{
				IsSinking = false;
			}
			if (!cancellationToken.IsCancellationRequested)
			{
				LookAgainAtCardsChangedWhileSinking();
				ReturnCardsGoneUnder();
				SettleLeaningCards();
			}
		}

		// [recovered]
		private void MoveModels(float shift)
		{
			SlideModelsJob job = new SlideModelsJob
			{
				Rests = carriedModelRests.AsArray(),
				Drops = carriedModelDrops.AsArray(),
				Shift = shift
			};
			job.Schedule(carriedModels).Complete();
			if ((bool)lining)
			{
				lining.Lower(shift);
			}
		}

		// [recovered] lands the carried cards in batches, ~2 ms per frame.
		private async UniTask LandCarriedCards(Vector3 drop, CancellationToken cancellationToken)
		{
			int landed = 0;
			while (landed < carried.Count)
			{
				double start = Time.realtimeSinceStartupAsDouble;
				do
				{
					int end = Mathf.Min(landed + LandingBatch, carried.Count);
					LandCarriedCards(landed, end, drop);
					landed = end;
					Physics.SyncTransforms();
				}
				while (landed < carried.Count && (Time.realtimeSinceStartupAsDouble - start) * 1000.0 < LandingMillisecondsPerFrame);
				if (landed >= carried.Count)
				{
					break;
				}
				await UniTask.NextFrame(cancellationToken);
				if (cancellationToken.IsCancellationRequested)
				{
					break;
				}
			}
		}

		// [recovered]
		private void LandCarriedCards(int first, int end, Vector3 drop)
		{
			foreach (List<PileTicket> list in shiftedByPile.Values)
			{
				list.Clear();
			}
			for (int i = first; i < end; i++)
			{
				PileTicket card = carried[i];
				if (card == null)
				{
					continue;
				}
				card.Model.localPosition = carriedModelRests[i];
				if (card.IsAwake || !card.gameObject.activeInHierarchy)
				{
					continue;
				}
				card.transform.position += drop;
				if (!shiftedByPile.TryGetValue(card.Pile, out var shifted))
				{
					shifted = new List<PileTicket>();
					shiftedByPile[card.Pile] = shifted;
				}
				shifted.Add(card);
			}
			foreach (KeyValuePair<TicketPile, List<PileTicket>> pair in shiftedByPile)
			{
				if (pair.Value.Count > 0)
				{
					pair.Key.ReportShifted(pair.Value, drop);
				}
			}
		}

		// [recovered]
		private void LookAgainAtCardsChangedWhileSinking()
		{
			foreach (PileTicket card in changedWhileSinking)
			{
				leaning.Remove(card);
				StopCarrying(card);
			}
			foreach (PileTicket card in changedWhileSinking)
			{
				if (card != null)
				{
					LookAt(card);
				}
			}
			changedWhileSinking.Clear();
		}

		// [recovered]
		private void ReturnCardsGoneUnder()
		{
			goneUnder.Clear();
			float underDepth = SunkDepth - UnderFloorMargin;
			for (int i = 0; i < carried.Count; i++)
			{
				if (underDepth > carriedTops[i])
				{
					goneUnder.Add(carried[i]);
				}
			}
			for (int i = 0; i < goneUnder.Count; i++)
			{
				PileTicket card = goneUnder[i];
				if (card != null && card.gameObject.activeInHierarchy && !card.IsAwake)
				{
					card.Pile.ReturnToCone(card);
				}
			}
		}

		// [recovered]
		private void SettleLeaningCards()
		{
			if (leaning.Count == 0)
			{
				return;
			}
			settling.Clear();
			settling.AddRange(leaning);
			TicketPileCascade cascade = new TicketPileCascade(null, settling.Count + settling.Count);
			for (int i = 0; i < settling.Count; i++)
			{
				PileTicket card = settling[i];
				if (card != null && card.gameObject.activeInHierarchy)
				{
					card.Wake(cascade);
				}
			}
		}

		// [recovered]
		private bool IsRoomStill()
		{
			IReadOnlyList<TicketPile> piles = Room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				if (piles[i].MovingCardCount > 0)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered]
		private bool Rides(TicketPile pile, int cardIndex)
		{
			if (lyingOnCone.TryGetValue(pile, out var onCone) && cardIndex < onCone.Length && onCone[cardIndex])
			{
				return !pile.HasMoved(cardIndex);
			}
			return false;
		}

		// [recovered] (final comparison lost: horizontal distance under the cone radius plus the margin)
		private bool LiesWithin(Vector3 point, float distanceOutside)
		{
			Vector3 local = transform.InverseTransformPoint(point);
			float distance = (float)Math.Sqrt(local.z * local.z + local.x * local.x);
			return distance < RadiusAt(local.y) + distanceOutside;
		}

		// [recovered]
		internal bool LiesBesideCone(PileTicket card)
		{
			return LiesWithin(card.Centre, LooseReach);
		}

		// [recovered]
		private float RadiusAt(float coneHeight)
		{
			return Mathf.Clamp01(1f - coneHeight / height) * footRadius;
		}

		// [recovered]
		private float LowestCornerHeight(PileTicket card)
		{
			return card.Centre.y - HalfHeight(card.Collider, card.transform.rotation) - floorHeight;
		}

		// [recovered]
		private bool IsAllUnderFloor(PileTicket card)
		{
			return card.Centre.y + HalfHeight(card.Collider, card.transform.rotation) < floorHeight - UnderFloorMargin;
		}

		// [recovered] world-vertical half extent of the (unscaled) box at this rotation.
		private static float HalfHeight(BoxCollider box, Quaternion rotation)
		{
			Vector3 size = box.size;
			float right = Mathf.Abs((rotation * Vector3.right).y);
			float up = Mathf.Abs((rotation * Vector3.up).y);
			float forward = Mathf.Abs((rotation * Vector3.forward).y);
			return size.x * 0.5f * right + size.y * 0.5f * up + forward * (size.z * 0.5f);
		}

		// [recovered] nearest point on the cone's surface (slope, or round top above where they meet),
		// its outward normal and the signed distance out of the surface; false below the floor.
		internal bool TryFindFaceNear(Vector3 point, out Vector3 facePoint, out Vector3 outward, out float distanceOut)
		{
			Vector3 local = transform.InverseTransformPoint(point);
			float radius = (float)Math.Sqrt(local.z * local.z + local.x * local.x);
			Vector2 across = radius > 0.0001f ? new Vector2(local.x / radius, local.z / radius) : Vector2.right;
			float slopeLength = (float)Math.Sqrt(height * height + footRadius * footRadius);
			float along = ((radius - footRadius) * -footRadius + height * local.y) / (slopeLength * slopeLength);
			along = Mathf.Clamp01(along);
			float faceHeight = along * height;
			float faceRadius = (1f - along) * footRadius;
			Vector2 normal = new Vector2(height / slopeLength, footRadius / slopeLength);
			if (faceHeight > RoundTopMeetsSlope)
			{
				(Vector2 nearest, Vector2 topNormal) = NearestOnRoundTop(new Vector2(radius, local.y));
				faceRadius = nearest.x;
				faceHeight = nearest.y;
				normal = topNormal;
			}
			distanceOut = (radius - faceRadius) * normal.x + (local.y - faceHeight) * normal.y;
			facePoint = transform.TransformPoint(new Vector3(across.x * faceRadius, faceHeight, across.y * faceRadius));
			outward = transform.TransformDirection(new Vector3(across.x * normal.x, normal.y, across.y * normal.x)).normalized;
			return faceHeight >= FloorInCone;
		}

		// [recovered] (point in (radius, height) profile space) -> (nearest point, outward normal).
		private (Vector2, Vector2) NearestOnRoundTop(Vector2 point)
		{
			Vector2 centre = new Vector2(0f, RoundTopCentreHeight);
			Vector2 offset = point - centre;
			Vector2 normal = offset.sqrMagnitude > 1E-08f ? offset.normalized : Vector2.up;
			return (centre + normal * roundTopRadius, normal);
		}
	}
}
