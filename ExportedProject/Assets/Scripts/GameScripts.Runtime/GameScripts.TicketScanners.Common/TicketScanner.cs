using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using GameScripts.TicketScanners.Display;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using GameScripts.Utilities.UniqueIdsProvider;
using UnityEngine;

namespace GameScripts.TicketScanners.Common
{
	[RequireComponent(typeof(BoxCollider))]
	public class TicketScanner : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform rig;

		[SerializeField]
		private Transform slotEntry;

		[SerializeField]
		private Transform slotInside;

		[SerializeField]
		private TicketScannerDisplay display;

		[SerializeField]
		private TicketScannerSlotGlow slotGlow;

		[SerializeField]
		private float baseFlightDuration = 0.5f; // [recovered]

		[SerializeField]
		private float insertHoldDuration = 0.15f; // [recovered]

		[SerializeField]
		private float pullInDuration = 0.3f; // [recovered]

		private readonly List<Ticket> queuedTickets = new List<Ticket>(); // [recovered]

		private readonly Queue<Ticket> waitingTickets = new Queue<Ticket>(); // [recovered]

		private readonly List<Ticket> scannedTickets = new List<Ticket>(); // [recovered]

		private ICurrencyService currencyService;

		private IUpgradesService upgradesService;

		private TicketScannerConfig config;

		private TicketTiersConfig tiersConfig;

		private float lastSlotArrivalTime = float.MinValue; // [recovered]

		private bool isScanning;

		private TicketScannerConfig.ScanMultiplier[] faces;

		[field: SerializeField]
		[field: UniqueId]
		public int Id { get; private set; }

		[field: SerializeField]
		public int MachineNumber { get; private set; } = 1; // [recovered]

		// [recovered] machine N is bought once the Machines upgrade value reaches N (machine 1 is free).
		public bool IsBought => upgradesService.GetValue(UpgradeId.Machines, 1f) >= MachineNumber;

		public bool IsScanning => isScanning; // [recovered]

		public bool HasRoom => queuedTickets.Count < QueueCapacity; // [recovered]

		public IReadOnlyList<Ticket> QueuedTickets => queuedTickets; // [recovered]

		private int QueueCapacity => (int)upgradesService.GetValue(UpgradeId.QueueCapacity, config.QueueCapacity); // [recovered]

		private float ScanDuration => upgradesService.GetValue(UpgradeId.ScanDuration, config.ScanDuration); // [recovered]

		private float SlotCycleDuration => pullInDuration + insertHoldDuration; // [recovered]

		private bool IsBulkScanning => upgradesService.GetLevel(UpgradeId.BulkScans) > 0; // [recovered]

		// [recovered] faces are cached and rebuilt after Jackpot / GoldenReels purchases (see OnUpgradePurchased).
		// The two GetValue base values were lost: 0 (no jackpot) and 1 (no face scaling) assumed.
		private TicketScannerConfig.ScanMultiplier[] Faces =>
			faces ??= config.BuildFaces((int)upgradesService.GetValue(UpgradeId.Jackpot, 0f), (int)upgradesService.GetValue(UpgradeId.GoldenReels, 1f));

		public event Action OnTicketInserted;

		public event Action<TicketTierId> OnScanStarted;

		public event Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> OnTicketPaidOut;

		public event Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> OnScanPaidOut;

		// [recovered]
		[Inject]
		private void Construct(ICurrencyService currencyService, IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
			this.currencyService = currencyService;
			this.upgradesService = upgradesService;
			config = configsProvider.GetConfig<TicketScannerConfig>();
			tiersConfig = configsProvider.GetConfig<TicketTiersConfig>();
			upgradesService.OnPurchased += OnUpgradePurchased;
		}

		// [recovered] TicketScannerDisplay.ShowIdle inlined.
		private void Start()
		{
			display.ShowIdle();
			ShowQueueFill();
		}

		// [recovered]
		private void OnDestroy()
		{
			if (upgradesService != null)
			{
				upgradesService.OnPurchased -= OnUpgradePurchased;
			}
		}

		// [recovered]
		public void Accept(Ticket ticket)
		{
			queuedTickets.Add(ticket);
			ShowQueueFill();
			TakeInAsync(ticket, this.GetCancellationTokenOnDestroy()).Forget();
		}

		// [recovered] save restore: the ticket is put straight inside the machine and waits for its scan.
		public void RestoreQueuedTicket(Ticket ticket)
		{
			queuedTickets.Add(ticket);
			ShowQueueFill();
			ticket.transform.SetParent(rig, worldPositionStays: false);
			ticket.transform.SetPositionAndRotation(slotInside.position, slotInside.rotation);
			ticket.gameObject.SetActive(false);
			WaitForScan(ticket, this.GetCancellationTokenOnDestroy());
		}

		// [recovered] TicketScannerDisplay.PulseQueue inlined.
		public void PulseQueue()
		{
			display.PulseQueue();
		}

