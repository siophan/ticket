using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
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
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CScanWaitingTicketsAsync_003Ed__65 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public TicketScanner _003C_003E4__this;

			public CancellationToken cancellationToken;

			private TicketTierId _003CbestTier_003E5__2;

			private TicketScannerConfig.ScanMultiplier[] _003CscanFaces_003E5__3;

			private int _003CfaceIndex_003E5__4;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTakeInAsync_003Ed__62 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public Ticket ticket;

			public TicketScanner _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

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
		private float baseFlightDuration;

		[SerializeField]
		private float insertHoldDuration;

		[SerializeField]
		private float pullInDuration;

		private readonly List<Ticket> queuedTickets;

		private readonly Queue<Ticket> waitingTickets;

		private readonly List<Ticket> scannedTickets;

		private ICurrencyService currencyService;

		private IUpgradesService upgradesService;

		private TicketScannerConfig config;

		private TicketTiersConfig tiersConfig;

		private float lastSlotArrivalTime;

		private bool isScanning;

		private TicketScannerConfig.ScanMultiplier[] faces;

		[CompilerGenerated]
		private Action m_OnTicketInserted;

		[CompilerGenerated]
		private Action<TicketTierId> m_OnScanStarted;

		[CompilerGenerated]
		private Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> m_OnTicketPaidOut;

		[CompilerGenerated]
		private Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> m_OnScanPaidOut;

		[field: SerializeField]
		[field: UniqueId]
		public int Id { get; private set; }

		[field: SerializeField]
		public int MachineNumber { get; private set; }

		public bool IsBought => false;

		public bool IsScanning => false;

		public bool HasRoom => false;

		public IReadOnlyList<Ticket> QueuedTickets => null;

		private int QueueCapacity => 0;

		private float ScanDuration => 0f;

		private float SlotCycleDuration => 0f;

		private bool IsBulkScanning => false;

		private TicketScannerConfig.ScanMultiplier[] Faces => null;

		public event Action OnTicketInserted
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

		public event Action<TicketTierId> OnScanStarted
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

		public event Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> OnTicketPaidOut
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

		public event Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> OnScanPaidOut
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
		private void Construct(ICurrencyService currencyService, IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void Accept(Ticket ticket)
		{
		}

		public void RestoreQueuedTicket(Ticket ticket)
		{
		}

		public void PulseQueue()
		{
		}

		[AsyncStateMachine(typeof(_003CTakeInAsync_003Ed__62))]
		private UniTaskVoid TakeInAsync(Ticket ticket, CancellationToken cancellationToken)
		{
			return default;
		}

		private void WaitForScan(Ticket ticket, CancellationToken cancellationToken)
		{
		}

		private float ReserveFlightDuration()
		{
			return 0f;
		}

		[AsyncStateMachine(typeof(_003CScanWaitingTicketsAsync_003Ed__65))]
		private UniTaskVoid ScanWaitingTicketsAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		private void TakeTicketsToScan()
		{
		}

		private static TicketTierId FindBestTier(List<Ticket> tickets)
		{
			return TicketTierId.Common;
		}

		private void PayOut(List<Ticket> tickets, TicketTierId bestTier, TicketScannerConfig.ScanMultiplier face)
		{
		}

		private void OnUpgradePurchased(UpgradeRank rank)
		{
		}

		private void ShowQueueFill()
		{
		}
	}
}
