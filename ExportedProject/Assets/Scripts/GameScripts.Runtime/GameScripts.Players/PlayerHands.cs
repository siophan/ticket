using System;
using System.Collections.Generic;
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
using GameScripts.UI.Windows;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using DG.Tweening;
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
		private float waitingSpacing = 0.004f; // [recovered] .ctor initializer

		[SerializeField]
		private float waitingSettleDuration = 0.3f; // [recovered] .ctor initializer

		[SerializeField]
		private float fanSpacing = 0.22f; // [recovered] .ctor initializer

		[SerializeField]
		private float fanAngle = 6f; // [recovered] .ctor initializer

		[SerializeField]
		private float fanDepth = 0.03f; // [recovered] .ctor initializer

		[SerializeField]
		private float fanMaxWidth = 0.55f; // [recovered] .ctor initializer

		private readonly RaycastHit[] nearAimHits = new RaycastHit[64]; // [recovered] .ctor initializer

		private readonly Collider[] collidersInSendReach = new Collider[32];

		private readonly List<TicketScanner> stackSendTargets = new List<TicketScanner>();

		private readonly List<PileTicket> cardsBeside = new List<PileTicket>();

		private readonly List<Ticket> takenTickets = new List<Ticket>();

		private readonly List<Ticket> fannedTickets = new List<Ticket>();

		private readonly List<Ticket> waitingTickets = new List<Ticket>();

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

		private Action m_OnTookFromPile;

		private Action m_OnNotePutAway;

		private Action<int> m_OnSentTickets;

		private Action<Ticket> m_OnTicketRevealed;

		// [recovered] (all properties below)
		public bool IsHoldingTicket => heldTicket != null;

		public bool IsDrainingPiles => drainTicketsPerFrame > 0;

		public Collider Body => characterController;

		public int FreeCarryRoom => CarryCapacity - waitingTickets.Count - stack.Count;

		public bool IsHoldingNote { get; private set; }

		public bool IsScratchingFoilPanel => scratchedFoilPanel;

		public Ticket HeldTicket => heldTicket;

		public IReadOnlyList<Ticket> StackedTickets => stack.Tickets;

		public bool HasStackedCodeTicket => stack.HasCodeTicket;

		public bool CanDropTicket
		{
			get
			{
				if (heldTicket != null)
				{
					return true;
				}
				if (IsHoldingNote)
				{
					return false;
				}
				return stack.HasPrizeTicket;
			}
		}

		public HandsClick NextClick
		{
			get
			{
				if (IsHoldingNote)
				{
					return HandsClick.PutAway;
				}
				if (heldTicket != null)
				{
					return HeldTicketClick;
				}
				return FreeHandsClick;
			}
		}

		public GameObject AimedTarget
		{
			get
			{
				if (heldTicket == null && !IsHoldingNote)
				{
					return FindAimedTargetObject();
				}
				return null;
			}
		}

		private Ray AimRay => new Ray(head.position, head.forward);

		// [recovered:inferred] GetValue call unresolved; base value is the config capacity
		private int CarryCapacity => (int)upgradesService.GetValue(UpgradeId.CarryCapacity, config.CarryCapacity);

		private bool IsStackFull => FreeCarryRoom <= 0;

		// [recovered:inferred] GetLevel(id) > 0; ids chosen by property name
		private bool IsWholeStackBought => upgradesService.GetLevel(UpgradeId.WholeStack) > 0;

		private bool IsHandfulBought => upgradesService.GetLevel(UpgradeId.Handful) > 0;

		private bool IsFanBought => upgradesService.GetLevel(UpgradeId.Fan) > 0;

		private bool IsBladeBought => upgradesService.GetLevel(UpgradeId.Blade) > 0;

		// [recovered:inferred] the original makes two GetValue calls; only the Handful one is known
		private int HandfulSize => (int)upgradesService.GetValue(UpgradeId.Handful, 1f);

		// [recovered] (Blade id inferred)
		private HandsClick HeldTicketClick
		{
			get
			{
				if (heldTicketRevealFrame < Time.frameCount)
				{
					return AreFannedTicketsRevealed() ? HandsClick.Stash : HandsClick.None;
				}
				return IsBladeBought ? HandsClick.ClearFoil : HandsClick.Scratch;
			}
		}

		// [recovered]
		private HandsClick FreeHandsClick
		{
			get
			{
				if (aimedTicketScanner != null)
				{
					return GetSendClick(aimedTicketScanner);
				}
				if (aimedKeypadKey != null)
				{
					return HandsClick.PressKey;
				}
				if (aimedStandSlot != null)
				{
					return GetStandClick(aimedStandSlot);
				}
				if (aimedNotePickup != null)
				{
					return HandsClick.ReadNote;
				}
				if (aimedFoilPanel != null)
				{
					return HandsClick.Scratch;
				}
				if (aimedClickTarget != null)
				{
					return aimedClickTarget.Click;
				}
				if (aimedPileTicket != null)
				{
					if (IsStackFull && drainTicketsPerFrame <= 0)
					{
						return HandsClick.RefusedHandsFull;
					}
					return HandsClick.PickUp;
				}
				if (aimedTicket != null)
				{
					return GetTakeClick(aimedTicket);
				}
				return HandsClick.None;
			}
		}

		// [recovered]
		public event Action OnTookFromPile
		{
			add { m_OnTookFromPile += value; }
			remove { m_OnTookFromPile -= value; }
		}

		// [recovered]
		public event Action OnNotePutAway
		{
			add { m_OnNotePutAway += value; }
			remove { m_OnNotePutAway -= value; }
		}

		// [recovered]
		public event Action<int> OnSentTickets
		{
			add { m_OnSentTickets += value; }
			remove { m_OnSentTickets -= value; }
		}

		// [recovered]
		public event Action<Ticket> OnTicketRevealed
		{
			add { m_OnTicketRevealed += value; }
			remove { m_OnTicketRevealed -= value; }
		}

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService, IUIService uiService, IAudioService audioService, IVibrationsService vibrationsService, IUpgradesService upgradesService, IConfigsProvider configsProvider, ICameraService cameraService)
		{
			this.inputService = inputService;
			this.uiService = uiService;
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.vibrationsService = vibrationsService;
			this.upgradesService = upgradesService;
			config = configsProvider.GetConfig<PlayerConfig>();
			depthOfField = cameraService.MainCamera.DepthOfField;
			foreground = cameraService.MainCamera.Foreground;
			upgradesService.OnPurchased += RefreshStackCounterForCapacity;
		}

		// [recovered]
		private void Awake()
		{
			player = GetComponent<Player>();
			characterController = GetComponent<CharacterController>();
			scratchTool = GetComponent<PlayerScratchTool>();
			streakBreaker = GetComponent<PlayerStreakBreaker>();
		}

		// [recovered]
		private void Start()
		{
			RefreshStackCounter();
		}

		// [recovered]
		private void Update()
		{
			if (IsHoldingNote)
			{
				FollowHeldNoteInput();
				return;
			}
			if (heldTicket != null)
			{
				FollowHeldTicketInput();
			}
			else
			{
				FollowFreeHandsInput();
			}
		}

		// [recovered:inferred] the call on the HUD is unresolved; assumed to hide the stack counter
		private void OnDisable()
		{
			if ((bool)depthOfField)
			{
				depthOfField.HideNow(this);
			}
			if ((bool)foreground)
			{
				foreground.HideAll(this);
			}
			HUD hud = uiService.HUD;
			if (hud != null)
			{
				hud.TicketStackCounter.HideNow();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			if (upgradesService != null)
			{
				upgradesService.OnPurchased -= RefreshStackCounterForCapacity;
			}
		}

		// [recovered:inferred] input getters unresolved: drop = WasDropPressedThisFrame, stash = WasPrimaryActionPressedThisFrame
		private void FollowHeldTicketInput()
		{
			RevealFannedTicketsInTurn();
			if (inputService.WasDropPressedThisFrame)
			{
				DropHeldTickets();
			}
			else if ((inputService.WasPrimaryActionPressedThisFrame && HeldTicketClick == HandsClick.Stash) || IsTimeToStashByItself())
			{
				StashHeldTickets();
			}
		}

		// [recovered]
		private bool IsHeldTicketRevealedBeforeThisFrame()
		{
			return heldTicketRevealFrame < Time.frameCount;
		}

		// [recovered:inferred] input getter unresolved: WasPrimaryActionPressedThisFrame (NextClick is PutAway)
		private void FollowHeldNoteInput()
		{
			if (inputService.WasPrimaryActionPressedThisFrame)
			{
				PutNoteAway();
			}
		}

		// [recovered]
		public void HoldNoteUp()
		{
			ForgetAimedTarget();
			PutToolAwayFromFoilPanel();
			isDroppingFromPocket = false;
			IsHoldingNote = true;
			player.Movement.DisableMoveInput();
			player.Look.DisableLookInput();
			depthOfField.Show(this);
		}

		// [recovered]
		private void PutNoteAway()
		{
			IsHoldingNote = false;
			player.Movement.EnableMoveInput();
			player.Look.EnableLookInput();
			depthOfField.Hide(this);
			m_OnNotePutAway?.Invoke();
		}

		// [recovered:inferred] input getters unresolved: drain = IsPrimaryActionPressed (held), click = WasPrimaryActionPressedThisFrame
		private void FollowFreeHandsInput()
		{
			FindAimedTarget();
			FollowAimedFoilPanel();
			FollowPocketDropInput();
			if (drainTicketsPerFrame > 0 && aimedPileTicket != null)
			{
				DrainAimedPileWhileHeld();
			}
			else if (inputService.WasPrimaryActionPressedThisFrame)
			{
				ClickAimedTarget();
			}
		}

		// [recovered:inferred] input getters unresolved: WasDropPressedThisFrame starts, releasing Drop (IsDropPressed) stops
		private void FollowPocketDropInput()
		{
			if (inputService.WasDropPressedThisFrame)
			{
				StartDroppingFromPocket();
			}
			else if (!inputService.IsDropPressed)
			{
				StopDroppingFromPocket();
			}
			if (isDroppingFromPocket && !(nextPocketDropTime > Time.time) && stack.HasPrizeTicket)
			{
				DropTopPocketTicket();
				nextPocketDropTime = Time.time + config.PocketDropInterval;
			}
		}

		// [recovered]
		private void StartDroppingFromPocket()
		{
			isDroppingFromPocket = true;
			nextPocketDropTime = Time.time;
		}

		// [recovered]
		private void StopDroppingFromPocket()
		{
			isDroppingFromPocket = false;
		}

		// [recovered:inferred] input getter unresolved: IsPrimaryActionPressed
		private void DrainAimedPileWhileHeld()
		{
			if (inputService.IsPrimaryActionPressed)
			{
				aimedPileTicket.Pile.Room.PayTicketsAround(aimedPileTicket, drainTicketsPerFrame, drainReach);
				ForgetAimedTarget();
			}
		}

		// [recovered:inferred] input getter unresolved: WasPrimaryActionPressedThisFrame raises the tool over the panel
		private void FollowAimedFoilPanel()
		{
			if (scratchedFoilPanel != aimedFoilPanel)
			{
				PutToolAwayFromFoilPanel();
			}
			if (aimedFoilPanel != null && scratchedFoilPanel == null && inputService.WasPrimaryActionPressedThisFrame)
			{
				scratchedFoilPanel = aimedFoilPanel;
				scratchTool.StartScratchingAtAim(aimedFoilPanel.Surface, head, aimedFoilPanel.BrushRadius);
			}
		}

		// [recovered]
		private void PutToolAwayFromFoilPanel()
		{
			if (scratchedFoilPanel != null)
			{
				scratchedFoilPanel = null;
				scratchTool.StopScratching();
			}
		}

		// [recovered] priority: scanner, keypad key, stand slot, note, foil panel, click target, pile card, ticket, ticket near aim
		private void FindAimedTarget()
		{
			ForgetAimedTarget();
			if (TryFindAimedTicketScanner(out aimedTicketScanner))
			{
				return;
			}
			aimedTicketScanner = null;
			if (TryFindAimedKeypadKey(out aimedKeypadKey))
			{
				return;
			}
			aimedKeypadKey = null;
			if (TryFindAimedStandSlot(out aimedStandSlot))
			{
				return;
			}
			aimedStandSlot = null;
			if (TryFindAimedNotePickup(out aimedNotePickup))
			{
				return;
			}
			aimedNotePickup = null;
			if (TryFindAimedFoilPanel(out aimedFoilPanel))
			{
				return;
			}
			aimedFoilPanel = null;
			if (TryFindAimedClickTarget(out aimedClickTarget))
			{
				return;
			}
			aimedClickTarget = null;
			if (TryFindAimedPileTicket(out aimedPileTicket))
			{
				return;
			}
			aimedPileTicket = null;
			if (TryFindAimedTicket(out aimedTicket))
			{
				return;
			}
			aimedTicket = null;
			TryFindTicketNearAim(out aimedTicket);
		}

		// [recovered] internal (was private) so PlayerHandsOutline can call it as the original does
		internal GameObject FindAimedTargetObject()
		{
			if (aimedTicketScanner != null)
			{
				return aimedTicketScanner.gameObject;
			}
			if (aimedKeypadKey != null)
			{
				return aimedKeypadKey.gameObject;
			}
			if (aimedStandSlot != null)
			{
				return aimedStandSlot.OutlineTarget;
			}
			if (aimedNotePickup != null)
			{
				return aimedNotePickup.gameObject;
			}
			if (aimedClickTarget != null)
			{
				return aimedClickTarget.gameObject;
			}
			if (aimedPileTicket != null)
			{
				return aimedPileTicket.gameObject;
			}
			if (aimedTicket != null)
			{
				return aimedTicket.gameObject;
			}
			return null;
		}

		// [recovered]
		private void ForgetAimedTarget()
		{
			aimedTicketScanner = null;
			aimedKeypadKey = null;
			aimedStandSlot = null;
			aimedNotePickup = null;
			aimedFoilPanel = null;
			aimedClickTarget = null;
			aimedPileTicket = null;
			aimedTicket = null;
		}

		// [recovered:inferred] Cpp2IL lost the jump table; dispatch on FreeHandsClick reconstructed from the click names and helpers
		private void ClickAimedTarget()
		{
			if (aimedClickTarget != null)
			{
				aimedClickTarget.Press();
				return;
			}
			switch (FreeHandsClick)
			{
			case HandsClick.PickUp:
				if (aimedPileTicket != null)
				{
					TakeFromPile(aimedPileTicket);
				}
				else if (aimedTicket != null)
				{
					PickUp(aimedTicket);
				}
				break;
			case HandsClick.Stash:
				if (aimedTicket != null)
				{
					Stash(aimedTicket);
				}
				break;
			case HandsClick.Send:
				SendTopTicketTo(aimedTicketScanner);
				break;
			case HandsClick.SendStack:
				SendWholeStack();
				break;
			case HandsClick.RefusedHandsFull:
			case HandsClick.RefusedNoTickets:
			case HandsClick.RefusedNotAPrize:
			case HandsClick.RefusedNoCodeTicket:
				RefuseStackAction();
				break;
			case HandsClick.RefusedScannerFull:
				RefuseFullTicketScanner(aimedTicketScanner);
				break;
			case HandsClick.PressKey:
				aimedKeypadKey.Press();
				break;
			case HandsClick.Place:
				PlaceTopCodeTicketIn(aimedStandSlot);
				break;
			case HandsClick.Lift:
				aimedStandSlot.Stand.Lift(aimedStandSlot);
				break;
			case HandsClick.MoveHere:
			case HandsClick.Swap:
				aimedStandSlot.Stand.MoveLiftedTo(aimedStandSlot);
				break;
			case HandsClick.PutBack:
				aimedStandSlot.Stand.PutLiftedBack();
				break;
			case HandsClick.ReadNote:
				aimedNotePickup.Take();
				HoldNoteUp();
				break;
			}
		}

		// [recovered]
		private bool TryFindAimedTicketScanner(out TicketScanner ticketScanner)
		{
			ticketScanner = null;
			return Physics.Raycast(AimRay, out RaycastHit hit, config.SendReach, config.ReachMask) && hit.collider.TryGetComponent(out ticketScanner);
		}

		// [recovered]
		private bool TryFindAimedKeypadKey(out VaultKeypadKey key)
		{
			key = null;
			return Physics.Raycast(AimRay, out RaycastHit hit, config.Reach, config.ReachMask) && hit.collider.TryGetComponent(out key) && key.IsPressable;
		}

		// [recovered]
		private bool TryFindAimedStandSlot(out CodeStandSlot slot)
		{
			slot = null;
			return Physics.Raycast(AimRay, out RaycastHit hit, config.Reach, config.ReachMask) && hit.collider.TryGetComponent(out slot);
		}

		// [recovered]
		private bool TryFindAimedNotePickup(out StoryNotePickup pickup)
		{
			pickup = null;
			return Physics.Raycast(AimRay, out RaycastHit hit, config.Reach, config.ReachMask) && hit.collider.TryGetComponent(out pickup) && !pickup.IsTaken;
		}

		// [recovered]
		private bool TryFindAimedFoilPanel(out FoilPanel panel)
		{
			if (Physics.Raycast(AimRay, out RaycastHit hit, config.Reach, config.ReachMask) && hit.collider.TryGetComponent(out panel) && panel.IsScratchable)
			{
				return true;
			}
			panel = null;
			return false;
		}

		// [recovered]
		private bool TryFindAimedClickTarget(out HandsClickTarget target)
		{
			if (Physics.Raycast(AimRay, out RaycastHit hit, config.Reach, config.ReachMask) && hit.collider.TryGetComponent(out target) && target.IsClickable)
			{
				return true;
			}
			target = null;
			return false;
		}

		// [recovered]
		private bool TryFindAimedPileTicket(out PileTicket card)
		{
			card = null;
			return Physics.Raycast(AimRay, out RaycastHit hit, config.Reach, config.ReachMask) && hit.collider.TryGetComponent(out card);
		}

		// [recovered]
		private bool TryFindTicketInReach(out Ticket ticket)
		{
			ticket = null;
			if (Physics.Raycast(AimRay, out RaycastHit hit, config.Reach, config.ReachMask) && hit.collider.TryGetComponent(out ticket))
			{
				return true;
			}
			return TryFindTicketNearAim(out ticket);
		}

		// [recovered]
		private bool TryFindAimedTicket(out Ticket ticket)
		{
			ticket = null;
			return Physics.Raycast(AimRay, out RaycastHit hit, config.Reach, config.ReachMask) && hit.collider.TryGetComponent(out ticket);
		}

		// [recovered:inferred] sphere-cast layer mask and the "closest to aim" metric (distance of bounds centre from the ray) were unresolved
		private bool TryFindTicketNearAim(out Ticket ticket)
		{
			ticket = null;
			Ray aimRay = AimRay;
			int count = Physics.SphereCastNonAlloc(aimRay, config.AimTolerance, nearAimHits, config.Reach, config.ReachMask);
			float bestDistance = float.MaxValue;
			for (int i = 0; i < count; i++)
			{
				Collider collider = nearAimHits[i].collider;
				if (collider.TryGetComponent(out Ticket candidate) && IsInSight(collider))
				{
					Vector3 toCenter = collider.bounds.center - aimRay.origin;
					float distance = Vector3.Cross(aimRay.direction, toCenter).magnitude;
					if (distance < bestDistance)
					{
						ticket = candidate;
						bestDistance = distance;
					}
				}
			}
			return ticket != null;
		}

		// [recovered]
		private bool IsInSight(Collider target)
		{
			Vector3 from = head.position;
			Vector3 to = target.bounds.center;
			if (!Physics.Linecast(from, to, out RaycastHit hit, config.ReachMask))
			{
				return true;
			}
			return hit.collider == target;
		}

		// [recovered]
		private HandsClick GetSendClick(TicketScanner ticketScanner)
		{
			if (stack.IsEmpty)
			{
				return HandsClick.RefusedNoTickets;
			}
			if (!stack.HasPrizeTicket)
			{
				return HandsClick.RefusedNotAPrize;
			}
			if (IsWholeStackBought)
			{
				return FindStackSendTargets(ticketScanner) ? HandsClick.SendStack : HandsClick.RefusedScannerFull;
			}
			return ticketScanner.HasRoom ? HandsClick.Send : HandsClick.RefusedScannerFull;
		}

		// [recovered] aimed scanner first, then every other scanner with room in send reach, nearest first
		private bool FindStackSendTargets(TicketScanner aimedTicketScanner)
		{
			stackSendTargets.Clear();
			if (aimedTicketScanner.HasRoom)
			{
				stackSendTargets.Add(aimedTicketScanner);
			}
			int firstIndex = stackSendTargets.Count;
			Vector3 headPosition = head.position;
			int count = Physics.OverlapSphereNonAlloc(headPosition, config.SendReach, collidersInSendReach, config.ReachMask);
			for (int i = 0; i < count && i < collidersInSendReach.Length; i++)
			{
				if (collidersInSendReach[i].TryGetComponent(out TicketScanner ticketScanner) && ticketScanner.HasRoom && !stackSendTargets.Contains(ticketScanner))
				{
					InsertByDistance(ticketScanner, headPosition, firstIndex);
				}
			}
			return stackSendTargets.Count > 0;
		}

		// [recovered]
		private void InsertByDistance(TicketScanner ticketScanner, Vector3 headPosition, int firstIndex)
		{
			float sqrDistance = GetSqrDistance(ticketScanner, headPosition);
			int index = firstIndex;
			while (index < stackSendTargets.Count && !(sqrDistance < GetSqrDistance(stackSendTargets[index], headPosition)))
			{
				index++;
			}
			stackSendTargets.Insert(index, ticketScanner);
		}

		// [recovered]
		private static float GetSqrDistance(TicketScanner ticketScanner, Vector3 point)
		{
			return (ticketScanner.transform.position - point).sqrMagnitude;
		}

		// [recovered]
		private HandsClick GetStandClick(CodeStandSlot slot)
		{
			CodeStand stand = slot.Stand;
			if (stand.IsTicketLifted)
			{
				if (slot != stand.LiftedSlot)
				{
					return slot.IsTaken ? HandsClick.Swap : HandsClick.MoveHere;
				}
				return HandsClick.PutBack;
			}
			if (slot.IsTaken)
			{
				return HandsClick.Lift;
			}
			return stack.HasCodeTicket ? HandsClick.Place : HandsClick.RefusedNoCodeTicket;
		}

		// [recovered]
		private HandsClick GetTakeClick(Ticket ticket)
		{
			if (FreeCarryRoom <= 0)
			{
				return HandsClick.RefusedHandsFull;
			}
			return ticket.ScratchSurface.IsRevealed ? HandsClick.Stash : HandsClick.PickUp;
		}

		// [recovered]
		public void RestoreHeldTicket(Ticket ticket)
		{
			if (heldTicket == null)
			{
				ticket.PlaceAt(inspectPoint.position, inspectPoint.rotation);
				HoldUp(ticket);
			}
			else
			{
				HoldWaiting(ticket);
			}
		}

		// [recovered]
		public void CollectTicketsInHand(List<Ticket> tickets)
		{
			tickets.Clear();
			if (heldTicket != null)
			{
				tickets.Add(heldTicket);
			}
			tickets.AddRange(fannedTickets);
			tickets.AddRange(waitingTickets);
		}

		// [recovered]
		public void RestoreStackedTicket(Ticket ticket)
		{
			ticket.PlaceAt(stack.transform.position, stack.transform.rotation);
			stack.Push(ticket);
			RefreshStackCounter();
		}

		// [recovered]
		public void RestoreDroppedTicket(Ticket ticket, Vector3 position, Quaternion rotation)
		{
			ticket.DropAt(position, rotation, characterController);
		}

		// [recovered]
		public void DropInFront(Ticket ticket)
		{
			ticket.DropAt(inspectPoint.position, inspectPoint.rotation, characterController);
		}

		// [recovered] (sound/shake ids inferred: constants lost)
		private void SendTopTicketTo(TicketScanner ticketScanner)
		{
			Ticket ticket = stack.TakeTopPrizeTicket();
			ticketScanner.Accept(ticket);
			audioService.PlayAt(SoundId.TicketSent, stack.transform.position);
			RefreshStackCounter();
			m_OnSentTickets?.Invoke(1);
			cameraService.PlayShake(CameraShakeId.TicketSent);
		}

		// [recovered] (sound/shake ids inferred: constants lost)
		private void SendWholeStack()
		{
			int sentCount = 0;
			for (int i = 0; i < stackSendTargets.Count && stack.HasPrizeTicket; i++)
			{
				TicketScanner ticketScanner = stackSendTargets[i];
				while (ticketScanner.HasRoom && stack.HasPrizeTicket)
				{
					ticketScanner.Accept(stack.TakeTopPrizeTicket());
					sentCount++;
				}
			}
			audioService.PlayAt(SoundId.TicketSent, stack.transform.position);
			RefreshStackCounter();
			m_OnSentTickets?.Invoke(sentCount);
			if (sentCount > 0)
			{
				cameraService.PlayShake(CameraShakeId.TicketStackSent);
			}
		}

		// [recovered]
		private void PlaceTopCodeTicketIn(CodeStandSlot slot)
		{
			CodeStand stand = slot.Stand;
			Ticket ticket = stack.TakeTopCodeTicket();
			stand.Place(ticket, slot);
			RefreshStackCounter();
		}

		// [recovered:inferred] handful count = min(HandfulSize, FreeCarryRoom) (comparison partly garbled)
		private void TakeFromPile(PileTicket card)
		{
			int takeCount = Mathf.Min(HandfulSize, FreeCarryRoom);
			if (takeCount > 1)
			{
				card.FindOpenCardsBeside(takeCount - 1, config.HandfulReach, cardsBeside);
			}
			else
			{
				cardsBeside.Clear();
			}
			takenTickets.Clear();
			takenTickets.Add(TakeOffPile(card));
			for (int i = 0; i < cardsBeside.Count; i++)
			{
				takenTickets.Add(TakeOffPile(cardsBeside[i]));
			}
			BringCodeTicketToFront(takenTickets);
			m_OnTookFromPile?.Invoke();
			PickUp(takenTickets[0], takenTickets.Count > 1 ? CameraShakeId.HandfulTaken : CameraShakeId.TicketTakenFromPile);
			if (IsFanBought)
			{
				FanOut(takenTickets);
				return;
			}
			for (int j = 1; j < takenTickets.Count; j++)
			{
				HoldWaiting(takenTickets[j]);
			}
		}

		// [recovered]
		private static void BringCodeTicketToFront(List<Ticket> tickets)
		{
			for (int i = 1; i < tickets.Count; i++)
			{
				if (tickets[i].IsCodeTicket)
				{
					Ticket first = tickets[0];
					tickets[0] = tickets[i];
					tickets[i] = first;
					break;
				}
			}
		}

		// [recovered] (streak breaker getters/counting were inlined in the original)
		private Ticket TakeOffPile(PileTicket card)
		{
			Ticket ticket;
			if (forcedNextTier.HasValue)
			{
				ticket = card.Pile.TakeTicketOfTier(card, characterController, forcedNextTier.Value);
			}
			else
			{
				ticket = card.Pile.TakeTicket(card, characterController, streakBreaker.LowestTier);
			}
			forcedNextTier = null;
			streakBreaker.CountTakenTicket(ticket);
			return ticket;
		}

		// [recovered:inferred] slot order (-1, +1, -2, +2, ...) and width clamp are faithful; exact local offset/rotation axes inferred
		private void FanOut(List<Ticket> tickets)
		{
			float scale = 1f;
			if (tickets.Count > 1)
			{
				float width = (tickets.Count - 1) * fanSpacing;
				scale = Mathf.Min(1f, fanMaxWidth / width);
			}
			for (int i = 1; i < tickets.Count; i++)
			{
				int half = (i + 1) / 2;
				int slot = (i % 2 == 1) ? -half : half;
				Ticket ticket = tickets[i];
				fannedTickets.Add(ticket);
				Vector3 localPosition = new Vector3(slot * fanSpacing * scale, 0f, Mathf.Abs(slot) * fanDepth);
				Quaternion localRotation = Quaternion.Euler(0f, 0f, -slot * fanAngle * scale);
				ticket.PickUp(inspectPoint, localPosition, localRotation);
				foreground.Show(ticket.gameObject, this);
			}
		}

		// [recovered:inferred] stow offset (stacked by waitingSpacing along local up) inferred
		private void HoldWaiting(Ticket ticket)
		{
			ticket.Stow(handfulHold, Vector3.up * (waitingTickets.Count * waitingSpacing), Quaternion.identity, waitingSettleDuration);
			waitingTickets.Add(ticket);
			RefreshStackCounter();
		}

		// [recovered]
		private void BringUpNextWaitingTicket()
		{
			if (waitingTickets.Count != 0)
			{
				Ticket ticket = waitingTickets[0];
				waitingTickets.RemoveAt(0);
				PickUp(ticket);
			}
		}

		// [recovered]
		private void RevealFannedTicketsInTurn()
		{
			if (!heldTicket.ScratchSurface.IsRevealed)
			{
				return;
			}
			for (int i = 0; i < fannedTickets.Count && !(Time.time < nextFanRevealTime); i++)
			{
				Ticket ticket = fannedTickets[i];
				if (!ticket.ScratchSurface.IsRevealed)
				{
					ticket.ScratchSurface.Reveal();
					m_OnTicketRevealed?.Invoke(ticket);
					nextFanRevealTime += config.FanRevealInterval;
				}
			}
		}

		// [recovered]
		private bool AreFannedTicketsRevealed()
		{
			for (int i = 0; i < fannedTickets.Count; i++)
			{
				if (!fannedTickets[i].ScratchSurface.IsRevealed)
				{
					return false;
				}
			}
			return true;
		}

		// [recovered:inferred] upgrade id of the GetLevel call unresolved; QuickFingers assumed
		private bool IsTimeToStashByItself()
		{
			if (upgradesService.GetLevel(UpgradeId.QuickFingers) > 0 && heldTicketRevealFrame < Time.frameCount && AreFannedTicketsRevealed())
			{
				return !(Time.time < stashByItselfTime);
			}
			return false;
		}

		// [recovered] (sound id inferred: constant lost)
		private void PickUp(Ticket ticket, CameraShakeId shake = CameraShakeId.TicketPickedUp)
		{
			HoldUp(ticket);
			audioService.PlayAttached(SoundId.TicketPickedUp, ticket.transform);
			cameraService.PlayShake(shake);
		}

		// [recovered]
		private void HoldUp(Ticket ticket)
		{
			ForgetAimedTarget();
			PutToolAwayFromFoilPanel();
			isDroppingFromPocket = false;
			heldTicket = ticket;
			heldTicketRevealFrame = ticket.ScratchSurface.IsRevealed ? int.MinValue : int.MaxValue;
			ticket.ScratchSurface.OnRevealed += RememberHeldTicketRevealFrame;
			ticket.PickUp(inspectPoint);
			foreground.Show(ticket.gameObject, this);
			player.Movement.DisableMoveInput();
			player.Look.DisableLookInput();
			depthOfField.Show(this);
			scratchTool.StartScratching(ticket.ScratchSurface);
		}

		// [recovered]
		private void RememberHeldTicketRevealFrame()
		{
			heldTicketRevealFrame = Time.frameCount;
			nextFanRevealTime = Time.time + config.FanRevealInterval;
			stashByItselfTime = Time.time + config.HandfulStashDelay + fannedTickets.Count * config.FanRevealInterval;
			m_OnTicketRevealed?.Invoke(heldTicket);
		}

		// [recovered] (sound/shake ids inferred: constants lost)
		private void DropHeldTickets()
		{
			Ticket ticket = heldTicket;
			ReleaseHeldTicket();
			ticket.Drop(characterController);
			for (int i = 0; i < fannedTickets.Count; i++)
			{
				fannedTickets[i].Drop(characterController);
			}
			ReleaseFannedTickets();
			audioService.PlayAt(SoundId.TicketDropped, ticket.transform.position);
			cameraService.PlayShake(CameraShakeId.TicketDropped);
			BringUpNextWaitingTicket();
		}

		// [recovered] (sound/shake ids inferred: constants lost)
		private void DropTopPocketTicket()
		{
			Ticket ticket = stack.TakeTopPrizeTicket();
			ticket.Drop(characterController);
			audioService.PlayAt(SoundId.TicketDropped, ticket.transform.position);
			cameraService.PlayShake(CameraShakeId.TicketDropped);
			RefreshStackCounter();
		}

		// [recovered] (sound/shake ids inferred: constants lost)
		private void StashHeldTickets()
		{
			Ticket ticket = heldTicket;
			ReleaseHeldTicket();
			stack.Push(ticket);
			for (int i = 0; i < fannedTickets.Count; i++)
			{
				stack.Push(fannedTickets[i]);
			}
			ReleaseFannedTickets();
			audioService.PlayAt(SoundId.TicketStashed, stack.transform.position);
			cameraService.PlayShake(CameraShakeId.TicketStashed);
			BringUpNextWaitingTicket();
			RefreshStackCounter();
		}

		// [recovered]
		private void ReleaseHeldTicket()
		{
			scratchTool.StopScratching();
			heldTicket.ScratchSurface.OnRevealed -= RememberHeldTicketRevealFrame;
			foreground.Hide(heldTicket.gameObject, this);
			heldTicket = null;
			player.Movement.EnableMoveInput();
			player.Look.EnableLookInput();
			depthOfField.Hide(this);
		}

		// [recovered]
		private void ReleaseFannedTickets()
		{
			for (int i = 0; i < fannedTickets.Count; i++)
			{
				foreground.Hide(fannedTickets[i].gameObject, this);
			}
			fannedTickets.Clear();
		}

		// [recovered] (sound/shake ids inferred: constants lost)
		private void Stash(Ticket ticket)
		{
			stack.Push(ticket);
			audioService.PlayAt(SoundId.TicketStashed, stack.transform.position);
			cameraService.PlayShake(CameraShakeId.TicketStashed);
			RefreshStackCounter();
		}

		// [recovered]
		private void RefuseStackAction()
		{
			uiService.HUD.TicketStackCounter.Pulse();
			PlayRefusal();
		}

		// [recovered]
		private void RefuseFullTicketScanner(TicketScanner ticketScanner)
		{
			ticketScanner.PulseQueue();
			PlayRefusal();
		}

		// [recovered:inferred] sound id, shake id and the vibration method were unresolved
		private void PlayRefusal()
		{
			audioService.PlayAtListener(SoundId.Error);
			cameraService.PlayShake(CameraShakeId.ActionRefused);
			vibrationsService.TriggerFailure();
		}

		// [recovered]
		private void RefreshStackCounterForCapacity(UpgradeRank rank)
		{
			if (rank.Id == UpgradeId.CarryCapacity)
			{
				RefreshStackCounter();
			}
		}

		// [recovered]
		private void RefreshStackCounter()
		{
			uiService.HUD.TicketStackCounter.Show(stack.Count, CarryCapacity, waitingTickets.Count);
		}

		// [recovered]
		public void ForceNextTicketTier(TicketTierId tier)
		{
			forcedNextTier = tier;
		}

		// [recovered]
		public void StartDrainingPiles(int ticketsPerFrame, float reach)
		{
			drainReach = reach;
			drainTicketsPerFrame = ticketsPerFrame;
		}

		// [recovered]
		public void StopDrainingPiles()
		{
			drainTicketsPerFrame = 0;
		}

		// [recovered]
		public void StackTicket(Ticket ticket)
		{
			ticket.Drape.Straighten(0f, Ease.Linear);
			ticket.PlaceAt(stack.transform.position, stack.transform.rotation);
			stack.Push(ticket);
			RefreshStackCounter();
			RefreshStackCounter();
		}

		// [recovered]
		public void RevealTicketsInHand()
		{
			CollectTicketsInHand(takenTickets);
			for (int i = 0; i < takenTickets.Count; i++)
			{
				if (!takenTickets[i].ScratchSurface.IsRevealed)
				{
					takenTickets[i].ScratchSurface.Reveal();
				}
			}
			takenTickets.Clear();
		}

		// [recovered]
		public void LetGoOfPrizeTickets(List<Ticket> prizeTickets)
		{
			List<Ticket> inHand = new List<Ticket>();
			CollectTicketsInHand(inHand);
			if (heldTicket != null)
			{
				ReleaseHeldTicket();
			}
			ReleaseFannedTickets();
			waitingTickets.Clear();
			prizeTickets.Clear();
			while (stack.HasPrizeTicket)
			{
				prizeTickets.Add(stack.TakeTopPrizeTicket());
			}
			for (int i = 0; i < inHand.Count; i++)
			{
				Ticket ticket = inHand[i];
				if (ticket.IsCodeTicket)
				{
					if (!IsHoldingTicket)
					{
						HoldUp(ticket);
					}
					else
					{
						HoldWaiting(ticket);
					}
				}
				else
				{
					prizeTickets.Add(ticket);
				}
			}
			RefreshStackCounter();
		}
	}
}
