using System;
using System.Collections.Generic;
using System.IO;
using GameScripts.Core.Common;
using GameScripts.LuckyGlints;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using GameScripts.Utilities.UniqueIdsProvider;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.TicketPiles
{
	public class TicketPile : MonoBehaviour, IInjectable
	{
		private const float BuriedDepth = 0.005f;

		[SerializeField]
		private Transform cardsRoot;

		[SerializeField]
		private int maxWakesPerTake = 60; // [recovered]

		[SerializeField]
		private int grippingCardCount;

		[SerializeField]
		private PileTicket[] hiddenCardVariants;

		private readonly HashSet<int> takenCards = new HashSet<int>(); // [recovered]

		private readonly HashSet<int> movedCards = new HashSet<int>();

		private readonly HashSet<int> movingCards = new HashSet<int>();

		private readonly List<int> placesBackInCone = new List<int>();

		private readonly HashSet<int> cardsInCone = new HashSet<int>();

		private readonly List<int> cardsInConeInOrder = new List<int>();

		private TicketTiersConfig tiersConfig;

		private BeginnersLuckConfig beginnersLuckConfig;

		private LadyLuckConfig ladyLuckConfig;

		private HeightLuckConfig heightLuckConfig;

		private IUpgradesService upgradesService;

		private PileTicket[] cards;

		private Ticket[] cardTicketPrefabs;

		private int pouredCardCount;

		private int madeCardCount;

		private int pourFingerprint;

		private TicketRoom room;

		private CodeTicketDealer codeTicketDealer;

		private LuckyGlint luckyGlint;

		[field: SerializeField]
		[field: UniqueId]
		public int Id { get; private set; }

		internal Transform CardsRoot => cardsRoot; // [recovered]

		internal int PourFingerprint => pourFingerprint; // [recovered]

		// [recovered]
		public int CardCount => cards != null ? cards.Length : cardsRoot.childCount;

		// [recovered]
		public int PouredCardCount => cards != null ? pouredCardCount : cardsRoot.childCount;

		// [recovered]
		public int PlacedCardCount => PouredCardCount + madeCardCount;

		// [recovered]
		public int HiddenCardCount => CardCount - PouredCardCount - madeCardCount + placesBackInCone.Count + cardsInCone.Count;

		// [recovered]
		public bool HoldsHiddenCards => hiddenCardVariants != null && hiddenCardVariants.Length > 0;

		// [recovered]
		public PileTicket NextHiddenCard
		{
			get
			{
				if (cardsInConeInOrder.Count > 0)
				{
					return cards[cardsInConeInOrder[cardsInConeInOrder.Count - 1]];
				}
				return HiddenCardVariant(NextHiddenPlace);
			}
		}

		// [recovered] (the y component is lost in Cpp2IL; written as the full scale)
		public Vector3 NextHiddenCardScale
		{
			get
			{
				if (cardsInConeInOrder.Count > 0)
				{
					return NextHiddenCard.transform.lossyScale;
				}
				return Vector3.Scale(NextHiddenCard.transform.localScale, cardsRoot.lossyScale);
			}
		}

		public int TakenCardCount => takenCards.Count; // [recovered]

		public bool JoinedLate { get; private set; }

		public int MovingCardCount => movingCards.Count; // [recovered]

		// [recovered]
		public TicketRoom Room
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

		// [recovered]
		private LuckyGlint LuckyGlint
		{
			get
			{
				if ((bool)luckyGlint)
				{
					return luckyGlint;
				}
				return luckyGlint = GetComponentInParent<LuckyGlint>();
			}
		}

		// [recovered:inferred] interface call @180001E50 read as GetLevel(UpgradeId.LadyLuck)
		private TicketTierId LadyLuckLowestTier => upgradesService.GetLevel(UpgradeId.LadyLuck) > 0 ? ladyLuckConfig.LowestTier : TicketTierId.Common;

		// [recovered]
		private int NextHiddenPlace => placesBackInCone.Count > 0 ? placesBackInCone[placesBackInCone.Count - 1] : PlacedCardCount;

		public event Action<PileTicket> OnCardWoken;

		public event Action<PileTicket> OnCardFrozen;

		public event Action<PileTicket, Ticket> OnCardTaken;

		public event Action<IReadOnlyList<PileTicket>, Vector3> OnCardsShifted;

		public event Action<PileTicket> OnCardMade;

		public event Action<PileTicket> OnCardReturnedToCone;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUpgradesService upgradesService)
		{
			tiersConfig = configsProvider.GetConfig<TicketTiersConfig>();
			beginnersLuckConfig = configsProvider.GetConfig<BeginnersLuckConfig>();
			ladyLuckConfig = configsProvider.GetConfig<LadyLuckConfig>();
			heightLuckConfig = configsProvider.GetConfig<HeightLuckConfig>();
			this.upgradesService = upgradesService;
		}

		// [recovered]
		private void Awake()
		{
			IndexCards();
		}

		// [recovered]
		public Ticket TakeTicket(PileTicket card, Collider taker, TicketTierId lowestTier = TicketTierId.Common)
		{
			TicketTierId tier = DealTier(card, lowestTier);
			Ticket ticket = MakeTicket(card, tier);
			ForgetInCone(card.Index);
			takenCards.Add(card.Index);
			movingCards.Remove(card.Index);
			OnCardTaken?.Invoke(card, ticket);
			card.Remove(TicketPileCascade.OfTake(taker, maxWakesPerTake));
			CodeTicketDealer.DealCodeFragmentIfDue(ticket);
			return ticket;
		}

		// [recovered]
		public Ticket TakeTicketOfTier(PileTicket card, Collider taker, TicketTierId tier)
		{
			Ticket ticket = MakeTicket(card, tier);
			ForgetInCone(card.Index);
			takenCards.Add(card.Index);
			movingCards.Remove(card.Index);
			OnCardTaken?.Invoke(card, ticket);
			card.Remove(TicketPileCascade.OfTake(taker, maxWakesPerTake));
			CodeTicketDealer.DealCodeFragmentIfDue(ticket);
			return ticket;
		}

		// [recovered:inferred] delegate args lost; OnCardTaken gets a null ticket (no ticket exists yet at that point)
		public Ticket ClearCard(PileTicket card, Collider taker)
		{
			ForgetInCone(card.Index);
			takenCards.Add(card.Index);
			movingCards.Remove(card.Index);
			OnCardTaken?.Invoke(card, null);
			card.Remove(TicketPileCascade.OfTake(taker, maxWakesPerTake));
			if (!CodeTicketDealer.IsFragmentDue)
			{
				return null;
			}
			TicketTierId tier = DealTier(card, TicketTierId.Common);
			Ticket ticket = MakeTicket(card, tier);
			CodeTicketDealer.DealCodeFragmentIfDue(ticket);
			return ticket;
		}

		// [recovered]
		private Ticket MakeTicket(PileTicket card, TicketTierId tier)
		{
			Ticket ticket = AssetsProvider.Instantiate(card.TicketPrefab, transform.parent);
			ticket.PlaceAt(card.Model.position, card.Model.rotation);
			ticket.Initialize(tier, Id, card.Index);
			return ticket;
		}

		// [recovered:inferred] luck bonus call @1800155F0 read as GetValue(UpgradeId.Luck, 0f)
		private TicketTierId DealTier(PileTicket card, TicketTierId lowestTier)
		{
			if (Room.TakenCardCount < beginnersLuckConfig.TicketCount)
			{
				return beginnersLuckConfig.Tier;
			}
			TicketTierId lowest = Highest(Highest(LadyLuckLowestTier, LuckyGlint.GetLowestTier(card)), lowestTier);
			float luck = GetHeightLuck(card) + upgradesService.GetValue(UpgradeId.Luck, 0f);
			return tiersConfig.RollTier(luck, lowest);
		}

		// [recovered] (card.Centre == card.transform.TransformPoint(box.center), as the original inlines it)
		private float GetHeightLuck(PileTicket card)
		{
			float height = card.Centre.y - transform.position.y;
			HeightLuckConfig config = heightLuckConfig;
			float t = config.StartHeight == config.TopHeight
				? 0f
				: Mathf.Clamp01((height - config.StartHeight) / (config.TopHeight - config.StartHeight));
			return t * config.LuckAtTop;
		}

		// [recovered]
		private static TicketTierId Highest(TicketTierId tier, TicketTierId other)
		{
			return tier > other ? tier : other;
		}

		// [recovered]
		public Ticket GetTicketPrefab(int cardIndex)
		{
			if (cardIndex < pouredCardCount)
			{
				return cardTicketPrefabs[cardIndex];
			}
			return HiddenCardVariant(cardIndex).TicketPrefab;
		}

		// [recovered]
		public void HoldHiddenCards(int count)
		{
			if (hiddenCardVariants == null || hiddenCardVariants.Length <= 0)
			{
				Debug.LogError(name + " has no card prefabs to make hidden cards from.", this);
				return;
			}
			Array.Resize(ref cards, pouredCardCount + Mathf.Max(count, 0));
		}

		// [recovered]
		public PileTicket MakeHiddenCard(Vector3 position, Quaternion rotation)
		{
			PileTicket card = cardsInConeInOrder.Count > 0
				? TakeOutOfCone(position, rotation)
				: MakeNextHiddenCard(position, rotation);
			movedCards.Add(card.Index);
			OnCardMade?.Invoke(card);
			return card;
		}

		// [recovered]
		private PileTicket TakeOutOfCone(Vector3 position, Quaternion rotation)
		{
			int index = cardsInConeInOrder[cardsInConeInOrder.Count - 1];
			cardsInConeInOrder.RemoveAt(cardsInConeInOrder.Count - 1);
			cardsInCone.Remove(index);
			cards[index].transform.SetPositionAndRotation(position, rotation);
			cards[index].gameObject.SetActive(true);
			return cards[index];
		}

		// [recovered]
		private PileTicket MakeNextHiddenCard(Vector3 position, Quaternion rotation)
		{
			int index = NextHiddenPlace;
			if (placesBackInCone.Count > 0)
			{
				placesBackInCone.RemoveAt(placesBackInCone.Count - 1);
			}
			PileTicket card = PlaceHiddenCard(index);
			card.transform.SetPositionAndRotation(position, rotation);
			return card;
		}

		// [recovered]
		internal void ReturnToCone(PileTicket card)
		{
			if (cardsInCone.Add(card.Index))
			{
				cardsInConeInOrder.Add(card.Index);
				movingCards.Remove(card.Index);
				card.gameObject.SetActive(false);
				OnCardReturnedToCone?.Invoke(card);
			}
		}

		// [recovered]
		private void ForgetInCone(int cardIndex)
		{
			if (cardsInCone.Remove(cardIndex))
			{
				cardsInConeInOrder.Remove(cardIndex);
			}
		}

		// [recovered]
		private PileTicket PlaceHiddenCard(int index)
		{
			PileTicket card = AssetsProvider.Instantiate(HiddenCardVariant(index), cardsRoot);
			card.Index = index;
			cards[index] = card;
			madeCardCount = Mathf.Max(madeCardCount, index - pouredCardCount + 1);
			return card;
		}

		// [recovered] (lowbias32 integer hash of the card index picks the variant)
		private PileTicket HiddenCardVariant(int cardIndex)
		{
			unchecked
			{
				uint hash = (uint)cardIndex;
				hash ^= hash >> 16;
				hash *= 0x7FEB352Du;
				hash ^= hash >> 15;
				hash *= 0x846CA68Bu;
				hash ^= hash >> 16;
				return hiddenCardVariants[hash % (uint)hiddenCardVariants.Length];
			}
		}

		// [recovered]
		public PileTicket GetCard(int cardIndex)
		{
			if (takenCards.Contains(cardIndex) || cardsInCone.Contains(cardIndex))
			{
				return null;
			}
			if (!cards[cardIndex])
			{
				return null;
			}
			return cards[cardIndex];
		}

		// [recovered]
		public bool HasMoved(int cardIndex)
		{
			return movedCards.Contains(cardIndex);
		}

		// [recovered]
		public bool WasPouredGripping(int cardIndex)
		{
			return cardIndex < grippingCardCount;
		}

		// [recovered]
		internal void JoinLate()
		{
			JoinedLate = true;
		}

		// [recovered]
		internal void RememberMoved(PileTicket card)
		{
			movedCards.Add(card.Index);
			movingCards.Add(card.Index);
			OnCardWoken?.Invoke(card);
		}

		// [recovered]
		internal void ReportFrozen(PileTicket card)
		{
			movingCards.Remove(card.Index);
			OnCardFrozen?.Invoke(card);
		}

		// [recovered]
		internal void ReportShifted(IReadOnlyList<PileTicket> shiftedCards, Vector3 shift)
		{
			OnCardsShifted?.Invoke(shiftedCards, shift);
		}

		// [recovered] (the ctor args after the taken list were lost; filled with the obvious values)
		public TicketPileData CaptureSaveData()
		{
			List<int> fallingCards = new List<int>();
			byte[] movedCardPoses = PackMovedCardPoses(fallingCards);
			return new TicketPileData(Id, pourFingerprint, new List<int>(takenCards), movedCardPoses, fallingCards, JoinedLate);
		}

		// [recovered] (TakeAwayCard and FindPlacesBackInCone are inlined in the original)
		public void RestoreSaveData(TicketPileData data)
		{
			if (data.PourFingerprint != pourFingerprint)
			{
				Debug.LogWarning(name + " has been poured anew since the save, so it starts full again.", this);
				return;
			}
			List<int> taken = data.TakenCards;
			for (int i = 0; i < taken.Count; i++)
			{
				TakeAwayCard(taken[i]);
			}
			RestoreMovedCardPoses(data.MovedCardPoses);
			FindPlacesBackInCone();
		}

		// [recovered] (WakeFallingCards is inlined in the original)
		public void WakeCardsFallingIn(TicketPileData data)
		{
			if (data.PourFingerprint != pourFingerprint)
			{
				return;
			}
			WakeFallingCards(data.FallingCards);
		}

		// [recovered]
		public int ReturnBuriedMadeCards()
		{
			int returned = 0;
			for (int i = PlacedCardCount - 1; i >= pouredCardCount; i--)
			{
				PileTicket card = GetCard(i);
				if (card != null && card.CutsIntoAnotherCard(BuriedDepth))
				{
					Unmake(card);
					returned++;
				}
			}
			if (returned <= 0)
			{
				return returned;
			}
			int unsupported;
			do
			{
				unsupported = 0;
				for (int i = pouredCardCount; i < PlacedCardCount; i++)
				{
					PileTicket card = GetCard(i);
					if (card != null && !card.IsAwake && !card.IsSupported())
					{
						Unmake(card);
						unsupported++;
					}
				}
				returned += unsupported;
			}
			while (unsupported > 0);
			return returned;
		}

		// [recovered:inferred] the enumerated HashSet is unresolved in Cpp2IL; movedCards is the only set that fits
		public void WakePouredCardsLeftHanging()
		{
			List<PileTicket> hanging = new List<PileTicket>();
			foreach (int index in movedCards)
			{
				PileTicket card = index < pouredCardCount ? GetCard(index) : null;
				if (card != null && !card.IsAwake && !card.IsSupported())
				{
					hanging.Add(card);
				}
			}
			TicketPileCascade cascade = new TicketPileCascade(null, maxWakesPerTake);
			for (int i = 0; i < hanging.Count; i++)
			{
				hanging[i].Wake(cascade);
			}
		}

		// [recovered]
		private void Unmake(PileTicket card)
		{
			cards[card.Index] = null;
			movedCards.Remove(card.Index);
			movingCards.Remove(card.Index);
			placesBackInCone.Add(card.Index);
			card.gameObject.SetActive(false);
			Destroy(card.gameObject);
		}

		// [recovered]
		private void FindPlacesBackInCone()
		{
			placesBackInCone.Clear();
			for (int i = PlacedCardCount - 1; i >= pouredCardCount; i--)
			{
				if (!takenCards.Contains(i) && cards[i] == null)
				{
					placesBackInCone.Add(i);
				}
			}
		}

		// [recovered:inferred] the per-card loop body is garbled; read as Index = i and the prefab copy
		private void IndexCards()
		{
			cards = cardsRoot.GetComponentsInChildren<PileTicket>(true);
			pouredCardCount = cards.Length;
			cardTicketPrefabs = new Ticket[cards.Length];
			for (int i = 0; i < cards.Length; i++)
			{
				cards[i].Index = i;
				cardTicketPrefabs[i] = cards[i].TicketPrefab;
			}
			pourFingerprint = FindPourFingerprint(cards);
		}

		// [recovered:inferred] rounding call @1804E3920 read as Mathf.RoundToInt
		internal static int FindPourFingerprint(PileTicket[] pouredCards)
		{
			unchecked
			{
				int hash = pouredCards.Length;
				for (int i = 0; i < pouredCards.Length; i++)
				{
					Vector3 localPosition = pouredCards[i].transform.localPosition;
					hash = hash * 31 + Mathf.RoundToInt(localPosition.x * 1000f);
					hash = hash * 31 + Mathf.RoundToInt(localPosition.y * 1000f);
					hash = hash * 31 + Mathf.RoundToInt(localPosition.z * 1000f);
				}
				return hash;
			}
		}

		// [recovered]
		private void TakeAwayCard(int index)
		{
			if (!IsPlaceInPile(index) || !takenCards.Add(index))
			{
				return;
			}
			if (index >= pouredCardCount)
			{
				madeCardCount = Mathf.Max(madeCardCount, index - pouredCardCount + 1);
			}
			if (cards[index] != null)
			{
				cards[index].gameObject.SetActive(false);
				Destroy(cards[index].gameObject);
			}
		}

		// [recovered]
		private bool IsPlaceInPile(int index)
		{
			if (index >= cards.Length)
			{
				Debug.LogWarning($"The save names card {index} of {name}, which holds only {cards.Length}.", this);
				return false;
			}
			return true;
		}

		// [recovered] record = int index + local position (3 floats) + local rotation (4 floats)
		private byte[] PackMovedCardPoses(List<int> fallingCards)
		{
			using MemoryStream stream = new MemoryStream();
			using BinaryWriter writer = new BinaryWriter(stream);
			foreach (int index in movedCards)
			{
				if (takenCards.Contains(index))
				{
					continue;
				}
				PileTicket card = cards[index];
				card.transform.GetLocalPositionAndRotation(out Vector3 position, out Quaternion rotation);
				writer.Write(index);
				writer.Write(position.x);
				writer.Write(position.y);
				writer.Write(position.z);
				writer.Write(rotation.x);
				writer.Write(rotation.y);
				writer.Write(rotation.z);
				writer.Write(rotation.w);
				if (card.IsAwake)
				{
					fallingCards.Add(index);
				}
			}
			writer.Flush();
			return stream.ToArray();
		}

		// [recovered]
		private void RestoreMovedCardPoses(byte[] movedCardPoses)
		{
			using BinaryReader reader = new BinaryReader(new MemoryStream(movedCardPoses));
			while (reader.BaseStream.Position < reader.BaseStream.Length)
			{
				int index = reader.ReadInt32();
				Vector3 position = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
				Quaternion rotation = new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
				if (takenCards.Contains(index) || !IsPlaceInPile(index))
				{
					continue;
				}
				PileTicket card = index < pouredCardCount ? cards[index] : PlaceHiddenCard(index);
				card.transform.SetLocalPositionAndRotation(position, rotation);
				movedCards.Add(index);
			}
		}

		// [recovered]
		private void WakeFallingCards(List<int> fallingCards)
		{
			if (fallingCards.Count == 0)
			{
				return;
			}
			TicketPileCascade cascade = new TicketPileCascade(null, maxWakesPerTake);
			for (int i = 0; i < fallingCards.Count; i++)
			{
				PileTicket card = fallingCards[i] < cards.Length ? GetCard(fallingCards[i]) : null;
				if (card != null)
				{
					card.Wake(cascade);
				}
			}
		}
	}
}
