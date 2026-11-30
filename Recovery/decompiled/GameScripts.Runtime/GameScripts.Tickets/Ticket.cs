using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.PaperDrape;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets;

public class Ticket : MonoBehaviour
{
	private const int NoCodeFragment = -1;

	private float bringUpDuration = 0.35f;

	private Ease bringUpEase = Ease.OutCubic;

	private float dropTumbleSpeed = 180f;

	private ScratchSurface ScratchSurface__BackingField;

	private TicketPrint Print__BackingField;

	private TicketCodePrint CodePrint__BackingField;

	private TicketTierId Tier__BackingField;

	private Rigidbody body;

	private BoxCollider boxCollider;

	private RigidbodyInterpolation freeInterpolation;

	private Transform restingParent;

	private Sequence bringUp;

	private TicketFlight flight;

	private TicketDrape drape;

	private TicketCovering covering;

	private TicketDetail detail;

	private bool IsHeld__BackingField;

	private int OriginPileId__BackingField;

	private int OriginCardIndex__BackingField;

	private int CodeFragmentIndex__BackingField = -1;

	public ScratchSurface ScratchSurface
	{
		get
		{
			return ScratchSurface__BackingField;
		}
		private set
		{
			ScratchSurface__BackingField = value;
		}
	}

	public TicketPrint Print
	{
		get
		{
			return Print__BackingField;
		}
		private set
		{
			Print__BackingField = value;
		}
	}

	public TicketCodePrint CodePrint
	{
		get
		{
			return CodePrint__BackingField;
		}
		private set
		{
			CodePrint__BackingField = value;
		}
	}

	public TicketTierId Tier
	{
		get
		{
			return Tier__BackingField;
		}
		private set
		{
			Tier__BackingField = value;
		}
	}

	public bool IsHeld
	{
		get
		{
			return IsHeld__BackingField;
		}
		private set
		{
			IsHeld__BackingField = value;
		}
	}

	public bool IsMovingIntoPlace => TweenExtensions.IsActive(bringUp);

	public int OriginPileId
	{
		get
		{
			return OriginPileId__BackingField;
		}
		private set
		{
			OriginPileId__BackingField = value;
		}
	}

	public int OriginCardIndex
	{
		get
		{
			return OriginCardIndex__BackingField;
		}
		private set
		{
			OriginCardIndex__BackingField = value;
		}
	}

	public int CodeFragmentIndex
	{
		get
		{
			return CodeFragmentIndex__BackingField;
		}
		private set
		{
			CodeFragmentIndex__BackingField = value;
		}
	}

	public bool IsCodeTicket
	{
		get
		{
			//IL_0010: Expected Obj, but got I4
			object obj = CodeFragmentIndex__BackingField - -1;
			bool flag = obj == null;
			return !flag;
		}
	}

