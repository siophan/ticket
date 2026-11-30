using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.LuckyGlints;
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
		private int maxWakesPerTake;

		[SerializeField]
		private int grippingCardCount;

		[SerializeField]
		private PileTicket[] hiddenCardVariants;

		private readonly HashSet<int> takenCards;

		private readonly HashSet<int> movedCards;

		private readonly HashSet<int> movingCards;

		private readonly List<int> placesBackInCone;

		private readonly HashSet<int> cardsInCone;

		private readonly List<int> cardsInConeInOrder;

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

		[CompilerGenerated]
		private Action<PileTicket> m_OnCardWoken;

		[CompilerGenerated]
		private Action<PileTicket> m_OnCardFrozen;

		[CompilerGenerated]
		private Action<PileTicket, Ticket> m_OnCardTaken;

		[CompilerGenerated]
		private Action<IReadOnlyList<PileTicket>, Vector3> m_OnCardsShifted;

		[CompilerGenerated]
		private Action<PileTicket> m_OnCardMade;

		[CompilerGenerated]
		private Action<PileTicket> m_OnCardReturnedToCone;

		[field: SerializeField]
		[field: UniqueId]
		public int Id { get; private set; }

		internal Transform CardsRoot => null;

		internal int PourFingerprint => 0;

		public int CardCount => 0;

		public int PouredCardCount => 0;

		public int PlacedCardCount => 0;

		public int HiddenCardCount => 0;

		public bool HoldsHiddenCards => false;

		public PileTicket NextHiddenCard => null;

		public Vector3 NextHiddenCardScale => default;

		public int TakenCardCount => 0;

		public bool JoinedLate { get; private set; }

		public int MovingCardCount => 0;

		public TicketRoom Room => null;

		private CodeTicketDealer CodeTicketDealer => null;

		private LuckyGlint LuckyGlint => null;

		private TicketTierId LadyLuckLowestTier => TicketTierId.Common;

		private int NextHiddenPlace => 0;

		public event Action<PileTicket> OnCardWoken
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<PileTicket> OnCardFrozen
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<PileTicket, Ticket> OnCardTaken
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<IReadOnlyList<PileTicket>, Vector3> OnCardsShifted
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<PileTicket> OnCardMade
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<PileTicket> OnCardReturnedToCone
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUpgradesService upgradesService)
		{
		}

		private void Awake()
		{
		}

		public Ticket TakeTicket(PileTicket card, Collider taker, TicketTierId lowestTier = TicketTierId.Common)
		{
			return null;
		}

		public Ticket TakeTicketOfTier(PileTicket card, Collider taker, TicketTierId tier)
		{
			return null;
		}

		public Ticket ClearCard(PileTicket card, Collider taker)
		{
			return null;
		}

		private Ticket MakeTicket(PileTicket card, TicketTierId tier)
		{
			return null;
		}

		private TicketTierId DealTier(PileTicket card, TicketTierId lowestTier)
		{
			return TicketTierId.Common;
		}

		private float GetHeightLuck(PileTicket card)
		{
			return 0f;
		}

		private static TicketTierId Highest(TicketTierId tier, TicketTierId other)
		{
			return TicketTierId.Common;
		}

		public Ticket GetTicketPrefab(int cardIndex)
		{
			return null;
		}

		public void HoldHiddenCards(int count)
		{
		}

		public PileTicket MakeHiddenCard(Vector3 position, Quaternion rotation)
		{
			return null;
		}

		private PileTicket TakeOutOfCone(Vector3 position, Quaternion rotation)
		{
			return null;
		}

		private PileTicket MakeNextHiddenCard(Vector3 position, Quaternion rotation)
		{
			return null;
		}

		internal void ReturnToCone(PileTicket card)
		{
		}

		private void ForgetInCone(int cardIndex)
		{
		}

		private PileTicket PlaceHiddenCard(int index)
		{
			return null;
		}

		private PileTicket HiddenCardVariant(int cardIndex)
		{
			return null;
		}

		public PileTicket GetCard(int cardIndex)
		{
			return null;
		}

		public bool HasMoved(int cardIndex)
		{
			return false;
		}

		public bool WasPouredGripping(int cardIndex)
		{
			return false;
		}

		internal void JoinLate()
		{
		}

		internal void RememberMoved(PileTicket card)
		{
		}

		internal void ReportFrozen(PileTicket card)
		{
		}

		internal void ReportShifted(IReadOnlyList<PileTicket> shiftedCards, Vector3 shift)
		{
		}

		public TicketPileData CaptureSaveData()
		{
			return null;
		}

		public void RestoreSaveData(TicketPileData data)
		{
		}

		public void WakeCardsFallingIn(TicketPileData data)
		{
		}

		public int ReturnBuriedMadeCards()
		{
			return 0;
		}

		public void WakePouredCardsLeftHanging()
		{
		}

		private void Unmake(PileTicket card)
		{
		}

		private void FindPlacesBackInCone()
		{
		}

		private void IndexCards()
		{
		}

		internal static int FindPourFingerprint(PileTicket[] pouredCards)
		{
			return 0;
		}

		private void TakeAwayCard(int index)
		{
		}

		private bool IsPlaceInPile(int index)
		{
			return false;
		}

		private byte[] PackMovedCardPoses(List<int> fallingCards)
		{
			return null;
		}

		private void RestoreMovedCardPoses(byte[] movedCardPoses)
		{
		}

		private void WakeFallingCards(List<int> fallingCards)
		{
		}
	}
}
