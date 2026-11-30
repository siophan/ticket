using System;
using System.Collections.Generic;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.TicketPiles
{
	[RequireComponent(typeof(TicketPileCore))]
	public class TicketPileCoreRefill : MonoBehaviour, IInjectable
	{
		private enum LookKind
		{
			Early,
			Late
		}

		private readonly struct BusyCell
		{
			public readonly float Until;

			public readonly int Repeats;

			// [recovered]
			public BusyCell(float until, int repeats)
			{
				Until = until;
				Repeats = repeats;
			}
		}

		private readonly struct Look
		{
			public readonly Vector3 LocalSpot;

			public readonly float Due;

			public readonly Vector2Int Cell;

			public readonly LookKind Kind;

			// [recovered]
			public Look(Vector3 localSpot, float due, Vector2Int cell, LookKind kind)
			{
				LocalSpot = localSpot;
				Due = due;
				Cell = cell;
				Kind = kind;
			}
		}

		private const float NearFace = 1.5f;

		private const float FirstLookDelay = 0.12f;

		private const float SecondLookDelay = 1.2f;

		private const float RayStart = 2.5f;

		private const float RaySpacing = 0.2f;

		private const float RayPastFace = 0.3f;

		private const float CellSize = 0.5f;

		private const float LayingGap = 0.004f;

		private const float NudgeStep = 0.01f;

		private const int Nudges = 12;

		private const float Tilt = 12f;

		private const float Turn = 15f;

		private const float SlideTurn = 10f;

		private const float MaxSlideTip = 40f;

		private const int HandfulColumns = 3;

		private const float HandfulSpacing = 0.8f;

		private const int MaxPushesPerFrame = 4;

		private const float RepeatWindow = 10f;

		private const int MaxRepeatDoublings = 6;

		private const int MaxLooksPerFrame = 64;

		private static readonly RaycastHit[] Hits = new RaycastHit[128]; // [recovered]

		private static readonly Collider[] Overlaps = new Collider[16]; // [recovered]

		[SerializeField]
		private PhysicsMaterial settlingGrip;

		private readonly List<Look> looks = new List<Look>();

		private readonly HashSet<PileTicket> grippingCards = new HashSet<PileTicket>();

		private readonly HashSet<(Vector2Int cell, LookKind kind)> pendingLooks = new HashSet<(Vector2Int cell, LookKind kind)>();

		private readonly Dictionary<Vector2Int, BusyCell> busyCells = new Dictionary<Vector2Int, BusyCell>();

		private TicketPileCoreConfig config;

		private TicketPileCore core;

		private TicketRoom room;

		private CharacterController player;

		private int pushesThisFrame;

		// [recovered]
		private CharacterController Player
		{
			get
			{
				if ((bool)player)
				{
					return player;
				}
				return player = room.PlayerHands.GetComponent<CharacterController>();
			}
		}

		// [recovered]
		private bool CanPushOut => core.HiddenCardCount > 0;

		public event Action<Vector3> OnPushedOut;

		[Inject]
		// [recovered]
		private void Construct(IConfigsProvider configsProvider)
		{
			config = configsProvider.GetConfig<TicketPileCoreConfig>();
		}

		// [recovered]
		private void Awake()
		{
			core = GetComponent<TicketPileCore>();
			room = GetComponentInParent<TicketRoom>();
		}

		// [recovered]
		private void Start()
		{
			IReadOnlyList<TicketPile> piles = room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				pile.OnCardTaken += LookAfterTake;
				pile.OnCardWoken += LookAfterFall;
				pile.OnCardFrozen += LetGoOfGrip;
				pile.OnCardReturnedToCone += LetGoOfGrip;
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			IReadOnlyList<TicketPile> piles = room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				pile.OnCardTaken -= LookAfterTake;
				pile.OnCardWoken -= LookAfterFall;
				pile.OnCardFrozen -= LetGoOfGrip;
				pile.OnCardReturnedToCone -= LetGoOfGrip;
			}
		}

		// [recovered]
		private void Update()
		{
			if (!room.IsRestored || core.IsSinking)
			{
				return;
			}
			if (core.HiddenCardCount > 0)
			{
				pushesThisFrame = 0;
				LookAtDueSpots();
				return;
			}
			looks.Clear();
			pendingLooks.Clear();
		}

		// [recovered] a take near the cone's face: look twice (soon and later) whether the face went bare.
		private void LookAfterTake(PileTicket card, Ticket ticket)
		{
			grippingCards.Remove(card);
			if (core.HiddenCardCount <= 0)
			{
				return;
			}
			if (core.TryFindFaceNear(card.Centre, out var facePoint, out _, out var distanceOut) && !(distanceOut > NearFace))
			{
				QueueLook(card.Centre, facePoint, FirstLookDelay, LookKind.Early);
				QueueLook(card.Centre, facePoint, SecondLookDelay, LookKind.Late);
			}
		}

		// [recovered]
		private void LookAfterFall(PileTicket card)
		{
			if (!card.IsKnockedLooseByTake || core.HiddenCardCount <= 0)
			{
				return;
			}
			if (core.TryFindFaceNear(card.Centre, out var facePoint, out _, out var distanceOut) && !(distanceOut > NearFace))
			{
				QueueLook(card.Centre, facePoint, SecondLookDelay, LookKind.Late);
			}
		}

		// [recovered]
		private void QueueLook(Vector3 spot, Vector3 face, float delay, LookKind kind)
		{
			Vector2Int cell = CellOf(face);
			if (pendingLooks.Add((cell, kind)))
			{
				looks.Add(new Look(transform.InverseTransformPoint(spot), Time.time + delay, cell, kind));
			}
		}

		// [recovered] (loop bookkeeping partly lost) newest first, capped per frame.
		private void LookAtDueSpots()
		{
			int looked = 0;
			for (int i = looks.Count - 1; i >= 0 && looked < MaxLooksPerFrame && pushesThisFrame < MaxPushesPerFrame; i--)
			{
				Look look = looks[i];
				if (look.Due > Time.time)
				{
					continue;
				}
				looks.RemoveAt(i);
				pendingLooks.Remove((look.Cell, look.Kind));
				looked++;
				Vector3 spot = transform.TransformPoint(look.LocalSpot);
				if (TryFindBareFace(spot, out var face))
				{
					PushOut(face);
				}
			}
		}

		// [recovered] 3x3 rays from outside onto the face: bare if enough of them reach the cone itself.
		private bool TryFindBareFace(Vector3 spot, out Vector3 face)
		{
			if (!core.TryFindFaceNear(spot, out face, out var outward, out _))
			{
				return false;
			}
			(Vector3 right, Vector3 up) = FaceAxes(face, outward);
			int bareRays = 0;
			for (int a = -1; a <= 1; a++)
			{
				for (int b = -1; b <= 1; b++)
				{
					Vector3 origin = face + outward * RayStart + right * ((float)a * RaySpacing) + up * ((float)b * RaySpacing);
					if (FindNearestCardOrCone(origin, -outward, RayStart + RayPastFace, out var nearest) && nearest.collider == core.ConeCollider)
					{
						bareRays++;
					}
				}
			}
			return bareRays >= config.BareRays;
		}

		// [recovered] makes a handful of hidden cards and slides them out of the bare face.
		private void PushOut(Vector3 near)
		{
			if (!core.TryFindFaceNear(near, out var face, out var outward, out _))
			{
				return;
			}
			Vector2Int cell = CellOf(face);
			int repeats = 0;
			if (busyCells.TryGetValue(cell, out var busy))
			{
				if (Time.time < busy.Until)
				{
					return;
				}
				if (RepeatWindow > Time.time - busy.Until)
				{
					repeats = Mathf.Min(busy.Repeats + 1, MaxRepeatDoublings);
				}
			}
			int count = Mathf.Min(config.PushedCardCount, core.HiddenCardCount);
			(Vector3 right, Vector3 up) = FaceAxes(face, outward);
			TicketPileCascade settling = new TicketPileCascade(Player, count * 2);
			Vector2 size = LyingSize(core.PileGivingOutNext);
			float busyFor = (float)count * config.PushInterval;
			int pushed = 0;
			for (int i = 0; i < count; i++)
			{
				Vector2 place = HandfulPlace(i, count, size) + UnityEngine.Random.insideUnitCircle * config.PushSpread;
				Vector3 spot = face + right * place.x + up * place.y;
				if (!core.TryFindFaceNear(spot, out var cardFace, out var cardOutward, out _))
				{
					continue;
				}
				(Vector3 _, Vector3 cardUp) = FaceAxes(cardFace, cardOutward);
				Quaternion rotation = LyingAlong(cardOutward, cardUp);
				TicketPile pile = core.PileGivingOutNext;
				Vector3 position = FindLayingPlace(cardFace, cardOutward);
				if (!TryMoveClearOfCards(pile, position, rotation, cardOutward, out var clearPosition))
				{
					continue;
				}
				PileTicket card = pile.MakeHiddenCard(clearPosition, rotation);
				Physics.SyncTransforms();
				float delay = (float)pushed * config.PushInterval;
				// [recovered:inferred] the length argument was lost; the card's lying length along the slope
				Vector3 start = FindSlideStart(clearPosition, cardUp, cardOutward, size.y);
				float duration = SlideIn(card, start, delay, settling);
				busyFor = Mathf.Max(busyFor, duration + delay);
				pushed++;
			}
			busyCells[cell] = new BusyCell(Time.time + (float)(1 << repeats) * busyFor, repeats);
			pushesThisFrame++;
			if (pushed > 0)
			{
				OnPushedOut?.Invoke(face);
			}
		}

		// [recovered] up the slope (short of the tip) and SlideDepth into the cone.
		private Vector3 FindSlideStart(Vector3 place, Vector3 up, Vector3 outward, float length)
		{
			Vector3 toTip = core.Tip - place;
			float roomToTip = Mathf.Max(0f, Vector3.Dot(up, toTip) - length * 0.5f);
			float distance = Mathf.Min(config.SlideDistance, roomToTip);
			Vector3 start = place + up * distance - outward * config.SlideDepth;
			if (core.TryFindFaceNear(start, out _, out _, out var distanceOut) && -config.SlideDepth > distanceOut)
			{
				start -= outward * (distanceOut + config.SlideDepth);
			}
			return start;
		}

		// [recovered] on top of the nearest card under the spot, else on the face itself.
		private Vector3 FindLayingPlace(Vector3 spot, Vector3 outward)
		{
			if (FindNearestCardOrCone(spot + outward * RayStart, -outward, RayStart + RayPastFace, out var nearest)
				&& !(nearest.collider == core.ConeCollider && nearest.distance >= RayStart))
			{
				return nearest.point + outward * LayingGap;
			}
			return spot + outward * LayingGap;
		}

		// [recovered:inferred] the layer mask was lost; config.SolidLayers used
		private bool FindNearestCardOrCone(Vector3 origin, Vector3 direction, float length, out RaycastHit nearest)
		{
			nearest = default;
			int count = Physics.RaycastNonAlloc(origin, direction, Hits, length, config.SolidLayers, QueryTriggerInteraction.Ignore);
			bool found = false;
			for (int i = 0; i < count; i++)
			{
				RaycastHit hit = Hits[i];
				if (found && hit.distance >= nearest.distance)
				{
					continue;
				}
				if (hit.collider == core.ConeCollider || hit.collider.TryGetComponent<PileTicket>(out _))
				{
					nearest = hit;
					found = true;
				}
			}
			return found;
		}

		// [recovered] nudges the new card outward until it no longer cuts into another card.
		private bool TryMoveClearOfCards(TicketPile pile, Vector3 position, Quaternion rotation, Vector3 outward, out Vector3 clearPosition)
		{
			BoxCollider box = pile.NextHiddenCard.Collider;
			Vector3 scale = pile.NextHiddenCardScale;
			Vector3 size = box.size;
			Vector3 halfSize = new Vector3(scale.x * size.x * 0.5f, scale.y * size.y * 0.5f, scale.z * size.z * 0.5f);
			Vector3 centreOffset = rotation * Vector3.Scale(box.center, scale);
			for (int i = 0; i < Nudges; i++)
			{
				if (!CutsIntoCard(position + centreOffset, halfSize, rotation))
				{
					break;
				}
				position += outward * NudgeStep;
			}
			clearPosition = position;
			return !CutsIntoCard(position + centreOffset, halfSize, rotation);
		}

		// [recovered:inferred] the layer mask was lost; config.SolidLayers used
		private bool CutsIntoCard(Vector3 centre, Vector3 halfSize, Quaternion rotation)
		{
			int count = Physics.OverlapBoxNonAlloc(centre, halfSize, Overlaps, rotation, config.SolidLayers, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < count; i++)
			{
				if (Overlaps[i].TryGetComponent<PileTicket>(out _))
				{
					return true;
				}
			}
			return false;
		}

		// [recovered] 3 columns, rows centred, cards 0.8 of a card apart.
		private static Vector2 HandfulPlace(int index, int count, Vector2 size)
		{
			int rows = Mathf.CeilToInt((float)count / 3f);
			int column = index % HandfulColumns;
			int row = index / HandfulColumns;
			return new Vector2(((float)column - 1f) * size.x * HandfulSpacing, ((float)row - (float)(rows - 1) * 0.5f) * size.y * HandfulSpacing);
		}

		// [recovered]
		private static Vector2 LyingSize(TicketPile pile)
		{
			Vector3 size = pile.NextHiddenCard.Collider.size;
			Vector3 scale = pile.NextHiddenCardScale;
			return new Vector2(size.x * scale.x, size.z * scale.z);
		}

		// [recovered] flat on the face, tilted up to Tilt about a random axis, turned up to Turn off the slope.
		private static Quaternion LyingAlong(Vector3 outward, Vector3 up)
		{
			Vector3 tiltAxis = Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), outward) * up;
			Vector3 normal = Quaternion.AngleAxis(UnityEngine.Random.Range(0f - Tilt, Tilt), tiltAxis) * outward;
			Quaternion turn = Quaternion.AngleAxis(UnityEngine.Random.Range(0f - Turn, Turn), normal);
			float sqrNormal = Vector3.Dot(normal, normal);
			Vector3 along = sqrNormal >= Mathf.Epsilon ? up - normal * (Vector3.Dot(up, normal) / sqrNormal) : up;
			return Quaternion.LookRotation(turn * along.normalized, normal);
		}

		// [recovered:inferred] tip/turn of the start pose partly lost; slides the model in from start
		// with constant acceleration, then puts the card down gripping.
		private float SlideIn(PileTicket card, Vector3 start, float delay, TicketPileCascade settling)
		{
			card.Lift();
			Transform model = card.Model;
			model.GetLocalPositionAndRotation(out var restPosition, out var restRotation);
			Vector3 offset = start - card.transform.position;
			Transform parent = model.parent;
			Vector3 travel = parent.InverseTransformDirection(-offset);
			Vector3 axis = restRotation * Vector3.up;
			Vector3 tipTo = travel - axis * Vector3.Dot(travel, axis);
			Quaternion tip = Quaternion.identity;
			Vector3 forward = restRotation * Vector3.forward;
			if (tipTo.sqrMagnitude > 1E-06f)
			{
				Quaternion full = Quaternion.FromToRotation(forward, travel);
				float angle = Quaternion.Angle(Quaternion.identity, full);
				tip = angle > 0f ? Quaternion.SlerpUnclamped(Quaternion.identity, full, Mathf.Min(1f, MaxSlideTip / angle)) : full;
			}
			else
			{
				axis = Vector3.up;
			}
			Quaternion turn = Quaternion.AngleAxis(UnityEngine.Random.Range(0f - SlideTurn, SlideTurn), axis);
			float duration = Mathf.Sqrt(2f * offset.magnitude / config.SlideAcceleration);
			Vector3 startPosition = parent.InverseTransformPoint(model.position + offset);
			model.SetLocalPositionAndRotation(startPosition, turn * tip * restRotation);
			DOTween.Sequence()
				.AppendInterval(delay)
				.Append(model.DOLocalMove(restPosition, duration).SetEase(Ease.InQuad))
				.Join(model.DOLocalRotateQuaternion(restRotation, duration).SetEase(Ease.InQuad))
				.OnComplete(() => Settle(card, settling))
				.SetLink(card.gameObject);
			return duration;
		}

		// [recovered]
		private void Settle(PileTicket card, TicketPileCascade settling)
		{
			card.Collider.sharedMaterial = settlingGrip;
			grippingCards.Add(card);
			card.PutDown(settling);
		}

		// [recovered]
		private void LetGoOfGrip(PileTicket card)
		{
			if (grippingCards.Remove(card))
			{
				card.Collider.sharedMaterial = null;
			}
		}

		// [recovered] (right, up the slope) on the face; near the top the cone axis gives the direction.
		private (Vector3, Vector3) FaceAxes(Vector3 face, Vector3 outward)
		{
			Vector3 right = Vector3.Cross(Vector3.up, outward);
			if (0.0001f > right.sqrMagnitude)
			{
				right = Vector3.Cross(outward, FromMiddle(face));
			}
			right = right.normalized;
			Vector3 up = Vector3.Cross(outward, right).normalized;
			return (right, up);
		}

		// [recovered] horizontal direction from the cone's axis to the point.
		private Vector3 FromMiddle(Vector3 point)
		{
			Vector3 local = transform.InverseTransformPoint(point);
			Vector3 flat = new Vector3(local.x, 0f, local.z);
			if (!(flat.sqrMagnitude > 1E-06f))
			{
				flat = Vector3.right;
			}
			return transform.TransformDirection(flat).normalized;
		}

		// [recovered] (arc length around the axis, height) in CellSize cells.
		private Vector2Int CellOf(Vector3 face)
		{
			Vector3 local = transform.InverseTransformPoint(face);
			float radius = (float)Math.Sqrt(local.z * local.z + local.x * local.x);
			float angle = Mathf.Atan2(local.z, local.x);
			return new Vector2Int((int)Math.Floor(angle * radius / CellSize), (int)Math.Floor(local.y / CellSize));
		}
	}
}
