using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Croupiers;
using GameScripts.Currency.Common;
using GameScripts.Levels;
using GameScripts.Players;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.TicketPiles;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.TicketRooms
{
	public class TicketRoom : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Level level;

		[SerializeField]
		private PlayerHands playerHands;

		[SerializeField]
		private Transform ticketScannersRoot;

		[SerializeField]
		private CodeStand codeStand;

		[SerializeField]
		private CroupierLobby croupierLobby;

		[SerializeField]
		private float fallenOutHeight;

		private readonly List<TicketPile> piles;

		private readonly Dictionary<int, TicketPile> pilesById;

		private readonly Dictionary<int, TicketScanner> ticketScannersById;

		private readonly List<Ticket> ticketsInHand;

		private readonly List<Ticket> carriedTickets;

		private readonly List<Collider> riderColliders;

		private readonly List<PileTicket> openCards;

		private readonly List<PileTicket> cardsAround;

		private TicketScanner[] ticketScanners;

		private TicketPileCore pileCore;

		private IPlayerProgressService playerProgressService;

		private ILevelsService levelsService;

		private PlayerProgress restoredProgress;

		[CompilerGenerated]
		private Action m_OnRestored;

		[CompilerGenerated]
		private Action m_OnPaidTicketCountChanged;

		public float FallenOutHeight => 0f;

		public IReadOnlyList<TicketPile> Piles => null;

		public IReadOnlyList<TicketScanner> TicketScanners => null;

		public PlayerHands PlayerHands => null;

		public CodeStand CodeStand => null;

		public IReadOnlyList<Collider> RiderColliders => null;

		public bool IsRestored { get; private set; }

		public int TotalTicketCount => 0;

		public int TicketsInPiles => 0;

		public int PaidTicketCount { get; private set; }

		public int TakenCardCount => 0;

		public event Action OnRestored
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

		public event Action OnPaidTicketCountChanged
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
		private void Construct(IPlayerProgressService playerProgressService, ILevelsService levelsService)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		private void FindPiles()
		{
		}

		private void FindTicketScanners()
		{
		}

		private void FindRiders()
		{
		}

		public bool TryFindTicketScannerHoldingFewerThan(int ticketCount, Vector3 point, out TicketScanner nearest)
		{
			nearest = null;
			return false;
		}

		private void CountPaidTicket(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
		{
		}

		private void CountPaidTickets(int count)
		{
		}

		private void RestoreFromSave()
		{
		}

		private void FindPilesThatJoinedLate(TicketRoomData room)
		{
		}

		private static bool TryFindSavedPile(TicketRoomData room, int pileId, out TicketPileData savedPile)
		{
			savedPile = null;
			return false;
		}

		private void WakeCardsFallingInSave(TicketRoomData room)
		{
		}

		private void Restore(TicketRoomData room)
		{
		}

		private void ReturnBuriedHiddenCards()
		{
		}

		private void RestoreCroupiers(List<CroupierData> croupiers)
		{
		}

		private void RestoreTicket(TicketData data)
		{
		}

		private void PutBack(Ticket ticket, TicketData data)
		{
		}

		private void WriteIntoProgress()
		{
		}

		private void SaveAsLevelUnloads(Level unloadingLevel)
		{
		}

		private void StopWritingIntoProgress()
		{
		}

		private TicketRoomData CaptureRoom()
		{
			return null;
		}

		private List<CroupierData> CaptureCroupiers(List<TicketData> tickets)
		{
			return null;
		}

		private void CaptureLooseTickets(List<TicketData> tickets)
		{
		}

		private static TicketData CaptureTicket(Ticket ticket, TicketPlace place, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), int ticketScannerId = 0, int codeStandSlot = 0, int croupierNumber = 0)
		{
			return null;
		}

		private void CheckEveryTicketIsAccountedFor(TicketRoomData room)
		{
		}

		private void DropInFrontTicketsFallenOutOfRoom()
		{
		}

		public void RemoveTicketsInHand()
		{
		}

		public void PayTicketsFromPiles(int count)
		{
		}

		public void PayTicketsAround(PileTicket card, int count, float reach)
		{
		}

		private bool TryClearCard(PileTicket card)
		{
			return false;
		}

		private bool TryPayCard(PileTicket card)
		{
			return false;
		}

		public void FillPlayerPocket()
		{
		}

		private void FindOpenCards(int count, List<PileTicket> cards)
		{
		}
	}
}