	public float FoilArea
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected Obj, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected Obj, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected Obj, but got Unknown
			ScratchSurface scratchSurface = ScratchSurface__BackingField;
			float x = scratchSurface.foilArea.lossyScale.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj = x & 0;
			float y = scratchSurface.foilArea.lossyScale.y;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj2 = y & 0;
			Transform transform = base.transform;
			Vector3 lossyScale = transform.lossyScale;
			object obj3 = obj * obj2;
			object obj4 = default;
			float num = (float)obj4 * lossyScale.x;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj5 = num & 0;
			return (float)obj3 / (float)obj5;
		}
	}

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

	private void Awake()
	{
		Rigidbody component = GetComponent<Rigidbody>();
		body = component;
		BoxCollider component2 = GetComponent<BoxCollider>();
		boxCollider = component2;
		RigidbodyInterpolation interpolation = body.interpolation;
		freeInterpolation = interpolation;
		Transform transform = base.transform;
		Transform parent = transform.parent;
		restingParent = parent;
	}

	public void Initialize(TicketTierId tier, int originPileId, int originCardIndex)
	{
		Tier__BackingField = tier;
		OriginPileId__BackingField = originPileId;
		OriginCardIndex__BackingField = originCardIndex;
	}

	public void CarryCodeFragment(int fragmentIndex)
	{
		CodeFragmentIndex__BackingField = fragmentIndex;
		GameObject gameObject = Print__BackingField.gameObject;
		gameObject.SetActive(value: false);
		ScratchSurface scratchSurface = ScratchSurface__BackingField;
		scratchSurface.IsCodeCover__BackingField = true;
		CodePrint__BackingField.Show(fragmentIndex);
	}

	public unsafe void PlaceAt(Vector3 position, Quaternion rotation)
	{
		//IL_0022: Expected VT, but got Ref
		//IL_0022: Expected VT, but got Ref
		//IL_0036: Expected VT, but got Ref
		//IL_004a: Expected VT, but got Ref
		Transform transform = base.transform;
		float num = default;
		float num2 = default;
		transform.SetPositionAndRotation((Vector3)(&num), (Quaternion)(&num2));
		body.position = (Vector3)(&num);
		body.rotation = (Quaternion)(&num2);
	}

	public unsafe void PickUp(Transform holdPoint)
	{
		//IL_003a: Expected VT, but got Ref
		//IL_003a: Expected VT, but got Ref
		IsHeld__BackingField = true;
		boxCollider.enabled = false;
		object obj = default;
		object obj2 = default;
		float duration = default;
		TweenCallback onArrived = default;
		MoveInto(holdPoint, (Vector3)(&obj), (Quaternion)(&obj2), duration, onArrived);
		TicketDetail ticketDetail = Detail;
		ticketDetail.ShowDetail();
		TicketDrape ticketDrape = ((!drape) ? (drape = GetComponent<TicketDrape>()) : drape);
		ticketDrape.Straighten(bringUpDuration, bringUpEase);
	}

	public unsafe void PickUp(Transform holdPoint, Vector3 localPosition, Quaternion localRotation)
	{
		//IL_003a: Expected VT, but got Ref
		//IL_003a: Expected VT, but got Ref
		IsHeld__BackingField = true;
		boxCollider.enabled = false;
		object obj = default;
		object obj2 = default;
		float duration = default;
		TweenCallback onArrived = default;
		MoveInto(holdPoint, (Vector3)(&obj), (Quaternion)(&obj2), duration, onArrived);
		TicketDetail ticketDetail = Detail;
		ticketDetail.ShowDetail();
		TicketDrape ticketDrape = ((!drape) ? (drape = GetComponent<TicketDrape>()) : drape);
		ticketDrape.Straighten(bringUpDuration, bringUpEase);
	}

	public unsafe void Stow(Transform stack, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
	{
		//IL_003a: Expected VT, but got Ref
		//IL_003a: Expected VT, but got Ref
		IsHeld__BackingField = false;
		boxCollider.enabled = false;
		object obj = default;
		object obj2 = default;
		float duration2 = default;
		TweenCallback onArrived2 = default;
		MoveInto(stack, (Vector3)(&obj), (Quaternion)(&obj2), duration2, onArrived2);
		TicketDetail ticketDetail = Detail;
		ticketDetail.HideDetail();
	}

	public unsafe void Lay(Transform holder, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
	{
		//IL_003a: Expected VT, but got Ref
		//IL_003a: Expected VT, but got Ref
		IsHeld__BackingField = false;
		boxCollider.enabled = false;
		object obj = default;
		object obj2 = default;
		float duration2 = default;
		TweenCallback onArrived2 = default;
		MoveInto(holder, (Vector3)(&obj), (Quaternion)(&obj2), duration2, onArrived2);
		TicketDetail ticketDetail = Detail;
		ticketDetail.HideDetail();
	}

	public unsafe void RestIn(Transform holder)
	{
		//IL_00ba: Expected VT, but got Ref
		//IL_00ba: Expected VT, but got Ref
		IsHeld__BackingField = false;
		if (bringUp != null)
		{
			TweenExtensions.Kill(bringUp);
		}
		boxCollider.enabled = false;
		body.isKinematic = true;
		body.interpolation = RigidbodyInterpolation.None;
		Transform transform = base.transform;
		transform.SetParent(holder, worldPositionStays: false);
		Transform transform2 = base.transform;
		object obj = default;
		object obj2 = default;
		transform2.SetLocalPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
		TicketDetail ticketDetail = Detail;
		ticketDetail.HideDetail();
	}

	public void StopMoving()
	{
		if (bringUp != null)
		{
			TweenExtensions.Kill(bringUp);
		}
	}

	public unsafe void Drop(Collider holder)
	{
		//IL_00c6: Expected VT, but got Ref
		//IL_00e3: Expected VT, but got Ref
		IsHeld__BackingField = false;
		if (bringUp != null)
		{
			TweenExtensions.Kill(bringUp);
		}
		TicketDetail ticketDetail = Detail;
		ticketDetail.HideDetail();
		Transform transform = base.transform;
		transform.SetParent(restingParent, worldPositionStays: true);
		CollideWithAllBut(holder);
		body.isKinematic = false;
		body.interpolation = freeInterpolation;
		object obj = default;
		body.linearVelocity = (Vector3)(&obj);
		Vector3 insideUnitSphere = Random.insideUnitSphere;
		body.angularVelocity = (Vector3)(&obj);
	}

	public unsafe void DropAt(Vector3 position, Quaternion rotation, Collider formerHolder)
	{
		//IL_00ab: Expected VT, but got Ref
		//IL_00ab: Expected VT, but got Ref
		//IL_00c0: Expected VT, but got Ref
		//IL_00d4: Expected VT, but got Ref
		//IL_0116: Expected VT, but got Ref
		//IL_012a: Expected VT, but got Ref
		IsHeld__BackingField = false;
		if (bringUp != null)
		{
			TweenExtensions.Kill(bringUp);
		}
		TicketDetail ticketDetail = Detail;
		ticketDetail.HideDetail();
		Transform transform = base.transform;
		transform.SetParent(restingParent, worldPositionStays: true);
		CollideWithAllBut(formerHolder);
		Transform transform2 = base.transform;
		float num = default;
		float num2 = default;
		transform2.SetPositionAndRotation((Vector3)(&num), (Quaternion)(&num2));
		body.position = (Vector3)(&num);
		body.rotation = (Quaternion)(&num2);
		body.isKinematic = false;
		body.interpolation = freeInterpolation;
		body.linearVelocity = (Vector3)(&num);
		body.angularVelocity = (Vector3)(&num);
	}

	private void CollideWithAllBut(Collider holder)
	{
		boxCollider.enabled = true;
		Physics.IgnoreCollision(boxCollider, holder);
	}

	private unsafe void MoveInto(Transform parent, Vector3 localPosition, Quaternion localRotation, float duration, TweenCallback onArrived = null)
	{
		//IL_00b3: Expected VT, but got Ref
		//IL_00f7: Expected VT, but got Ref
		body.isKinematic = true;
		body.interpolation = RigidbodyInterpolation.None;
		Transform transform = base.transform;
		transform.SetParent(parent, worldPositionStays: true);
		if (bringUp != null)
		{
			TweenExtensions.Kill(bringUp);
		}
		Sequence s = DOTween.Sequence();
		Transform target = base.transform;
		float num = default;
		float duration2 = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(target, (Vector3)(&num), duration2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Join(s, t);
		Transform target2 = base.transform;
		TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore2 = ShortcutExtensions.DOLocalRotateQuaternion(target2, (Quaternion)(&num), duration2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence = TweenSettingsExtensions.Join(s2, t2);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Sequence sequence2 = default;
		bringUp = sequence2;
	}

	private void KillBringUp()
	{
		if (bringUp != null)
		{
			TweenExtensions.Kill(bringUp);
		}
	}

	public Ticket()
	{
		//IL_0030: Expected I4, but got I8
	}
}
