using System.Collections.Generic;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.TicketPiles
{
	[RequireComponent(typeof(BoxCollider))]
	public class PileTicket : MonoBehaviour
	{
		private const float SupportCastInset = 0.001f;

		private const float HandfulCoverHeight = 0.5f;

		private static readonly Collider[] Neighbours = new Collider[128]; // [recovered]

		private static readonly Collider[] NearbyColliders = new Collider[4096]; // [recovered]

		private static readonly List<PileTicket> NearbyCards = new List<PileTicket>(); // [recovered]

		[SerializeField]
		private float releaseShift = 0.02f; // [recovered]

		[SerializeField]
		private float maxAwakeTime = 5f; // [recovered]

		[SerializeField]
		private float slowSpeed = 0.05f; // [recovered]

		[SerializeField]
		private float hardCapTime = 15f; // [recovered]

		[SerializeField]
		private float maxDepenetrationSpeed = 0.5f; // [recovered]

		[SerializeField]
		private float contactMargin = 0.01f; // [recovered]

		[SerializeField]
		private float supportReach = 0.02f; // [recovered]

		private BoxCollider box;

		private MeshRenderer modelRenderer;

		private Rigidbody body;

		private TicketPile pile;

		private TicketPileCascade cascade;

		private bool hasReleasedCardsAbove;

		private Vector3 wakePosition;

		private Quaternion wakeRotation;

		private float awakeSince;

		[field: SerializeField]
		public Ticket TicketPrefab { get; private set; }

		[field: SerializeField]
		public Transform Model { get; private set; }

		public int Index { get; internal set; }

		public bool IsAwake => body != null; // [recovered]

		public bool IsCarried { get; private set; }

		public bool IsKnockedLooseByTake => cascade != null && cascade.IsFromTake; // [recovered]

		// [recovered]
		public TicketPile Pile
		{
			get
			{
				if ((bool)pile)
				{
					return pile;
				}
				return pile = GetComponentInParent<TicketPile>();
			}
		}

		public BoxCollider Collider => Box; // [recovered]

		public Vector3 Centre => transform.TransformPoint(Box.center); // [recovered]

		// [recovered]
		private BoxCollider Box
		{
			get
			{
				if ((bool)box)
				{
					return box;
				}
				return box = GetComponent<BoxCollider>();
			}
		}

		// [recovered]
		private MeshRenderer ModelRenderer
		{
			get
			{
				if ((bool)modelRenderer)
				{
					return modelRenderer;
				}
				return modelRenderer = Model.GetComponent<MeshRenderer>();
			}
		}

		// [recovered]
		private float HalfDiagonal
		{
			get
			{
				Vector3 size = Box.size;
				return Mathf.Sqrt(size.x * size.x + size.z * size.z) * 0.5f;
			}
		}

		// [recovered] cards only tick while awake (Wake enables, Freeze disables).
		private void Awake()
		{
			enabled = false;
		}

		// [recovered] HasFallenOutOfRoom / FreezeWhereItWoke / ReleaseCardsAboveOnceMoved / FreezeOnceSettled inlined.
		private void FixedUpdate()
		{
			if (HasFallenOutOfRoom())
			{
				FreezeWhereItWoke();
				return;
			}
			ReleaseCardsAboveOnceMoved();
			FreezeOnceSettled();
		}

		// [recovered]
		public void Wake(TicketPileCascade takeCascade)
		{
			if (body == null && !IsCarried && takeCascade.TryUseWake())
			{
				cascade = takeCascade;
				AttachBody();
				wakePosition = body.position;
				wakeRotation = body.rotation;
				hasReleasedCardsAbove = false;
				awakeSince = Time.time;
				IgnoreCascadeColliders();
				enabled = true;
				Pile.RememberMoved(this);
			}
		}

		// [recovered] TicketPile.RememberMoved inlined (moved + moving + OnCardWoken).
		public void Lift()
		{
			IsCarried = true;
			Pile.RememberMoved(this);
		}

		// [recovered] TicketPile.ReportFrozen inlined when the card could not wake.
		public void PutDown(TicketPileCascade settling)
		{
			IsCarried = false;
			Wake(settling);
			if (body == null)
			{
				Pile.ReportFrozen(this);
			}
		}

		// [recovered] RestoreCascadeColliders and DetachBody inlined. The Cpp2IL output clears `cascade` before passing it
		// on; the cascade is kept in a local so the neighbour wakes keep counting against it (Wake(null) would throw).
		public void Freeze()
		{
			if (body == null)
			{
				return;
			}
			RestoreCascadeColliders();
			Vector3 position = body.position;
			Quaternion rotation = body.rotation;
			transform.SetPositionAndRotation(position, rotation);
			DestroyImmediate(body);
			body = null;
			enabled = false;
			TicketPileCascade settledCascade = cascade;
			cascade = null;
			WakeUnsupportedNeighbours(position, rotation, settledCascade);
			Pile.ReportFrozen(this);
		}

		// [recovered]
		public void ApplyDrapeSlot(uint userValue)
		{
			ModelRenderer.SetShaderUserValue(userValue);
		}

		// [recovered] the card is taken away: cards on it and unsupported neighbours fall.
		public void Remove(TicketPileCascade takeCascade)
		{
			Vector3 position = body != null ? body.position : transform.position;
			Quaternion rotation = body != null ? body.rotation : transform.rotation;
			List<PileTicket> cardsAbove = FindCardsRestingOn(position, rotation);
			gameObject.SetActive(false);
			for (int i = 0; i < cardsAbove.Count; i++)
			{
				cardsAbove[i].Wake(takeCascade);
			}
			WakeUnsupportedNeighbours(position, rotation, takeCascade);
			Destroy(gameObject);
		}

		// [recovered:inferred] ray from `height` above the centre straight down (length 2*height); query trigger mode lost (Ignore).
		public bool IsUncovered(float height, LayerMask coverMask)
		{
			Vector3 centre = transform.TransformPoint(Box.center);
			bool isHit = Physics.Raycast(centre + Vector3.up * height, Vector3.down, out RaycastHit hit, height + height, coverMask, QueryTriggerInteraction.Ignore);
			return isHit && hit.collider == Box;
		}

		// [recovered]
		public bool IsOpen()
		{
			if (body != null)
			{
				return false;
			}
			return IsUncovered(HandfulCoverHeight, 1 << gameObject.layer);
		}

		// [recovered]
		public void FindOpenCardsBeside(int count, float reach, List<PileTicket> cards)
		{
			FindCardsBeside(count, reach, isOpenOnly: true, cards);
		}

		// [recovered]
		public void FindAnyCardsBeside(int count, float reach, List<PileTicket> cards)
		{
			FindCardsBeside(count, reach, isOpenOnly: false, cards);
		}

		// [recovered:inferred] nearest-first pick of cards within `reach` of this card's centre (TakeNearest inlined);
		// the sphere radius and the awake filter operands were partly lost.
		private void FindCardsBeside(int count, float reach, bool isOpenOnly, List<PileTicket> cards)
		{
			cards.Clear();
			if (count <= 0)
			{
				return;
			}
			Vector3 centre = transform.TransformPoint(Box.center);
			NearbyCards.Clear();
			int layerMask = 1 << gameObject.layer;
			int hitCount = Physics.OverlapSphereNonAlloc(centre, reach, NearbyColliders, layerMask, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < hitCount; i++)
			{
				if (NearbyColliders[i].TryGetComponent(out PileTicket card) && card != this && (!isOpenOnly || !card.IsAwake))
				{
					NearbyCards.Add(card);
				}
			}
			while (cards.Count < count && NearbyCards.Count > 0)
			{
				PileTicket nearest = TakeNearest(NearbyCards, centre);
				if (isOpenOnly && !nearest.IsUncovered(HandfulCoverHeight, layerMask))
				{
					continue;
				}
				cards.Add(nearest);
			}
		}

		// [recovered:inferred] box cast down from the centre (box slightly inset so touching cards are not lost); cast
		// direction/extents lost in Cpp2IL.
		public bool IsSupported()
		{
			Vector3 centre = transform.TransformPoint(Box.center);
			Vector3 halfExtents = Box.size * 0.5f - Vector3.one * SupportCastInset;
			return Physics.BoxCast(centre, halfExtents, Vector3.down, transform.rotation, supportReach, 1 << gameObject.layer, QueryTriggerInteraction.Ignore);
		}

		// [recovered]
		internal bool CutsIntoAnotherCard(float depth)
		{
			Vector3 centre = transform.TransformPoint(Box.center);
			Vector3 halfExtents = Box.size * 0.5f;
			int hitCount = Physics.OverlapBoxNonAlloc(centre, halfExtents, Neighbours, transform.rotation, 1 << gameObject.layer, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < hitCount; i++)
			{
				Collider other = Neighbours[i];
				if (other == Box || !other.TryGetComponent(out PileTicket _))
				{
					continue;
				}
				if (Physics.ComputePenetration(Box, transform.position, transform.rotation, other, other.transform.position, other.transform.rotation, out Vector3 _, out float distance) && distance > depth)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered] body settings copied from the ticket prefab's Rigidbody.
		internal Rigidbody AttachBody()
		{
			Rigidbody template = TicketPrefab.GetComponent<Rigidbody>();
			body = gameObject.AddComponent<Rigidbody>();
			body.mass = template.mass;
			body.linearDamping = template.linearDamping;
			body.angularDamping = template.angularDamping;
			body.useGravity = template.useGravity;
			body.interpolation = template.interpolation;
			body.collisionDetectionMode = template.collisionDetectionMode;
			body.constraints = template.constraints;
			body.isKinematic = false;
			body.maxDepenetrationVelocity = maxDepenetrationSpeed;
			return body;
		}

		// [recovered]
		internal void DetachBody()
		{
			transform.SetPositionAndRotation(body.position, body.rotation);
			DestroyImmediate(body);
			body = null;
		}

		// [recovered]
		private bool HasFallenOutOfRoom()
		{
			return body.position.y < Pile.Room.FallenOutHeight;
		}

		// [recovered]
		private void FreezeWhereItWoke()
		{
			body.position = wakePosition;
			body.rotation = wakeRotation;
			Freeze();
		}

		// [recovered:inferred] the pose passed to FindCardsRestingOn was lost: the wake pose (where the cards above rest).
		private void ReleaseCardsAboveOnceMoved()
		{
			if (hasReleasedCardsAbove)
			{
				return;
			}
			if (DistanceMovedSinceWake() >= releaseShift)
			{
				hasReleasedCardsAbove = true;
				List<PileTicket> cardsAbove = FindCardsRestingOn(wakePosition, wakeRotation);
				for (int i = 0; i < cardsAbove.Count; i++)
				{
					cardsAbove[i].Wake(cascade);
				}
			}
		}

		// [recovered:inferred] branch structure garbled: freezes once asleep, once slow after maxAwakeTime, or at hardCapTime.
		private void FreezeOnceSettled()
		{
			float awakeTime = Time.time - awakeSince;
			bool isSlow = awakeTime >= maxAwakeTime && body.linearVelocity.magnitude < slowSpeed;
			if (body.IsSleeping() || isSlow || awakeTime >= hardCapTime)
			{
				Freeze();
			}
		}

		// [recovered:inferred] linear shift plus the arc the card's corner sweeps (HalfDiagonal * angle); how the two
		// were combined was lost, the sum is used.
		private float DistanceMovedSinceWake()
		{
			float shift = Vector3.Distance(body.position, wakePosition);
			float angle = Quaternion.Angle(wakeRotation, body.rotation);
			return shift + HalfDiagonal * (angle * Mathf.Deg2Rad);
		}

		// [recovered] swap-remove of the candidate nearest to `point`.
		private static PileTicket TakeNearest(List<PileTicket> candidates, Vector3 point)
		{
			int nearestIndex = 0;
			float nearestDistance = float.MaxValue;
			for (int i = 0; i < candidates.Count; i++)
			{
				float distance = (candidates[i].transform.TransformPoint(candidates[i].Box.center) - point).sqrMagnitude;
				if (distance < nearestDistance)
				{
					nearestDistance = distance;
					nearestIndex = i;
				}
			}
			PileTicket nearest = candidates[nearestIndex];
			candidates[nearestIndex] = candidates[candidates.Count - 1];
			candidates.RemoveAt(candidates.Count - 1);
			return nearest;
		}

		// [recovered] sleeping cards whose centre is above this card's top face.
		private List<PileTicket> FindCardsRestingOn(Vector3 position, Quaternion rotation)
		{
			List<PileTicket> cards = new List<PileTicket>();
			Vector3 centre = position + rotation * Box.center;
			int count = FindNeighbours(centre, rotation);
			for (int i = 0; i < count; i++)
			{
				if (Neighbours[i].TryGetComponent(out PileTicket card) && card != this && !card.IsAwake && card.Centre.y > centre.y + Box.size.y * 0.5f)
				{
					cards.Add(card);
				}
			}
			return cards;
		}

		// [recovered]
		private void WakeUnsupportedNeighbours(Vector3 position, Quaternion rotation, TicketPileCascade takeCascade)
		{
			Vector3 centre = position + rotation * Box.center;
			int count = FindNeighbours(centre, rotation);
			for (int i = 0; i < count; i++)
			{
				if (Neighbours[i].TryGetComponent(out PileTicket card) && card != this && !card.IsAwake && !card.IsSupported())
				{
					card.Wake(takeCascade);
				}
			}
		}

		// [recovered:inferred] box extents = half size grown by contactMargin (operands lost).
		private int FindNeighbours(Vector3 centre, Quaternion rotation)
		{
			Vector3 halfExtents = Box.size * 0.5f + Vector3.one * contactMargin;
			int count = Physics.OverlapBoxNonAlloc(centre, halfExtents, Neighbours, rotation, 1 << gameObject.layer, QueryTriggerInteraction.Ignore);
			if (count == Neighbours.Length)
			{
				Debug.LogError(name + " touches more colliders than its search holds, so some cards around it may not fall.", this);
			}
			return count;
		}

		// [recovered]
		private void IgnoreCascadeColliders()
		{
			SetIgnored(cascade.Taker, ignored: true);
			SetIgnored(Pile.Room.RiderColliders, ignored: true);
		}

		// [recovered]
		private void RestoreCascadeColliders()
		{
			SetIgnored(cascade.Taker, ignored: false);
			SetIgnored(Pile.Room.RiderColliders, ignored: false);
		}

		// [recovered]
		private void SetIgnored(IReadOnlyList<Collider> others, bool ignored)
		{
			for (int i = 0; i < others.Count; i++)
			{
				SetIgnored(others[i], ignored);
			}
		}

		// [recovered]
		private void SetIgnored(Collider other, bool ignored)
		{
			if (other != null && other.enabled && other.gameObject.activeInHierarchy)
			{
				Physics.IgnoreCollision(Box, other, ignored);
			}
		}
	}
}
