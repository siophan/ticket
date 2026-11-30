using DG.Tweening;
using GameScripts.PaperDrape;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(BoxCollider))]
	[RequireComponent(typeof(TicketFlight))]
	[RequireComponent(typeof(TicketDrape))]
	[RequireComponent(typeof(TicketCovering))]
	[RequireComponent(typeof(TicketDetail))]
	public class Ticket : MonoBehaviour
	{
		private const int NoCodeFragment = -1;

		[SerializeField]
		private float bringUpDuration;

		[SerializeField]
		private Ease bringUpEase;

		[SerializeField]
		private float dropTumbleSpeed;

		private Rigidbody body;

		private BoxCollider boxCollider;

		private RigidbodyInterpolation freeInterpolation;

		private Transform restingParent;

		private Sequence bringUp;

		private TicketFlight flight;

		private TicketDrape drape;

		private TicketCovering covering;

		private TicketDetail detail;

		[field: SerializeField]
		public ScratchSurface ScratchSurface { get; private set; }

		[field: SerializeField]
		public TicketPrint Print { get; private set; }

		[field: SerializeField]
		public TicketCodePrint CodePrint { get; private set; }

		[field: SerializeField]
		public TicketTierId Tier { get; private set; }

		public bool IsHeld { get; private set; }

		public bool IsMovingIntoPlace => false;

		public int OriginPileId { get; private set; }

		public int OriginCardIndex { get; private set; }

		public int CodeFragmentIndex { get; private set; }

		public bool IsCodeTicket => false;

		public float FoilArea => 0f;

		public TicketFlight Flight => null;

		public TicketDrape Drape => null;

		public TicketCovering Covering => null;

		public TicketDetail Detail => null;

		private void Awake()
		{
		}

		public void Initialize(TicketTierId tier, int originPileId, int originCardIndex)
		{
		}

		public void CarryCodeFragment(int fragmentIndex)
		{
		}

		public void PlaceAt(Vector3 position, Quaternion rotation)
		{
		}

		public void PickUp(Transform holdPoint)
		{
		}

		public void PickUp(Transform holdPoint, Vector3 localPosition, Quaternion localRotation)
		{
		}

		public void Stow(Transform stack, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
		{
		}

		public void Lay(Transform holder, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
		{
		}

		public void RestIn(Transform holder)
		{
		}

		public void StopMoving()
		{
		}

		public void Drop(Collider holder)
		{
		}

		public void DropAt(Vector3 position, Quaternion rotation, Collider formerHolder)
		{
		}

		private void CollideWithAllBut(Collider holder)
		{
		}

		private void MoveInto(Transform parent, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
		{
		}

		private void KillBringUp()
		{
		}
	}
}
