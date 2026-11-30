using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.LuckyGlints
{
	[RequireComponent(typeof(TicketRoom))]
	public class LuckyGlint : MonoBehaviour, IInjectable
	{
		private const int SearchAttempts = 400;

		private const float SearchRetryInterval = 2f;

		[SerializeField]
		private LuckyGlintSparkle sparkle;

		private readonly List<TicketPile> nearbyPiles;

		private IUpgradesService upgradesService;

		private ICameraService cameraService;

		private LuckyGlintConfig config;

		private TicketRoom room;

		private Bounds[] pileBounds;

		private PileTicket glintingCard;

		private int ticketsUntilNextGlint;

		private float nextSearchTime;

		[CompilerGenerated]
		private Action m_OnGlintTaken;

		public bool IsGlinting => false;

		private bool IsBought => false;

		private Vector3 EyesPosition => default;

		public event Action OnGlintTaken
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
		private void Construct(IUpgradesService upgradesService, ICameraService cameraService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void MeasurePiles()
		{
		}

		private void IncludeInPileBounds(PileTicket card)
		{
		}

		private void Update()
		{
		}

		public TicketTierId GetLowestTier(PileTicket card)
		{
			return TicketTierId.Common;
		}

		public bool IsGlintingOn(PileTicket card)
		{
			return false;
		}

		private void StartGlint(PileTicket card)
		{
		}

		private void EndGlint()
		{
		}

		private void CountTakenCard(PileTicket card, Ticket ticket)
		{
		}

		private void MoveGlintLeftBehind()
		{
		}

		private void MoveGlintIfBuried(PileTicket card)
		{
		}

		private void MoveGlintGoneInside(PileTicket card)
		{
		}

		private void GlintWhenDue()
		{
		}

		private bool TryFindOpenCardNearPlayer(out PileTicket card)
		{
			card = null;
			return false;
		}

		private void CollectNearbyPiles(Vector3 eyes)
		{
		}

		private bool IsInRange(PileTicket card, Vector3 eyes)
		{
			return false;
		}

		private bool IsOpen(PileTicket card)
		{
			return false;
		}

		private bool IsInSight(PileTicket card, Vector3 eyes)
		{
			return false;
		}

		private static Bounds MeasurePile(TicketPile pile)
		{
			return default;
		}
	}
}