		// [recovered] fly to the slot (arrivals spaced by SlotCycleDuration), hold, slide in, hide, queue for scan.
		private async UniTaskVoid TakeInAsync(Ticket ticket, CancellationToken cancellationToken)
		{
			float flightDuration = ReserveFlightDuration();
			await ticket.Flight.FlyTo(slotEntry, rig, flightDuration, cancellationToken);
			OnTicketInserted?.Invoke();
			await UniTask.Delay(TimeSpan.FromSeconds(insertHoldDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
			await ticket.Flight.SlideTo(slotInside, pullInDuration, cancellationToken);
			ticket.gameObject.SetActive(false);
			WaitForScan(ticket, cancellationToken);
		}

		// [recovered]
		private void WaitForScan(Ticket ticket, CancellationToken cancellationToken)
		{
			waitingTickets.Enqueue(ticket);
			if (!isScanning)
			{
				ScanWaitingTicketsAsync(cancellationToken).Forget();
			}
		}

		// [recovered]
		private float ReserveFlightDuration()
		{
			float arrivalTime = Mathf.Max(Time.time + baseFlightDuration, lastSlotArrivalTime + SlotCycleDuration);
			lastSlotArrivalTime = arrivalTime;
			return arrivalTime - Time.time;
		}

		// [recovered] TakeTicketsToScan, FindBestTier, Faces, ScanDuration and TicketScannerDisplay.ShowScanning/ShowIdle
		// were inlined in the Cpp2IL output.
		private async UniTaskVoid ScanWaitingTicketsAsync(CancellationToken cancellationToken)
		{
			isScanning = true;
			while (waitingTickets.Count > 0)
			{
				TakeTicketsToScan();
				TicketTierId bestTier = FindBestTier(scannedTickets);
				TicketScannerConfig.ScanMultiplier[] scanFaces = Faces;
				int faceIndex = config.RollFaceIndex(scanFaces);
				display.ShowScanning(ScanDuration, tiersConfig.GetConfig(bestTier), scanFaces, faceIndex, config.MultiplierLockDuration, config.ReelSpinDuration);
				OnScanStarted?.Invoke(bestTier);
				await UniTask.Delay(TimeSpan.FromSeconds(ScanDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
				PayOut(scannedTickets, bestTier, scanFaces[faceIndex]);
			}
			isScanning = false;
			display.ShowIdle();
		}

		// [recovered] one ticket per scan, or every waiting ticket once Bulk Scans is bought.
		private void TakeTicketsToScan()
		{
			scannedTickets.Clear();
			do
			{
				scannedTickets.Add(waitingTickets.Dequeue());
			}
			while (IsBulkScanning && waitingTickets.Count > 0);
		}

		// [recovered]
		private static TicketTierId FindBestTier(List<Ticket> tickets)
		{
			TicketTierId bestTier = tickets[0].Tier;
			for (int i = 1; i < tickets.Count; i++)
			{
				if (tickets[i].Tier > bestTier)
				{
					bestTier = tickets[i].Tier;
				}
			}
			return bestTier;
		}

		// [recovered:inferred] Cpp2IL emitted no body ("Stack state not settling"). Rebuilt from the callers and
		// listeners: each ticket pays its tier Payout x face multiplier (OnTicketPaidOut per ticket, used by room
		// counters/stats/analytics), leaves the queue (QueuedTickets is what the save captures) and is destroyed
		// (paid tickets are destroyed elsewhere too); the scan total goes to the currency service with coins flying
		// from the display's PayoutPoint, is shown on the win view, and OnScanPaidOut drives the paid-out feedback.
		private void PayOut(List<Ticket> tickets, TicketTierId bestTier, TicketScannerConfig.ScanMultiplier face)
		{
			Price total = new Price();
			for (int i = 0; i < tickets.Count; i++)
			{
				Ticket ticket = tickets[i];
				Price payout = tiersConfig.GetConfig(ticket.Tier).Payout * face.Multiplier;
				total += payout;
				queuedTickets.Remove(ticket);
				OnTicketPaidOut?.Invoke(ticket.Tier, face, payout);
				Destroy(ticket.gameObject);
			}
			currencyService.IncreaseBalance(total, display.PayoutPoint.position);
			display.ShowWin(total, tiersConfig.GetConfig(bestTier), face);
			OnScanPaidOut?.Invoke(bestTier, face, total);
			ShowQueueFill();
		}

		// [recovered]
		private void OnUpgradePurchased(UpgradeRank rank)
		{
			if (!this)
			{
				upgradesService.OnPurchased -= OnUpgradePurchased;
				return;
			}
			if (rank.Id == UpgradeId.QueueCapacity)
			{
				ShowQueueFill();
			}
			else if (rank.Id == UpgradeId.Jackpot || rank.Id == UpgradeId.GoldenReels)
			{
				faces = null;
			}
		}

		// [recovered] TicketScannerDisplay.FillQueue and TicketScannerSlotGlow.Open/Close inlined.
		private void ShowQueueFill()
		{
			int capacity = QueueCapacity;
			display.FillQueue(queuedTickets.Count, capacity);
			if (queuedTickets.Count >= capacity)
			{
				slotGlow.Close();
			}
			else
			{
				slotGlow.Open();
			}
		}
	}
}
