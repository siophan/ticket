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

		private readonly List<TicketPile> nearbyPiles = new List<TicketPile>(); // [recovered]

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

		// [recovered]
		public bool IsGlinting => glintingCard != null;

		// [recovered]
		private bool IsBought => upgradesService.GetLevel(UpgradeId.LuckyGlint) > 0;

		// [recovered]
		private Vector3 EyesPosition => cameraService.MainCamera.Camera.transform.position;

		// [recovered]
		public event Action OnGlintTaken
		{
			[CompilerGenerated]
			add
			{
				m_OnGlintTaken = (Action)Delegate.Combine(m_OnGlintTaken, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnGlintTaken = (Action)Delegate.Remove(m_OnGlintTaken, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IUpgradesService upgradesService, ICameraService cameraService, IConfigsProvider configsProvider)
		{
			this.upgradesService = upgradesService;
			this.cameraService = cameraService;
			config = configsProvider.GetConfig<LuckyGlintConfig>();
		}

		// [recovered]
		private void Awake()
		{
			room = GetComponent<TicketRoom>();
		}

		// [recovered]
		private void Start()
		{
			IReadOnlyList<TicketPile> piles = room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				piles[i].OnCardTaken += CountTakenCard;
				piles[i].OnCardFrozen += MoveGlintIfBuried;
				piles[i].OnCardFrozen += IncludeInPileBounds;
				piles[i].OnCardReturnedToCone += MoveGlintGoneInside;
			}
			if (room.IsRestored)
			{
				MeasurePiles();
			}
			else
			{
				room.OnRestored += MeasurePiles;
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			room.OnRestored -= MeasurePiles;
			IReadOnlyList<TicketPile> piles = room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				piles[i].OnCardTaken -= CountTakenCard;
				piles[i].OnCardFrozen -= MoveGlintIfBuried;
				piles[i].OnCardFrozen -= IncludeInPileBounds;
				piles[i].OnCardReturnedToCone -= MoveGlintGoneInside;
			}
		}

		// [recovered]
		private void MeasurePiles()
		{
			room.OnRestored -= MeasurePiles;
			IReadOnlyList<TicketPile> piles = room.Piles;
			pileBounds = new Bounds[piles.Count];
			for (int i = 0; i < piles.Count; i++)
			{
				pileBounds[i] = MeasurePile(piles[i]);
			}
		}

		// [recovered]
		private void IncludeInPileBounds(PileTicket card)
		{
			IReadOnlyList<TicketPile> piles = room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				if (piles[i] == card.Pile)
				{
					pileBounds[i].Encapsulate(card.transform.position);
				}
			}
		}

		// [recovered]
		private void Update()
		{
			if (!room.IsRestored || !IsBought)
			{
				return;
			}
			if (glintingCard != null)
			{
				MoveGlintLeftBehind();
			}
			else
			{
				GlintWhenDue();
			}
		}

		// [recovered]
		public TicketTierId GetLowestTier(PileTicket card)
		{
			if (IsGlintingOn(card))
			{
				return config.LowestTier;
			}
			return TicketTierId.Common;
		}

		// [recovered]
		public bool IsGlintingOn(PileTicket card)
		{
			if (glintingCard != null)
			{
				return card == glintingCard;
			}
			return false;
		}

		// [recovered]
		private void StartGlint(PileTicket card)
		{
			glintingCard = card;
			sparkle.Show(card.transform);
		}

		// [recovered]
		private void EndGlint()
		{
			glintingCard = null;
			sparkle.Hide();
		}

		// [recovered]
		private void CountTakenCard(PileTicket card, Ticket ticket)
		{
			if (card == glintingCard)
			{
				EndGlint();
				ticketsUntilNextGlint = config.TicketsBetweenGlints;
				m_OnGlintTaken?.Invoke();
			}
			else if (ticketsUntilNextGlint > 0)
			{
				ticketsUntilNextGlint--;
			}
		}

		// [recovered]
		private void MoveGlintLeftBehind()
		{
			float distance = Vector3.Distance(EyesPosition, glintingCard.transform.position);
			if (!(config.RelocateDistance >= distance))
			{
				EndGlint();
				GlintWhenDue();
			}
		}

		// [recovered]
		private void MoveGlintIfBuried(PileTicket card)
		{
			if (IsGlintingOn(card) && !IsOpen(card))
			{
				EndGlint();
				GlintWhenDue();
			}
		}

		// [recovered]
		private void MoveGlintGoneInside(PileTicket card)
		{
			if (!(card != glintingCard))
			{
				EndGlint();
				GlintWhenDue();
			}
		}

		// [recovered]
		private void GlintWhenDue()
		{
			if (ticketsUntilNextGlint > 0 || nextSearchTime > Time.time)
			{
				return;
			}
			if (!TryFindOpenCardNearPlayer(out PileTicket card))
			{
				nextSearchTime = Time.time + SearchRetryInterval;
				return;
			}
			StartGlint(card);
		}

		// [recovered] random sampling of SearchAttempts cards from the piles near the player
		private bool TryFindOpenCardNearPlayer(out PileTicket card)
		{
			card = null;
			Vector3 eyes = EyesPosition;
			CollectNearbyPiles(eyes);
			if (nearbyPiles.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < SearchAttempts; i++)
			{
				TicketPile pile = nearbyPiles[UnityEngine.Random.Range(0, nearbyPiles.Count)];
				PileTicket candidate = pile.GetCard(UnityEngine.Random.Range(0, pile.PlacedCardCount));
				if (!(candidate == null) && !candidate.IsAwake && IsInRange(candidate, eyes) && IsOpen(candidate) && IsInSight(candidate, eyes))
				{
					card = candidate;
					return true;
				}
			}
			return false;
		}

		// [recovered]
		private void CollectNearbyPiles(Vector3 eyes)
		{
			nearbyPiles.Clear();
			IReadOnlyList<TicketPile> piles = room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				if (pileBounds[i].SqrDistance(eyes) <= config.MaxDistance * config.MaxDistance)
				{
					nearbyPiles.Add(piles[i]);
				}
			}
		}

		// [recovered]
		private bool IsInRange(PileTicket card, Vector3 eyes)
		{
			float distance = Vector3.Distance(eyes, card.transform.position);
			if (distance >= config.MinDistance)
			{
				return config.MaxDistance >= distance;
			}
			return false;
		}

		// [recovered]
		private bool IsOpen(PileTicket card)
		{
			return card.IsUncovered(config.CoverCheckHeight, config.CoverMask);
		}

		// [recovered] ray from the eyes to the top face of the card; it must hit the card itself
		private bool IsInSight(PileTicket card, Vector3 eyes)
		{
			Vector3 target = card.Collider.bounds.center + card.transform.up * card.Collider.size.y;
			Vector3 direction = target - eyes;
			float distance = direction.magnitude;
			float maxDistance = distance + card.Collider.size.y;
			if (!Physics.Raycast(eyes, direction, out RaycastHit hit, maxDistance, config.CoverMask, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
			return hit.collider == card.Collider;
		}

		// [recovered]
		private static Bounds MeasurePile(TicketPile pile)
		{
			Bounds bounds = new Bounds(pile.transform.position, Vector3.zero);
			for (int i = 0; i < pile.PlacedCardCount; i++)
			{
				PileTicket card = pile.GetCard(i);
				if (card != null)
				{
					bounds.Encapsulate(card.transform.position);
				}
			}
			return bounds;
		}
	}
}
