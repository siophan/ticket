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
		private float bringUpDuration = 0.35f;

		[SerializeField]
		private Ease bringUpEase = Ease.OutCubic;

		[SerializeField]
		private float dropTumbleSpeed = 180f;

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

		// [recovered]
		public bool IsMovingIntoPlace => bringUp.IsActive();

		public int OriginPileId { get; private set; }

		public int OriginCardIndex { get; private set; }

		public int CodeFragmentIndex { get; private set; } = -1;

		// [recovered]
		public bool IsCodeTicket => CodeFragmentIndex != -1;

		// [recovered:inferred] foil area in ticket-local units; the ticket scale component (y) is a guess
		public float FoilArea
		{
			get
			{
				Vector2 foilWorldSize = ScratchSurface.FoilWorldSize;
				Vector3 lossyScale = base.transform.lossyScale;
				return Mathf.Abs(foilWorldSize.x) * Mathf.Abs(foilWorldSize.y) / Mathf.Abs(lossyScale.y * lossyScale.x);
			}
		}

		// [recovered]
		public TicketFlight Flight
		{
			get
			{
				if ((bool)flight)
				{
					return flight;
				}
				return flight = GetComponent<TicketFlight>();
			}
		}

		// [recovered]
		public TicketDrape Drape
		{
			get
			{
				if ((bool)drape)
				{
					return drape;
				}
				return drape = GetComponent<TicketDrape>();
			}
		}

		// [recovered]
		public TicketCovering Covering
		{
			get
			{
				if ((bool)covering)
				{
					return covering;
				}
				return covering = GetComponent<TicketCovering>();
			}
		}

		// [recovered]
		public TicketDetail Detail
		{
			get
			{
				if ((bool)detail)
				{
					return detail;
				}
				return detail = GetComponent<TicketDetail>();
			}
		}

		// [recovered]
		private void Awake()
		{
			body = GetComponent<Rigidbody>();
			boxCollider = GetComponent<BoxCollider>();
			freeInterpolation = body.interpolation;
			restingParent = base.transform.parent;
		}

		// [recovered]
		public void Initialize(TicketTierId tier, int originPileId, int originCardIndex)
		{
			Tier = tier;
			OriginPileId = originPileId;
			OriginCardIndex = originCardIndex;
		}

		// [recovered]
		public void CarryCodeFragment(int fragmentIndex)
		{
			CodeFragmentIndex = fragmentIndex;
			Print.gameObject.SetActive(false);
			ScratchSurface.CoverCode();
			CodePrint.Show(fragmentIndex);
		}

		// [recovered]
		public void PlaceAt(Vector3 position, Quaternion rotation)
		{
			base.transform.SetPositionAndRotation(position, rotation);
			body.position = position;
			body.rotation = rotation;
		}

		// [recovered]
		public void PickUp(Transform holdPoint)
		{
			IsHeld = true;
			boxCollider.enabled = false;
			MoveInto(holdPoint, Vector3.zero, Quaternion.identity, bringUpDuration);
			Detail.ShowDetail();
			Drape.Straighten(bringUpDuration, bringUpEase);
		}

		// [recovered]
		public void PickUp(Transform holdPoint, Vector3 localPosition, Quaternion localRotation)
		{
			IsHeld = true;
			boxCollider.enabled = false;
			MoveInto(holdPoint, localPosition, localRotation, bringUpDuration);
			Detail.ShowDetail();
			Drape.Straighten(bringUpDuration, bringUpEase);
		}

		// [recovered]
		public void Stow(Transform stack, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
		{
			IsHeld = false;
			boxCollider.enabled = false;
			MoveInto(stack, localPosition, localRotation, duration, onArrived);
			Detail.HideDetail();
		}

		// [recovered]
		public void Lay(Transform holder, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
		{
			IsHeld = false;
			boxCollider.enabled = false;
			MoveInto(holder, localPosition, localRotation, duration, onArrived);
			Detail.HideDetail();
		}

		// [recovered]
		public void RestIn(Transform holder)
		{
			IsHeld = false;
			KillBringUp();
			boxCollider.enabled = false;
			body.isKinematic = true;
			body.interpolation = RigidbodyInterpolation.None;
			base.transform.SetParent(holder, worldPositionStays: false);
			base.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
			Detail.HideDetail();
		}

		// [recovered]
		public void StopMoving()
		{
			KillBringUp();
		}

		// [recovered] tumble: random axis * dropTumbleSpeed (deg/s -> rad/s conversion [recovered:inferred])
		public void Drop(Collider holder)
		{
			IsHeld = false;
			KillBringUp();
			Detail.HideDetail();
			base.transform.SetParent(restingParent, worldPositionStays: true);
			CollideWithAllBut(holder);
			body.isKinematic = false;
			body.interpolation = freeInterpolation;
			body.linearVelocity = Vector3.zero;
			body.angularVelocity = Random.insideUnitSphere * (dropTumbleSpeed * Mathf.Deg2Rad);
		}

		// [recovered]
		public void DropAt(Vector3 position, Quaternion rotation, Collider formerHolder)
		{
			IsHeld = false;
			KillBringUp();
			Detail.HideDetail();
			base.transform.SetParent(restingParent, worldPositionStays: true);
			CollideWithAllBut(formerHolder);
			base.transform.SetPositionAndRotation(position, rotation);
			body.position = position;
			body.rotation = rotation;
			body.isKinematic = false;
			body.interpolation = freeInterpolation;
			body.linearVelocity = Vector3.zero;
			body.angularVelocity = Vector3.zero;
		}

		// [recovered]
		private void CollideWithAllBut(Collider holder)
		{
			boxCollider.enabled = true;
			Physics.IgnoreCollision(boxCollider, holder);
		}

		// [recovered] SetEase argument read as bringUpEase [recovered:inferred]
		private void MoveInto(Transform parent, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
		{
			body.isKinematic = true;
			body.interpolation = RigidbodyInterpolation.None;
			base.transform.SetParent(parent, worldPositionStays: true);
			KillBringUp();
			bringUp = DOTween.Sequence().Join(base.transform.DOLocalMove(localPosition, duration).SetEase(bringUpEase)).Join(base.transform.DOLocalRotateQuaternion(localRotation, duration).SetEase(bringUpEase)).SetLink(base.gameObject)
				.OnComplete(onArrived);
		}

		// [recovered]
		private void KillBringUp()
		{
			if (bringUp != null)
			{
				bringUp.Kill();
			}
		}
	}
}
