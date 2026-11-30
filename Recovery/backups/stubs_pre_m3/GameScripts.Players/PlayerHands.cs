using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.UIService;
using GameScripts.Services.VibrationsService;
using GameScripts.StoryNotes;
using GameScripts.TicketPiles;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(CharacterController))]
	[RequireComponent(typeof(PlayerScratchTool))]
	[RequireComponent(typeof(PlayerStreakBreaker))]
	public class PlayerHands : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform head;

		[SerializeField]
		private Transform inspectPoint;

		[SerializeField]
		private TicketStack stack;

		[SerializeField]
		private Transform handfulHold;

		[SerializeField]
		private float waitingSpacing;

		[SerializeField]
		private float waitingSettleDuration;

		[SerializeField]
		private float fanSpacing;

		[SerializeField]
		private float fanAngle;

		[SerializeField]
		private float fanDepth;

		[SerializeField]
		private float fanMaxWidth;

		private readonly RaycastHit[] nearAimHits;

		private readonly Collider[] collidersInSendReach;

		private readonly List<TicketScanner> stackSendTargets;

		private readonly List<PileTicket> cardsBeside;

		private readonly List<Ticket> takenTickets;

		private readonly List<Ticket> fannedTickets;

		private readonly List<Ticket> waitingTickets;

		private IInputService inputService;

		private IUIService uiService;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IVibrationsService vibrationsService;

		private IUpgradesService upgradesService;

		private PlayerConfig config;

		private CameraDepthOfField depthOfField;

		private CameraForeground foreground;

		private Player player;

		private PlayerScratchTool scratchTool;

		private PlayerStreakBreaker streakBreaker;

		private CharacterController characterController;

		private Ticket heldTicket;

		private int heldTicketRevealFrame;

		private float nextFanRevealTime;

		private float stashByItselfTime;

		private bool isDroppingFromPocket;

		private float nextPocketDropTime;

		private TicketScanner aimedTicketScanner;

		private VaultKeypadKey aimedKeypadKey;

		private CodeStandSlot aimedStandSlot;

		private StoryNotePickup aimedNotePickup;

		private FoilPanel aimedFoilPanel;

		private HandsClickTarget aimedClickTarget;

		private FoilPanel scratchedFoilPanel;

		private PileTicket aimedPileTicket;

		private Ticket aimedTicket;

		private TicketTierId? forcedNextTier;

		private int drainTicketsPerFrame;

		private float drainReach;

		[CompilerGenerated]
		private Action m_OnTookFromPile;

		[CompilerGenerated]
		private Action m_OnNotePutAway;

		[CompilerGenerated]
		private Action<int> m_OnSentTickets;

		[CompilerGenerated]
		private Action<Ticket> m_OnTicketRevealed;

		public bool IsHoldingTicket => false;

		public bool IsDrainingPiles => false;

		public Collider Body => null;

		public int FreeCarryRoom => 0;

		public bool IsHoldingNote { get; private set; }

		public bool IsScratchingFoilPanel => false;

		public Ticket HeldTicket => null;

		public IReadOnlyList<Ticket> StackedTickets => null;

		public bool HasStackedCodeTicket => false;

		public bool CanDropTicket => false;

		public HandsClick NextClick => HandsClick.None;

		public GameObject AimedTarget => null;

		private Ray AimRay => default;

		private int CarryCapacity => 0;

		private bool IsStackFull => false;

		private bool IsWholeStackBought => false;

		private bool IsHandfulBought => false;

		private bool IsFanBought => false;

		private bool IsBladeBought => false;

		private int HandfulSize => 0;

		private HandsClick HeldTicketClick => HandsClick.None;

		private HandsClick FreeHandsClick => HandsClick.None;

		public event Action OnTookFromPile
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

		public event Action OnNotePutAway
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

		public event Action<int> OnSentTickets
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

		public event Action<Ticket> OnTicketRevealed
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
		private void Construct(IInputService inputService, IUIService uiService, IAudioService audioService, IVibrationsService vibrationsService, IUpgradesService upgradesService, IConfigsProvider configsProvider, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void FollowHeldTicketInput()
		{
		}

		private bool IsHeldTicketRevealedBeforeThisFrame()
		{
			return false;
		}

		private void FollowHeldNoteInput()
		{
		}

		public void HoldNoteUp()
		{
		}

		private void PutNoteAway()
		{
		}

		private void FollowFreeHandsInput()
		{
		}

		private void FollowPocketDropInput()
		{
		}

		private void StartDroppingFromPocket()
		{
		}

		private void StopDroppingFromPocket()
		{
		}

		private void DrainAimedPileWhileHeld()
		{
		}

		private void FollowAimedFoilPanel()
		{
		}

		private void PutToolAwayFromFoilPanel()
		{
		}

		private void FindAimedTarget()
		{
		}

		private GameObject FindAimedTargetObject()
		{
			return null;
		}

		private void ForgetAimedTarget()
		{
		}

		private void ClickAimedTarget()
		{
		}

		private bool TryFindAimedTicketScanner(out TicketScanner ticketScanner)
		{
			ticketScanner = null;
			return false;
		}

		private bool TryFindAimedKeypadKey(out VaultKeypadKey key)
		{
			key = null;
			return false;
		}

		private bool TryFindAimedStandSlot(out CodeStandSlot slot)
		{
			slot = null;
			return false;
		}

		private bool TryFindAimedNotePickup(out StoryNotePickup pickup)
		{
			pickup = null;
			return false;
		}

		private bool TryFindAimedFoilPanel(out FoilPanel panel)
		{
			panel = null;
			return false;
		}

		private bool TryFindAimedClickTarget(out HandsClickTarget target)
		{
			target = null;
			return false;
		}

		private bool TryFindAimedPileTicket(out PileTicket card)
		{
			card = null;
			return false;
		}

		private bool TryFindTicketInReach(out Ticket ticket)
		{
			ticket = null;
			return false;
		}

		private bool TryFindAimedTicket(out Ticket ticket)
		{
			ticket = null;
			return false;
		}

		private bool TryFindTicketNearAim(out Ticket ticket)
		{
			ticket = null;
			return false;
		}

		private bool IsInSight(Collider target)
		{
			return false;
		}

		private HandsClick GetSendClick(TicketScanner ticketScanner)
		{
			return HandsClick.None;
		}

		private bool FindStackSendTargets(TicketScanner aimedTicketScanner)
		{
			return false;
		}

		private void InsertByDistance(TicketScanner ticketScanner, Vector3 headPosition, int firstIndex)
		{
		}

		private static float GetSqrDistance(TicketScanner ticketScanner, Vector3 point)
		{
			return 0f;
		}

		private HandsClick GetStandClick(CodeStandSlot slot)
		{
			return HandsClick.None;
		}

		private HandsClick GetTakeClick(Ticket ticket)
		{
			return HandsClick.None;
		}

		public void RestoreHeldTicket(Ticket ticket)
		{
		}

		public void CollectTicketsInHand(List<Ticket> tickets)
		{
		}

		public void RestoreStackedTicket(Ticket ticket)
		{
		}

		public void RestoreDroppedTicket(Ticket ticket, Vector3 position, Quaternion rotation)
		{
		}

		public void DropInFront(Ticket ticket)
		{
		}

		private void SendTopTicketTo(TicketScanner ticketScanner)
		{
		}

		private void SendWholeStack()
		{
		}

		private void PlaceTopCodeTicketIn(CodeStandSlot slot)
		{
		}

		private void TakeFromPile(PileTicket card)
		{
		}

		private static void BringCodeTicketToFront(List<Ticket> tickets)
		{
		}

		private Ticket TakeOffPile(PileTicket card)
		{
			return null;
		}

		private void FanOut(List<Ticket> tickets)
		{
		}

		private void HoldWaiting(Ticket ticket)
		{
		}

		private void BringUpNextWaitingTicket()
		{
		}

		private void RevealFannedTicketsInTurn()
		{
		}

		private bool AreFannedTicketsRevealed()
		{
			return false;
		}

		private bool IsTimeToStashByItself()
		{
			return false;
		}

		private void PickUp(Ticket ticket, CameraShakeId shake = CameraShakeId.TicketPickedUp)
		{
		}

		private void HoldUp(Ticket ticket)
		{
		}

		private void RememberHeldTicketRevealFrame()
		{
		}

		private void DropHeldTickets()
		{
		}

		private void DropTopPocketTicket()
		{
		}

		private void StashHeldTickets()
		{
		}

		private void ReleaseHeldTicket()
		{
		}

		private void ReleaseFannedTickets()
		{
		}

		private void Stash(Ticket ticket)
		{
		}

		private void RefuseStackAction()
		{
		}

		private void RefuseFullTicketScanner(TicketScanner ticketScanner)
		{
		}

		private void PlayRefusal()
		{
		}

		private void RefreshStackCounterForCapacity(UpgradeRank rank)
		{
		}

		private void RefreshStackCounter()
		{
		}

		public void ForceNextTicketTier(TicketTierId tier)
		{
		}

		public void StartDrainingPiles(int ticketsPerFrame, float reach)
		{
		}

		public void StopDrainingPiles()
		{
		}

		public void StackTicket(Ticket ticket)
		{
		}

		public void RevealTicketsInHand()
		{
		}

		public void LetGoOfPrizeTickets(List<Ticket> prizeTickets)
		{
		}
	}
}
