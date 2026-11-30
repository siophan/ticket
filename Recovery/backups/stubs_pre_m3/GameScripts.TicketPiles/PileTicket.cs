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

		private static readonly Collider[] Neighbours;

		private static readonly Collider[] NearbyColliders;

		private static readonly List<PileTicket> NearbyCards;

		[SerializeField]
		private float releaseShift;

		[SerializeField]
		private float maxAwakeTime;

		[SerializeField]
		private float slowSpeed;

		[SerializeField]
		private float hardCapTime;

		[SerializeField]
		private float maxDepenetrationSpeed;

		[SerializeField]
		private float contactMargin;

		[SerializeField]
		private float supportReach;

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

		public bool IsAwake => false;

		public bool IsCarried { get; private set; }

		public bool IsKnockedLooseByTake => false;

		public TicketPile Pile => null;

		public BoxCollider Collider => null;

		public Vector3 Centre => default;

		private BoxCollider Box => null;

		private MeshRenderer ModelRenderer => null;

		private float HalfDiagonal => 0f;

		private void Awake()
		{
		}

		private void FixedUpdate()
		{
		}

		public void Wake(TicketPileCascade takeCascade)
		{
		}

		public void Lift()
		{
		}

		public void PutDown(TicketPileCascade settling)
		{
		}

		public void Freeze()
		{
		}

		public void ApplyDrapeSlot(uint userValue)
		{
		}

		public void Remove(TicketPileCascade takeCascade)
		{
		}

		public bool IsUncovered(float height, LayerMask coverMask)
		{
			return false;
		}

		public bool IsOpen()
		{
			return false;
		}

		public void FindOpenCardsBeside(int count, float reach, List<PileTicket> cards)
		{
		}

		public void FindAnyCardsBeside(int count, float reach, List<PileTicket> cards)
		{
		}

		private void FindCardsBeside(int count, float reach, bool isOpenOnly, List<PileTicket> cards)
		{
		}

		public bool IsSupported()
		{
			return false;
		}

		internal bool CutsIntoAnotherCard(float depth)
		{
			return false;
		}

		internal Rigidbody AttachBody()
		{
			return null;
		}

		internal void DetachBody()
		{
		}

		private bool HasFallenOutOfRoom()
		{
			return false;
		}

		private void FreezeWhereItWoke()
		{
		}

		private void ReleaseCardsAboveOnceMoved()
		{
		}

		private void FreezeOnceSettled()
		{
		}

		private float DistanceMovedSinceWake()
		{
			return 0f;
		}

		private static PileTicket TakeNearest(List<PileTicket> candidates, Vector3 point)
		{
			return null;
		}

		private List<PileTicket> FindCardsRestingOn(Vector3 position, Quaternion rotation)
		{
			return null;
		}

		private void WakeUnsupportedNeighbours(Vector3 position, Quaternion rotation, TicketPileCascade takeCascade)
		{
		}

		private int FindNeighbours(Vector3 centre, Quaternion rotation)
		{
			return 0;
		}

		private void IgnoreCascadeColliders()
		{
		}

		private void RestoreCascadeColliders()
		{
		}

		private void SetIgnored(IReadOnlyList<Collider> others, bool ignored)
		{
		}

		private void SetIgnored(Collider other, bool ignored)
		{
		}
	}
}
