using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Croupiers;
using GameScripts.Currency.Common;
using GameScripts.Levels;
using GameScripts.Players;
using GameScripts.Services.AssetsProvider;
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
		private float fallenOutHeight = -2f; // [recovered]

		private readonly List<TicketPile> piles = new List<TicketPile>();

		private readonly Dictionary<int, TicketPile> pilesById = new Dictionary<int, TicketPile>();

		private readonly Dictionary<int, TicketScanner> ticketScannersById = new Dictionary<int, TicketScanner>();

		private readonly List<Ticket> ticketsInHand = new List<Ticket>();

		private readonly List<Ticket> carriedTickets = new List<Ticket>();

		private readonly List<Collider> riderColliders = new List<Collider>();

		private readonly List<PileTicket> openCards = new List<PileTicket>();

		private readonly List<PileTicket> cardsAround = new List<PileTicket>();

		private TicketScanner[] ticketScanners;

		private TicketPileCore pileCore;

		private IPlayerProgressService playerProgressService;

		private ILevelsService levelsService;

		private PlayerProgress restoredProgress;

		public float FallenOutHeight => fallenOutHeight; // [recovered]

		public IReadOnlyList<TicketPile> Piles => piles; // [recovered]

		public IReadOnlyList<TicketScanner> TicketScanners => ticketScanners; // [recovered]

		public PlayerHands PlayerHands => playerHands; // [recovered]

		public CodeStand CodeStand => codeStand; // [recovered]

		public IReadOnlyList<Collider> RiderColliders => riderColliders; // [recovered]

		public bool IsRestored { get; private set; }

		// [recovered] (TicketPile.CardCount inlined)
		public int TotalTicketCount
		{
			get
			{
				TicketPile[] allPiles = Application.isPlaying ? piles.ToArray() : GetComponentsInChildren<TicketPile>();
				int total = 0;
				for (int i = 0; i < allPiles.Length; i++)
				{
					total += allPiles[i].CardCount;
				}
				return total;
			}
		}

		public int TicketsInPiles => TotalTicketCount - TakenCardCount; // [recovered]

		public int PaidTicketCount { get; private set; }

		// [recovered]
		public int TakenCardCount
		{
			get
			{
				int total = 0;
				for (int i = 0; i < piles.Count; i++)
				{
					total += piles[i].TakenCardCount;
				}
				return total;
			}
		}

		public event Action OnRestored;

		public event Action OnPaidTicketCountChanged;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, ILevelsService levelsService)
		{
			// [recovered]
			this.playerProgressService = playerProgressService;
			this.levelsService = levelsService;
		}

		// [recovered]
		private void Awake()
		{
			FindPiles();
			pileCore = GetComponentInChildren<TicketPileCore>();
			FindTicketScanners();
		}

		// [recovered]
		private void Start()
		{
			for (int i = 0; i < ticketScanners.Length; i++)
			{
				ticketScanners[i].OnTicketPaidOut += CountPaidTicket;
			}
			if (!level.IsInitialized)
			{
				level.OnInitialized += RestoreFromSave;
			}
			else
			{
				RestoreFromSave();
			}
		}

		// [recovered] (DropInFrontTicketsFallenOutOfRoom inlined)
		private void FixedUpdate()
		{
			DropInFrontTicketsFallenOutOfRoom();
		}

		// [recovered]
		private void OnDestroy()
		{
			level.OnInitialized -= RestoreFromSave;
			StopWritingIntoProgress();
			for (int i = 0; i < ticketScanners.Length; i++)
			{
				ticketScanners[i].OnTicketPaidOut -= CountPaidTicket;
			}
		}

		// [recovered]
		private void FindPiles()
		{
			GetComponentsInChildren(piles);
			for (int i = 0; i < piles.Count; i++)
			{
				if (!pilesById.TryAdd(piles[i].Id, piles[i]))
				{
					Debug.LogError(piles[i].name + " has the same id as " + pilesById[piles[i].Id].name + "; the save would mix the two up.", piles[i]);
				}
			}
		}

		// [recovered]
		private void FindTicketScanners()
		{
			ticketScanners = ticketScannersRoot.GetComponentsInChildren<TicketScanner>(includeInactive: true);
			for (int i = 0; i < ticketScanners.Length; i++)
			{
				if (!ticketScannersById.TryAdd(ticketScanners[i].Id, ticketScanners[i]))
				{
					Debug.LogError(ticketScanners[i].name + " has the same id as " + ticketScannersById[ticketScanners[i].Id].name + "; the save would mix the two up.", ticketScanners[i]);
				}
			}
		}

		// [recovered] (empty in the original build)
		private void FindRiders()
		{
		}

		// [recovered] (HasRoom inlined; distance is squared)
		public bool TryFindTicketScannerHoldingFewerThan(int ticketCount, Vector3 point, out TicketScanner nearest)
		{
			nearest = null;
			float nearestDistance = float.MaxValue;
			for (int i = 0; i < ticketScanners.Length; i++)
			{
				TicketScanner scanner = ticketScanners[i];
				if (!scanner.isActiveAndEnabled || !scanner.IsBought || !scanner.HasRoom || scanner.QueuedTickets.Count >= ticketCount)
				{
					continue;
				}
				float distance = (scanner.transform.position - point).sqrMagnitude;
				if (distance < nearestDistance)
				{
					nearest = scanner;
					nearestDistance = distance;
				}
			}
			return nearest != null;
		}

		// [recovered]
		private void CountPaidTicket(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
		{
			PaidTicketCount++;
			OnPaidTicketCountChanged?.Invoke();
		}

		// [recovered]
		private void CountPaidTickets(int count)
		{
			PaidTicketCount += count;
			OnPaidTicketCountChanged?.Invoke();
		}

		// [recovered] (FindPilesThatJoinedLate, Restore and WakeCardsFallingInSave are inlined in the original;
		// interface slots: IPlayerProgressService 2 = PlayerProgress, 0 = add_OnSaving; ILevelsService 8 = add_OnLevelUnloading)
		private void RestoreFromSave()
		{
			restoredProgress = playerProgressService.PlayerProgress;
			bool hasSavedRoom = restoredProgress.TicketRooms.TryGetRoom(level.Config.Id, out TicketRoomData room);
			if (hasSavedRoom)
			{
				FindPilesThatJoinedLate(room);
			}
			if (pileCore != null)
			{
				pileCore.FindCardsOnCone();
			}
			if (hasSavedRoom)
			{
				Restore(room);
			}
			if (pileCore != null)
			{
				pileCore.ReturnCardsToCone();
			}
			if (hasSavedRoom)
			{
				WakeCardsFallingInSave(room);
			}
			playerProgressService.OnSaving += WriteIntoProgress;
			levelsService.OnLevelUnloading += SaveAsLevelUnloads;
			IsRestored = true;
			OnRestored?.Invoke();
		}

		// [recovered]
		private void FindPilesThatJoinedLate(TicketRoomData room)
		{
			for (int i = 0; i < piles.Count; i++)
			{
				if (!TryFindSavedPile(room, piles[i].Id, out TicketPileData savedPile) || savedPile.JoinedLate)
				{
					piles[i].JoinLate();
				}
			}
		}

		// [recovered]
		private static bool TryFindSavedPile(TicketRoomData room, int pileId, out TicketPileData savedPile)
		{
			for (int i = 0; i < room.Piles.Count; i++)
			{
				if (room.Piles[i].PileId == pileId)
				{
					savedPile = room.Piles[i];
					return true;
				}
			}
			savedPile = null;
			return false;
		}

		// [recovered]
		private void WakeCardsFallingInSave(TicketRoomData room)
		{
			for (int i = 0; i < room.Piles.Count; i++)
			{
				if (pilesById.TryGetValue(room.Piles[i].PileId, out TicketPile pile))
				{
					pile.WakeCardsFallingIn(room.Piles[i]);
				}
			}
		}

		// [recovered] (ReturnBuriedHiddenCards inlined)
		private void Restore(TicketRoomData room)
		{
			if (room.HasPlayerPosition)
			{
				Player player = playerHands.GetComponent<Player>();
				player.Movement.TeleportTo(transform.TransformPoint(room.PlayerPosition), player.transform.rotation);
			}
			PaidTicketCount = room.PaidTicketCount;
			for (int i = 0; i < room.Tickets.Count; i++)
			{
				RestoreTicket(room.Tickets[i]);
			}
			for (int i = 0; i < room.Piles.Count; i++)
			{
				if (!pilesById.TryGetValue(room.Piles[i].PileId, out TicketPile pile))
				{
					Debug.LogWarning(string.Format("The save holds pile {0}, which is no longer in the level.", room.Piles[i].PileId), this);
				}
				else
				{
					pile.RestoreSaveData(room.Piles[i]);
				}
			}
			if (pileCore != null)
			{
				pileCore.RestoreSunkDepth(room.SunkCoreDepth, room.SunkCoreSteps);
			}
			if (!room.BuriedHiddenCardsReturned)
			{
				ReturnBuriedHiddenCards();
			}
		}

		// [recovered]
		private void ReturnBuriedHiddenCards()
		{
			Physics.SyncTransforms();
			int returnedCount = 0;
			for (int i = 0; i < piles.Count; i++)
			{
				returnedCount += piles[i].ReturnBuriedMadeCards();
			}
			if (returnedCount != 0)
			{
				for (int i = 0; i < piles.Count; i++)
				{
					piles[i].WakePouredCardsLeftHanging();
				}
			}
		}

		// [recovered] (empty in the original build)
		private void RestoreCroupiers(List<CroupierData> croupiers)
		{
		}

		// [recovered] (TicketPile.GetTicketPrefab inlined)
		private void RestoreTicket(TicketData data)
		{
			if (!pilesById.TryGetValue(data.PileId, out TicketPile pile))
			{
				Debug.LogWarning(string.Format("A ticket from pile {0} can't be put back: the pile is no longer in the level.", data.PileId), this);
				return;
			}
			Ticket ticket = AssetsProvider.Instantiate(pile.GetTicketPrefab(data.CardIndex), transform);
			ticket.Initialize(data.Tier, data.PileId, data.CardIndex);
			if (data.IsCodeTicket)
			{
				ticket.CarryCodeFragment(data.CodeFragmentIndex);
			}
			ticket.Print.RestoreSymbols(data.Symbols);
			if (!data.IsRevealed)
			{
				if (data.Scratches.Length != 0)
				{
					ticket.ScratchSurface.RestoreScratches(ES3.DecompressBytes(data.Scratches));
				}
			}
			else
			{
				ticket.ScratchSurface.RestoreRevealed();
			}
			PutBack(ticket, data);
		}

		// [recovered] (switch read from the jump table)
		private void PutBack(Ticket ticket, TicketData data)
		{
			switch (data.Place)
			{
			case TicketPlace.Held:
				playerHands.RestoreHeldTicket(ticket);
				break;
			case TicketPlace.Stacked:
				playerHands.RestoreStackedTicket(ticket);
				break;
			case TicketPlace.Queued:
				if (ticketScannersById.TryGetValue(data.TicketScannerId, out TicketScanner scanner) && scanner.IsBought)
				{
					scanner.RestoreQueuedTicket(ticket);
				}
				else
				{
					playerHands.DropInFront(ticket);
				}
				break;
			case TicketPlace.OnCodeStand:
				codeStand.RestorePlacedTicket(ticket, data.CodeStandSlot);
				break;
			case TicketPlace.InCroupierTray:
				playerHands.DropInFront(ticket);
				break;
			case TicketPlace.OnScannerStack:
				croupierLobby.ScannerStack.RestoreTicket(ticket); // (TicketScannerStack.RestoreTicket inlined)
				break;
			default:
				playerHands.RestoreDroppedTicket(ticket, transform.TransformPoint(data.Position), transform.rotation * data.Rotation);
				break;
			}
		}

		// [recovered] (CheckEveryTicketIsAccountedFor and TicketRoomsData.SetRoom inlined)
		private void WriteIntoProgress()
		{
			PlayerProgress progress = playerProgressService.PlayerProgress;
			if (progress != restoredProgress)
			{
				return;
			}
			TicketRoomData room = CaptureRoom();
			CheckEveryTicketIsAccountedFor(room);
			progress.TicketRooms.SetRoom(room);
		}

		// [recovered] (ISaveable slot 1 = Save)
		private void SaveAsLevelUnloads(Level unloadingLevel)
		{
			if (unloadingLevel == level)
			{
				playerProgressService.Save();
				StopWritingIntoProgress();
			}
		}

		// [recovered]
		private void StopWritingIntoProgress()
		{
			playerProgressService.OnSaving -= WriteIntoProgress;
			levelsService.OnLevelUnloading -= SaveAsLevelUnloads;
		}

		// [recovered] (TicketPile.CaptureSaveData, CaptureCroupiers and the queue/slot loops inlined in the original;
		// SunkCoreSteps is not captured, BuriedHiddenCardsReturned is always true)
		private TicketRoomData CaptureRoom()
		{
			List<TicketPileData> pileDatas = new List<TicketPileData>(piles.Count);
			for (int i = 0; i < piles.Count; i++)
			{
				pileDatas.Add(piles[i].CaptureSaveData());
			}
			List<TicketData> tickets = new List<TicketData>();
			CaptureLooseTickets(tickets);
			playerHands.CollectTicketsInHand(ticketsInHand);
			for (int i = 0; i < ticketsInHand.Count; i++)
			{
				tickets.Add(CaptureTicket(ticketsInHand[i], TicketPlace.Held));
			}
			IReadOnlyList<Ticket> stackedTickets = playerHands.StackedTickets;
			for (int i = 0; i < stackedTickets.Count; i++)
			{
				tickets.Add(CaptureTicket(stackedTickets[i], TicketPlace.Stacked));
			}
			for (int i = 0; i < ticketScanners.Length; i++)
			{
				IReadOnlyList<Ticket> queuedTickets = ticketScanners[i].QueuedTickets;
				for (int j = 0; j < queuedTickets.Count; j++)
				{
					tickets.Add(CaptureTicket(queuedTickets[j], TicketPlace.Queued, default(Vector3), default(Quaternion), ticketScanners[i].Id));
				}
			}
			IReadOnlyList<CodeStandSlot> slots = codeStand.Slots;
			for (int i = 0; i < slots.Count; i++)
			{
				if (slots[i].IsTaken)
				{
					tickets.Add(CaptureTicket(slots[i].Ticket, TicketPlace.OnCodeStand, default(Vector3), default(Quaternion), 0, i));
				}
			}
			IReadOnlyList<Ticket> scannerStackTickets = croupierLobby.ScannerStack.Tickets;
			for (int i = 0; i < scannerStackTickets.Count; i++)
			{
				tickets.Add(CaptureTicket(scannerStackTickets[i], TicketPlace.OnScannerStack));
			}
			List<CroupierData> croupiers = CaptureCroupiers(tickets);
			Vector3 playerPosition = transform.InverseTransformPoint(playerHands.transform.position);
			float sunkCoreDepth = pileCore != null ? pileCore.SunkDepth : 0f;
			return new TicketRoomData(level.Config.Id, PaidTicketCount, pileDatas, tickets, croupiers, sunkCoreDepth, buriedHiddenCardsReturned: true, playerPosition);
		}

		// [recovered]
		private List<CroupierData> CaptureCroupiers(List<TicketData> tickets)
		{
			return new List<CroupierData>();
		}

		// [recovered]
		private void CaptureLooseTickets(List<TicketData> tickets)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child.TryGetComponent<Ticket>(out Ticket ticket))
				{
					tickets.Add(CaptureTicket(ticket, TicketPlace.Loose, child.localPosition, child.localRotation));
				}
			}
		}

		// [recovered]
		private static TicketData CaptureTicket(Ticket ticket, TicketPlace place, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), int ticketScannerId = 0, int codeStandSlot = 0, int croupierNumber = 0)
		{
			byte[] scratches = Array.Empty<byte>();
			if (!ticket.ScratchSurface.IsRevealed)
			{
				byte[] texels = ticket.ScratchSurface.CopyScratches();
				if (texels != null)
				{
					scratches = ES3.CompressBytes(texels);
				}
			}
			return new TicketData(ticket.OriginPileId, ticket.OriginCardIndex, ticket.Tier, new List<TicketTierId>(ticket.Print.Symbols), ticket.ScratchSurface.IsRevealed, scratches, place, position, rotation, ticketScannerId, ticket.IsCodeTicket, ticket.CodeFragmentIndex, codeStandSlot, croupierNumber);
		}

		// [recovered]
		private void CheckEveryTicketIsAccountedFor(TicketRoomData room)
		{
			int takenCardCount = TakenCardCount;
			if (takenCardCount != room.Tickets.Count + room.PaidTicketCount)
			{
				Debug.LogError(string.Format("The piles gave out {0} tickets, but {1} are in the room and {2} were paid.", takenCardCount, room.Tickets.Count, room.PaidTicketCount), this);
			}
		}

		// [recovered]
		private void DropInFrontTicketsFallenOutOfRoom()
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child.position.y < fallenOutHeight && child.TryGetComponent<Ticket>(out Ticket ticket))
				{
					playerHands.DropInFront(ticket);
				}
			}
		}

		// [recovered]
		public void RemoveTicketsInHand()
		{
			List<Ticket> prizeTickets = new List<Ticket>();
			playerHands.LetGoOfPrizeTickets(prizeTickets);
			for (int i = 0; i < prizeTickets.Count; i++)
			{
				UnityEngine.Object.Destroy(prizeTickets[i].gameObject);
			}
			CountPaidTickets(prizeTickets.Count);
		}

		// [recovered]
		public void PayTicketsFromPiles(int count)
		{
			int paidCount = 0;
			while (paidCount < count)
			{
				FindOpenCards(count - paidCount, openCards);
				if (openCards.Count == 0)
				{
					break;
				}
				for (int i = 0; i < openCards.Count; i++)
				{
					if (!openCards[i].IsAwake && TryPayCard(openCards[i]))
					{
						paidCount++;
					}
				}
			}
			openCards.Clear();
			CountPaidTickets(paidCount);
		}

		// [recovered] (PileTicket.FindAnyCardsBeside inlined to FindCardsBeside(.., false, ..))
		public void PayTicketsAround(PileTicket card, int count, float reach)
		{
			card.FindAnyCardsBeside(count - 1, reach, cardsAround);
			int paidCount = TryClearCard(card) ? 1 : 0;
			for (int i = 0; i < cardsAround.Count; i++)
			{
				if (TryClearCard(cardsAround[i]))
				{
					paidCount++;
				}
			}
			cardsAround.Clear();
			if (paidCount > 0)
			{
				CountPaidTickets(paidCount);
			}
		}

		// [recovered] (TicketPile.ClearCard inlined)
		private bool TryClearCard(PileTicket card)
		{
			Ticket codeTicket = card.Pile.ClearCard(card, playerHands.Body);
			if (codeTicket == null)
			{
				return true;
			}
			playerHands.DropInFront(codeTicket);
			return false;
		}

		// [recovered]
		private bool TryPayCard(PileTicket card)
		{
			Ticket ticket = card.Pile.TakeTicket(card, playerHands.Body);
			if (!ticket.IsCodeTicket)
			{
				UnityEngine.Object.Destroy(ticket.gameObject);
				return true;
			}
			playerHands.DropInFront(ticket);
			return false;
		}

		// [recovered]
		public void FillPlayerPocket()
		{
			FindOpenCards(playerHands.FreeCarryRoom, openCards);
			for (int i = 0; i < openCards.Count; i++)
			{
				if (openCards[i].IsAwake)
				{
					continue;
				}
				Ticket ticket = openCards[i].Pile.TakeTicket(openCards[i], playerHands.Body);
				if (!ticket.IsCodeTicket)
				{
					ticket.ScratchSurface.RestoreRevealed();
					playerHands.StackTicket(ticket);
				}
				else
				{
					playerHands.DropInFront(ticket);
				}
			}
			openCards.Clear();
		}

		// [recovered] (TicketPile.CardCount inlined)
		private void FindOpenCards(int count, List<PileTicket> cards)
		{
			cards.Clear();
			for (int p = 0; p < piles.Count && cards.Count < count; p++)
			{
				TicketPile pile = piles[p];
				for (int i = pile.CardCount - 1; i >= 0 && cards.Count < count; i--)
				{
					PileTicket card = pile.GetCard(i);
					if (card != null && !croupierLobby.IsReserved(card) && card.IsOpen())
					{
						cards.Add(card);
					}
				}
			}
		}
	}
}
