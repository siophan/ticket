using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.TicketPiles;

public class PileTicket : MonoBehaviour
{
	private const float SupportCastInset = 0.001f;

	private const float HandfulCoverHeight = 0.5f;

	private static readonly Collider[] Neighbours;

	private static readonly Collider[] NearbyColliders;

	private static readonly List<PileTicket> NearbyCards;

	private Ticket TicketPrefab__BackingField;

	private Transform Model__BackingField;

	private float releaseShift = 0.02f;

	private float maxAwakeTime = 5f;

	private float slowSpeed = 0.05f;

	private float hardCapTime = 15f;

	private float maxDepenetrationSpeed = 0.5f;

	private float contactMargin = 0.01f;

	private float supportReach = 0.02f;

	private BoxCollider box;

	private MeshRenderer modelRenderer;

	private Rigidbody body;

	private TicketPile pile;

	private TicketPileCascade cascade;

	private bool hasReleasedCardsAbove;

	private Vector3 wakePosition;

	private Quaternion wakeRotation;

	private float awakeSince;

	private int Index__BackingField;

	private bool IsCarried__BackingField;

	public Ticket TicketPrefab
	{
		get
		{
			return TicketPrefab__BackingField;
		}
		private set
		{
			TicketPrefab__BackingField = value;
		}
	}

	public Transform Model
	{
		get
		{
			return Model__BackingField;
		}
		private set
		{
			Model__BackingField = value;
		}
	}

	public int Index
	{
		get
		{
			return Index__BackingField;
		}
		internal set
		{
			Index__BackingField = value;
		}
	}

	public bool IsAwake => body != null;

	public bool IsCarried
	{
		get
		{
			return IsCarried__BackingField;
		}
		private set
		{
			IsCarried__BackingField = value;
		}
	}

	public bool IsKnockedLooseByTake
	{
		get
		{
			//IL_000a: Expected I4, but got Obj
			//IL_0021: Expected I4, but got Obj
			bool flag = (byte)(int)cascade != 0;
			if (cascade != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [returnVal1 @ rax_v1 (System.Boolean)+20]");
				return false;
			}
			return (byte)(int)cascade != 0;
		}
	}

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

	public BoxCollider Collider => Box;

	public unsafe Vector3 Centre
	{
		get
		{
			//IL_00a8: Expected VT, but got Obj
			//IL_006d: Expected VT, but got Ref
			//IL_007e: Expected native int or pointer, but got VT
			//IL_0090: Expected native int or pointer, but got VT
			Transform transform = base.transform;
			BoxCollider boxCollider = Box;
			if ((object)boxCollider != null)
			{
				Vector3 center = boxCollider.center;
				if ((object)transform != null)
				{
					object obj = default;
					Vector3 vector = transform.TransformPoint((Vector3)(&obj));
					Vector3 vector2 = default;
					((Vector3*)(nint)vector2)->x = vector.x;
					((Vector3*)(nint)vector2)->z = vector.z;
					return vector2;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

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

	private MeshRenderer ModelRenderer
	{
		get
		{
			if ((bool)modelRenderer)
			{
				return modelRenderer;
			}
			if ((object)Model__BackingField != null)
			{
				return modelRenderer = Model__BackingField.GetComponent<MeshRenderer>();
			}
			return (MeshRenderer)(object)new NullReferenceException();
		}
	}

	private float HalfDiagonal
	{
		get
		{
			//IL_00c3: Expected I, but got Obj
			//IL_007f: Expected F8, but got I4
			BoxCollider boxCollider = Box;
			Vector3 size = boxCollider.size;
			BoxCollider boxCollider2 = Box;
			Vector3 size2 = boxCollider2.size;
			nint num = (nint)typeof(Math);
			float num2 = size2.z * size2.z;
			float num3 = size.x * size.x;
			float num4 = num2 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rcx_v6 (Il2CppClass<System.Math>)+DC]");
			double num5;
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				num5 = 0.0;
			}
			else
			{
				num5 = Math.Sqrt(num4);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
			return (float)num5 * 0.5f;
		}
	}

	private void Awake()
	{
		enabled = false;
	}

	private unsafe void FixedUpdate()
	{
		//IL_0222: Expected VT, but got Ref
		//IL_0236: Expected VT, but got Ref
		//IL_026d: Expected I, but got Obj
		//IL_00b9: Expected VT, but got Ref
		//IL_00b9: Expected VT, but got Ref
		//IL_00c6: Expected Obj, but got I4
		//IL_00cf: Expected Obj, but got I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		Vector3 position = body.position;
		TicketPile ticketPile = Pile;
		TicketRoom room = ticketPile.Room;
		object obj = default;
		object obj2 = default;
		if (!(room.fallenOutHeight > position.y))
		{
			if (!hasReleasedCardsAbove)
			{
				float num = DistanceMovedSinceWake();
				if (!(releaseShift > num))
				{
					hasReleasedCardsAbove = true;
					List<PileTicket> list = FindCardsRestingOn((Vector3)(&obj), (Quaternion)(&obj2));
					object obj3 = 0;
					object obj4 = 0;
					PileTicket pileTicket = default;
					while ((nint)obj4 < list._size)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						pileTicket.Wake(cascade);
						obj3++;
						obj4 = obj3;
					}
				}
			}
			float time = Time.time;
			float num2 = time - awakeSince;
			if (!(num2 < maxAwakeTime))
			{
				Vector3 linearVelocity = body.linearVelocity;
				nint num3 = (nint)typeof(Math);
				object obj6 = default;
				object obj5 = obj6 * obj6;
				float num4 = linearVelocity.x * linearVelocity.x;
				float num5 = linearVelocity.z * linearVelocity.z;
				float num6 = (float)obj5 + num4;
				float num7 = num6 + num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm7\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ rcx_v16 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 <= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm7\"");
				}
				else
				{
					double num8 = Math.Sqrt(num7);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
			}
			bool flag = body.IsSleeping();
			if ((object)body == null && num2 < hardCapTime)
			{
				return;
			}
		}
		else
		{
			body.position = (Vector3)(&obj);
			body.rotation = (Quaternion)(&obj2);
		}
		Freeze();
	}

	public void Wake(TicketPileCascade takeCascade)
	{
		//IL_00a1: Expected VT, but got F4
		//IL_00d9: Expected VT, but got F4
		bool flag = body != null;
		if (!flag && IsCarried__BackingField == flag && takeCascade.TryUseWake())
		{
			cascade = takeCascade;
			Rigidbody rigidbody = AttachBody();
			Vector3 position = body.position;
			wakePosition = (Vector3)position.x;
			_ = position.z;
			Quaternion rotation = body.rotation;
			hasReleasedCardsAbove = false;
			wakeRotation = (Quaternion)rotation.x;
			float time = Time.time;
			TicketPileCascade ticketPileCascade = cascade;
			awakeSince = time;
			SetIgnored(ticketPileCascade.Taker__BackingField, ignored: true);
			TicketPile ticketPile = Pile;
			TicketRoom room = ticketPile.Room;
			SetIgnored(room.riderColliders, ignored: true);
			enabled = true;
			TicketPile ticketPile2 = Pile;
			ticketPile2.RememberMoved(this);
		}
	}

	public void Lift()
	{
		IsCarried__BackingField = true;
		TicketPile ticketPile = Pile;
		bool flag = ticketPile.movedCards.Add(Index__BackingField);
		bool flag2 = ticketPile.movingCards.Add(Index__BackingField);
		Action<PileTicket> onCardWoken = ticketPile.OnCardWoken;
		if (ticketPile.OnCardWoken != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v118 @ rcx_v5 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
		}
	}

	public void PutDown(TicketPileCascade settling)
	{
		IsCarried__BackingField = false;
		Wake(settling);
		if (body == null)
		{
			TicketPile ticketPile = Pile;
			bool flag = ticketPile.movingCards.Remove(Index__BackingField);
			Action<PileTicket> onCardFrozen = ticketPile.OnCardFrozen;
			if (ticketPile.OnCardFrozen != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v69 @ rcx_v9 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	public unsafe void Freeze()
	{
		//IL_00c6: Expected VT, but got Ref
		//IL_00c6: Expected VT, but got Ref
		//IL_010d: Expected VT, but got Ref
		//IL_010d: Expected VT, but got Ref
		if (body != null)
		{
			TicketPileCascade ticketPileCascade = cascade;
			SetIgnored(ticketPileCascade.Taker__BackingField, ignored: false);
			TicketPile ticketPile = Pile;
			TicketRoom room = ticketPile.Room;
			SetIgnored(room.riderColliders, ignored: false);
			Transform transform = base.transform;
			Vector3 position = body.position;
			Quaternion rotation = body.rotation;
			float num = default;
			float num2 = default;
			transform.SetPositionAndRotation((Vector3)(&num), (Quaternion)(&num2));
			UnityEngine.Object.DestroyImmediate(body);
			body = null;
			enabled = false;
			cascade = null;
			WakeUnsupportedNeighbours((Vector3)(&num), (Quaternion)(&num2), cascade);
			TicketPile ticketPile2 = Pile;
			bool flag = ticketPile2.movingCards.Remove(Index__BackingField);
			Action<PileTicket> onCardFrozen = ticketPile2.OnCardFrozen;
			if (ticketPile2.OnCardFrozen != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v359 @ rcx_v24 (System.Action`1<GameScripts.TicketPiles.PileTicket>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	public void ApplyDrapeSlot(uint userValue)
	{
		MeshRenderer meshRenderer = ((!modelRenderer) ? (modelRenderer = Model__BackingField.GetComponent<MeshRenderer>()) : modelRenderer);
		meshRenderer.Internal_SetShaderUserValueUInt(userValue);
	}

	public unsafe void Remove(TicketPileCascade takeCascade)
	{
		//IL_00d6: Expected VT, but got Ref
		//IL_00d6: Expected VT, but got Ref
		//IL_0100: Expected Obj, but got I4
		//IL_0109: Expected Obj, but got I4
		//IL_017b: Expected VT, but got Ref
		//IL_017b: Expected VT, but got Ref
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		if (body != null)
		{
			Vector3 position = body.position;
		}
		else
		{
			Transform transform = base.transform;
			Vector3 position = transform.position;
		}
		if (body != null)
		{
			Quaternion rotation = body.rotation;
		}
		else
		{
			Transform transform2 = base.transform;
			Quaternion rotation = transform2.rotation;
		}
		float num = default;
		float num2 = default;
		List<PileTicket> list = FindCardsRestingOn((Vector3)(&num), (Quaternion)(&num2));
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
		object obj = 0;
		object obj2 = 0;
		PileTicket pileTicket = default;
		while ((nint)obj2 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			pileTicket.Wake(takeCascade);
			obj++;
			obj2 = obj;
		}
		WakeUnsupportedNeighbours((Vector3)(&num), (Quaternion)(&num2), takeCascade);
		GameObject obj3 = base.gameObject;
		UnityEngine.Object.Destroy(obj3);
	}

	public unsafe bool IsUncovered(float height, LayerMask coverMask)
	{
		//IL_00ce: Expected I4, but got Obj
		//IL_003c: Expected VT, but got Ref
		//IL_0072: Expected VT, but got Ref
		//IL_0072: Expected VT, but got Ref
		Transform transform = base.transform;
		BoxCollider boxCollider = Box;
		if ((object)boxCollider != null)
		{
			Vector3 center = boxCollider.center;
			if ((object)transform != null)
			{
				float num = default;
				Vector3 vector = transform.TransformPoint((Vector3)(&num));
				float maxDistance = height + height;
				object obj = default;
				int layerMask = default;
				QueryTriggerInteraction queryTriggerInteraction = default;
				bool flag = Physics.Raycast((Vector3)(&obj), (Vector3)(&num), out var hitInfo, maxDistance, layerMask, queryTriggerInteraction);
				if (flag)
				{
					Collider collider = hitInfo.collider;
					BoxCollider boxCollider2 = Box;
					flag = collider == boxCollider2;
				}
				return flag;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public bool IsOpen()
	{
		//IL_00b9: Expected I4, but got Obj
		if (body != null)
		{
			return false;
		}
		GameObject gameObject = base.gameObject;
		if ((object)gameObject != null)
		{
			int layer = gameObject.layer;
			int num = layer & 0x1F;
			int num2 = 1 << num;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
			LayerMask coverMask = default;
			return IsUncovered(0.5f, coverMask);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void FindOpenCardsBeside(int count, float reach, List<PileTicket> cards)
	{
		List<PileTicket> cards2 = default;
		FindCardsBeside(count, reach, isOpenOnly: true, cards2);
	}

	public void FindAnyCardsBeside(int count, float reach, List<PileTicket> cards)
	{
		List<PileTicket> cards2 = default;
		FindCardsBeside(count, reach, isOpenOnly: false, cards2);
	}

	private unsafe void FindCardsBeside(int count, float reach, bool isOpenOnly, List<PileTicket> cards)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0684: Expected Obj, but got I
		//IL_00fd: Expected VT, but got Ref
		//IL_010f: Expected I, but got Obj
		//IL_0699: Expected Obj, but got I
		//IL_06a9: Expected Obj, but got I
		//IL_018a: Expected I, but got Obj
		//IL_019a: Expected Obj, but got I
		//IL_0177: Expected Obj, but got I
		//IL_01f8: Expected Obj, but got I
		//IL_01f8: Expected VT, but got Ref
		//IL_0233: Expected Obj, but got I4
		//IL_023d: Expected Obj, but got I4
		//IL_0708: Expected I, but got Obj
		//IL_0718: Expected Obj, but got I
		//IL_0728: Expected Obj, but got I
		//IL_0399: Expected I, but got Obj
		//IL_03a9: Expected Obj, but got I
		//IL_03b9: Expected Obj, but got I
		//IL_0260: Expected Obj, but got I
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected Obj, but got Unknown
		//IL_0376: Expected Obj, but got I
		//IL_06dd: Expected Obj, but got I
		//IL_053c: Expected Obj, but got I4
		//IL_02ab: Expected Obj, but got I4
		//IL_02fe: Expected I, but got Obj
		//IL_030e: Expected Obj, but got I
		//IL_0424: Expected Obj, but got I4
		//IL_0431: Expected Obj, but got I4
		//IL_0328: Expected Obj, but got I
		//IL_045a: Expected VT, but got Ref
		object obj2 = default;
		object obj = obj2 - 79;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+77]");
		List<PileTicket> list = (List<PileTicket>)0;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		if (count <= 0)
		{
			return;
		}
		Transform transform = base.transform;
		BoxCollider boxCollider = Box;
		float x = boxCollider.center.x;
		object obj3 = default;
		Vector3 vector = transform.TransformPoint((Vector3)(&obj3));
		nint num = (nint)typeof(PileTicket);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v641 @ rax_v15 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v412 @ rax_v16+10]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ rcx_v11+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ rcx_v11+18]");
		if ((nint)0 > (nint)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ rcx_v11+10]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ rcx_v11+18]");
			Array.Clear((Array)num2, 0, 0);
		}
		nint num3 = (nint)typeof(PileTicket);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v662 @ rax_v18 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
		object obj6 = 0;
		GameObject gameObject = base.gameObject;
		int layer = gameObject.layer;
		int num4 = layer & 0x1F;
		int layerMask = 1 << num4;
		float num5 = default;
		float radius = num5;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v663 @ rcx_v13+8]");
		float x2 = default;
		QueryTriggerInteraction queryTriggerInteraction = default;
		int num6 = Physics.OverlapSphereNonAlloc((Vector3)(&x2), radius, (Collider[])0, layerMask, queryTriggerInteraction);
		bool flag = num6 <= 0;
		PileTicket pileTicket = this;
		int num7 = count;
		if (!flag)
		{
			object obj7 = 0;
			object obj8 = 32;
			num4 = 0;
			do
			{
				nint num8 = (nint)typeof(PileTicket);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v761 @ rax_v48 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
				object obj9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ rcx_v39+8]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rsi_v10+v403 @ rax_v49]");
				if (((Component)0).TryGetComponent<PileTicket>(out var component))
				{
					if (obj7 == null)
					{
						obj7 = 1;
					}
					PileTicket pileTicket2 = component;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+57]");
					if (pileTicket2 != (UnityEngine.Object)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+6F]");
						if ((nint)0 == 0 || !component.IsAwake)
						{
							nint num9 = (nint)typeof(PileTicket);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v405 @ rax_v55 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
							object obj11 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v994 @ rcx_v45+10]");
							((List<PileTicket>)0).Add(component);
						}
					}
				}
				num4++;
				obj8 += 8;
			}
			while (num4 < num6);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+57]");
			pileTicket = (PileTicket)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+5F]");
			num7 = 0;
		}
		float num10 = num5;
		x2 = vector.x;
		int num16 = default;
		object obj14 = default;
		object obj15 = default;
		System.__Canon value = default;
		PileTicket pileTicket3 = default;
		LayerMask coverMask = default;
		while (list._size < num7)
		{
			nint num11 = (nint)typeof(PileTicket);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v187 @ rdx_v14 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v406 @ rax_v25+10]");
			List<System.__Canon> list2 = (List<System.__Canon>)0;
			if (list2._size <= 0)
			{
				break;
			}
			int num12 = 0;
			float num13 = 3.4028235E+38f;
			float num14 = 3.4028235E+38f;
			int num15 = 0;
			while (num12 < list2._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Transform transform2 = ((Component)num16).transform;
				BoxCollider boxCollider2 = ((PileTicket)num16).Box;
				Vector3 center = boxCollider2.center;
				Vector3 vector2 = transform2.TransformPoint((Vector3)(&x2));
				float num17 = vector2.x - vector.x;
				float num18 = vector2.z - vector.z;
				object obj13 = obj14 - obj15;
				num10 = num17 * num17;
				object obj16 = obj13 * obj13;
				x = num18 * num18;
				float num19 = (float)obj16 + num10;
				num5 = num19 + x;
				if (num5 < num13)
				{
					num13 = num5;
				}
				bool flag2 = num5 < num14;
				int num20 = num12;
				if (!flag2)
				{
					num20 = num15;
				}
				num12++;
				x2 = center.x;
				num14 = num13;
				num15 = num20;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			object obj17 = list2._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			list2.set_Item(num15, value);
			int index = list2._size - 1;
			list2.RemoveAt(index);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+6F]");
			bool flag3 = (nint)0 == 0;
			float num21 = num10;
			if (!flag3)
			{
				GameObject gameObject2 = pileTicket.gameObject;
				int layer2 = gameObject2.layer;
				int num22 = layer2 & 0x1F;
				int num23 = 1 << num22;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
				bool flag4 = pileTicket3.IsUncovered(0.5f, coverMask);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+5F]");
				num7 = 0;
				bool flag5 = !flag4;
				num21 = 0.5f;
				num10 = 0.5f;
				if (flag5)
				{
					continue;
				}
			}
			list.Add(pileTicket3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rbp_v1+5F]");
			num7 = 0;
			num10 = num21;
		}
	}

	public unsafe bool IsSupported()
	{
		//IL_012c: Expected I4, but got Obj
		//IL_003d: Expected VT, but got Ref
		//IL_0115: Expected VT, but got Ref
		//IL_0115: Expected VT, but got Ref
		//IL_0115: Expected VT, but got Ref
		//IL_0115: Expected VT, but got Ref
		Transform transform = base.transform;
		BoxCollider boxCollider = Box;
		if ((object)boxCollider != null)
		{
			Vector3 center = boxCollider.center;
			if ((object)transform != null)
			{
				float num = default;
				Vector3 vector = transform.TransformPoint((Vector3)(&num));
				BoxCollider boxCollider2 = Box;
				if ((object)boxCollider2 != null)
				{
					Vector3 size = boxCollider2.size;
					Transform transform2 = base.transform;
					if ((object)transform2 != null)
					{
						Quaternion rotation = transform2.rotation;
						GameObject gameObject = base.gameObject;
						if ((object)gameObject != null)
						{
							int layer = gameObject.layer;
							object obj = default;
							object obj2 = default;
							object obj3 = default;
							float maxDistance = default;
							int layerMask = default;
							QueryTriggerInteraction queryTriggerInteraction = default;
							return Physics.BoxCast((Vector3)(&obj), (Vector3)(&obj2), (Vector3)(&num), (Quaternion)(&obj3), maxDistance, layerMask, queryTriggerInteraction);
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	internal unsafe bool CutsIntoAnotherCard(float depth)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_002d: Expected VT, but got Ref
		//IL_005f: Expected I, but got Obj
		//IL_03d6: Expected Obj, but got I
		//IL_00a2: Expected VT, but got Ref
		//IL_00c9: Expected VT, but got Ref
		//IL_00c9: Expected VT, but got Ref
		//IL_00f6: Expected Obj, but got I4
		//IL_00ff: Expected Obj, but got I4
		//IL_0108: Expected Obj, but got I4
		//IL_0120: Expected Obj, but got I4
		//IL_0428: Expected I, but got Obj
		//IL_0438: Expected Obj, but got I
		//IL_03f3: Expected I4, but got Obj
		//IL_0408: Expected Obj, but got I
		//IL_01ac: Expected Obj, but got I
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Expected Obj, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected Obj, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected Obj, but got Unknown
		//IL_0184: Expected Obj, but got I4
		//IL_021c: Expected Obj, but got I
		//IL_0244: Expected Obj, but got I
		//IL_0268: Expected VT, but got Ref
		//IL_0276: Expected VT, but got Ref
		//IL_02cf: Expected VT, but got I4
		//IL_02cf: Expected VT, but got I4
		//IL_02cf: Expected Obj, but got I
		//IL_0310: Invalid comparison between I and F4
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		Transform transform = base.transform;
		BoxCollider boxCollider = Box;
		Vector3 center = boxCollider.center;
		float num = default;
		Vector3 vector = transform.TransformPoint((Vector3)(&num));
		BoxCollider boxCollider2 = Box;
		Vector3 size = boxCollider2.size;
		nint num2 = (nint)typeof(PileTicket);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v508 @ rax_v15 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
		object results = 0;
		Transform transform2 = base.transform;
		Quaternion rotation = transform2.rotation;
		GameObject gameObject = base.gameObject;
		int layer = gameObject.layer;
		Quaternion orientation = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 80));
		_ = rotation.x;
		float x = default;
		int num4 = default;
		QueryTriggerInteraction queryTriggerInteraction = default;
		int num3 = Physics.OverlapBoxNonAlloc((Vector3)(&x), (Vector3)(&num), (Collider[])results, orientation, num4, queryTriggerInteraction);
		if (num3 > 0)
		{
			object obj3 = 0;
			object obj4 = 0;
			object obj5 = 0;
			x = vector.x;
			object obj6 = 32;
			ref Vector3 direction = default;
			ref float distance = default;
			do
			{
				nint num5 = (nint)typeof(PileTicket);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rax_v30 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
				object obj7 = 0;
				object obj8 = obj7;
				object obj9 = obj5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ rdi_v10+18]");
				if ((nint)obj9 < 0)
				{
					BoxCollider boxCollider3 = Box;
					if (obj3 == null)
					{
						obj3 = 1;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ r15_v8+v191 @ rdi_v10]");
					if ((UnityEngine.Object)0 != boxCollider3)
					{
						ref PileTicket component = ref System.Runtime.CompilerServices.Unsafe.As<object, PileTicket>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ r15_v8+v191 @ rdi_v10]");
						if (((Component)0).TryGetComponent<PileTicket>(out component))
						{
							BoxCollider colliderA = Box;
							Transform transform3 = base.transform;
							Vector3 position = transform3.position;
							Transform transform4 = base.transform;
							Quaternion rotation2 = transform4.rotation;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ r15_v8+v191 @ rdi_v10]");
							Transform transform5 = ((Component)0).transform;
							Vector3 position2 = transform5.position;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ r15_v8+v191 @ rdi_v10]");
							Transform transform6 = ((Component)0).transform;
							Quaternion rotation3 = transform6.rotation;
							Quaternion rotationA = (Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 64));
							Vector3 positionA = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 128));
							_ = rotation2.x;
							_ = position.z;
							_ = rotation3.x;
							_ = position.x;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ r15_v8+v191 @ rdi_v10]");
							bool flag = Physics.ComputePenetration(colliderA, positionA, rotationA, (Collider)0, (Vector3)num4, (Quaternion)queryTriggerInteraction, out direction, out distance);
							bool flag2 = !flag;
							x = position2.x;
							if (!flag2)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+B8]");
								bool flag3 = 0f > depth;
								x = position2.x;
								if (flag3)
								{
									return true;
								}
							}
						}
					}
					obj5++;
					obj4++;
					obj6 += 8;
					continue;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
			}
			while ((nint)obj4 < num3);
		}
		return false;
	}

	internal Rigidbody AttachBody()
	{
		if ((object)TicketPrefab__BackingField != null)
		{
			Rigidbody component = TicketPrefab__BackingField.GetComponent<Rigidbody>();
			GameObject gameObject = base.gameObject;
			if ((object)gameObject != null)
			{
				Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
				body = rigidbody;
				if ((object)component != null)
				{
					float mass = component.mass;
					if ((object)body != null)
					{
						body.mass = mass;
						float linearDamping = component.linearDamping;
						if ((object)body != null)
						{
							body.linearDamping = linearDamping;
							float angularDamping = component.angularDamping;
							if ((object)body != null)
							{
								body.angularDamping = angularDamping;
								bool useGravity = component.useGravity;
								if ((object)body != null)
								{
									body.useGravity = useGravity;
									RigidbodyInterpolation interpolation = component.interpolation;
									if ((object)body != null)
									{
										body.interpolation = interpolation;
										CollisionDetectionMode collisionDetectionMode = component.collisionDetectionMode;
										if ((object)body != null)
										{
											body.collisionDetectionMode = collisionDetectionMode;
											RigidbodyConstraints constraints = component.constraints;
											if ((object)body != null)
											{
												body.constraints = constraints;
												if ((object)body != null)
												{
													body.isKinematic = false;
													if ((object)body != null)
													{
														body.maxDepenetrationVelocity = maxDepenetrationSpeed;
														return body;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		return (Rigidbody)(object)new NullReferenceException();
	}

	internal unsafe void DetachBody()
	{
		//IL_003e: Expected VT, but got Ref
		//IL_003e: Expected VT, but got Ref
		Transform transform = base.transform;
		Vector3 position = body.position;
		Quaternion rotation = body.rotation;
		object obj = default;
		object obj2 = default;
		transform.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
		UnityEngine.Object.DestroyImmediate(body);
		body = null;
	}

	private bool HasFallenOutOfRoom()
	{
		//IL_00fa: Expected I4, but got Obj
		//IL_00be: Invalid comparison between F4 and I4
		if ((object)body != null)
		{
			Vector3 position = body.position;
			TicketPile ticketPile = Pile;
			if ((object)ticketPile != null)
			{
				TicketRoom room = ticketPile.Room;
				if ((object)room != null)
				{
					bool flag = room.fallenOutHeight < position.y;
					float num = room.fallenOutHeight - position.y;
					bool flag2 = num == 0f;
					bool flag3 = !flag;
					bool flag4 = !flag2;
					return flag4 & flag3;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe void FreezeWhereItWoke()
	{
		//IL_0010: Expected VT, but got Ref
		//IL_0024: Expected VT, but got Ref
		Vector3 vector = default;
		body.position = (Vector3)(&vector);
		body.rotation = (Quaternion)(&vector);
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 45 Invalid \"Jump target not found in method: 0x180662A10\"");
		throw new NullReferenceException();
	}

	private unsafe void ReleaseCardsAboveOnceMoved()
	{
		//IL_0063: Expected VT, but got Ref
		//IL_0063: Expected VT, but got Ref
		//IL_0070: Expected Obj, but got I4
		//IL_0079: Expected Obj, but got I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		if (hasReleasedCardsAbove)
		{
			return;
		}
		float num = DistanceMovedSinceWake();
		if (!(releaseShift > num))
		{
			hasReleasedCardsAbove = true;
			object obj = default;
			object obj2 = default;
			List<PileTicket> list = FindCardsRestingOn((Vector3)(&obj), (Quaternion)(&obj2));
			object obj3 = 0;
			object obj4 = 0;
			PileTicket pileTicket = default;
			while ((nint)obj4 < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				pileTicket.Wake(cascade);
				obj3++;
				obj4 = obj3;
			}
		}
	}

	private void FreezeOnceSettled()
	{
		//IL_011c: Expected I, but got Obj
		float time = Time.time;
		float num = time - awakeSince;
		if (!(num < maxAwakeTime))
		{
			Vector3 linearVelocity = body.linearVelocity;
			nint num2 = (nint)typeof(Math);
			object obj2 = default;
			object obj = obj2 * obj2;
			float num3 = linearVelocity.x * linearVelocity.x;
			float num4 = linearVelocity.z * linearVelocity.z;
			float num5 = (float)obj + num3;
			float num6 = num5 + num4;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rcx_v9 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
			}
			else
			{
				double num7 = Math.Sqrt(num6);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm1,xmm0\"");
		}
		bool flag = body.IsSleeping();
		if ((object)body != null || !(num < hardCapTime))
		{
			Freeze();
		}
	}

	private float DistanceMovedSinceWake()
	{
		//IL_0310: Expected I, but got Obj
		//IL_008e: Expected F4, but got I4
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected F4, but got Unknown
		//IL_017a: Invalid comparison between F4 and I
		//IL_01a1: Expected F4, but got I
		//IL_01af: Expected F4, but got I4
		//IL_03cf: Expected I, but got Obj
		//IL_027f: Expected F8, but got I4
		if ((object)body != null)
		{
			Vector3 position = body.position;
			float num = position.x - (float)wakePosition;
			object obj2 = default;
			object obj3 = default;
			object obj = obj2 - obj3;
			nint num2 = (nint)typeof(Math);
			float num3 = num * num;
			float num4 = position.z;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.TicketPiles.PileTicket)+84]");
			float num5 = num4 - 0f;
			object obj4 = obj * obj;
			float num6 = num3 + (float)obj4;
			float num7 = num5 * num5;
			float num8 = num6 + num7;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rcx_v4 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				float num9 = 0f;
			}
			else
			{
				double num10 = Math.Sqrt(num8);
				float num9 = (float)num10;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm9,xmm0\"");
			if ((object)body != null)
			{
				Quaternion rotation = body.rotation;
				float num12 = default;
				float num11 = num12 * num12;
				float num13 = (float)wakeRotation * rotation.x;
				float num14 = num11 + num13;
				float num15 = num12 * num12;
				float num16 = num12 * num12;
				float num17 = num14 + num15;
				float num18 = num17 + num16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				float num19 = num18 & 0;
				float num20 = num19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B80]");
				if (num20 > 0f)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B80]");
					num19 = 0f;
				}
				float num21;
				if (num19 > 0.999999f)
				{
					num21 = 0f;
					float num9 = num12;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C06B0");
					float num22 = num19 + num19;
					num21 = num22 * 57.29578f;
					float num9 = num19;
				}
				BoxCollider boxCollider = Box;
				if ((object)boxCollider != null)
				{
					Vector3 size = boxCollider.size;
					BoxCollider boxCollider2 = Box;
					if ((object)boxCollider2 != null)
					{
						Vector3 size2 = boxCollider2.size;
						nint num23 = (nint)typeof(Math);
						float num24 = size2.z * size2.z;
						float num25 = size.x * size.x;
						float num26 = num24 + num25;
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm7\"");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ rcx_v11 (Il2CppClass<System.Math>)+DC]");
						double num27;
						if ((nint)0 <= (nint)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm7\"");
							num27 = 0.0;
						}
						else
						{
							num27 = Math.Sqrt(num26);
						}
						float num28 = num21 * ((float)Math.PI / 180f);
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
						double num29 = num27 * 0.5;
						double num30 = num29 * (double)num28;
						return (float)num30;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private unsafe static PileTicket TakeNearest(List<PileTicket> candidates, Vector3 point)
	{
		//IL_01e9: Expected Obj, but got I4
		//IL_021c: Expected Obj, but got I4
		//IL_00ff: Expected VT, but got Ref
		bool flag = candidates == null;
		int num = 0;
		int num2 = 0;
		float num3 = 3.4028235E+38f;
		int num4 = 0;
		if (!flag)
		{
			Component component = default;
			float x = default;
			object obj2 = default;
			System.__Canon value = default;
			PileTicket result = default;
			while (true)
			{
				if (num < candidates._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if ((object)component == null)
					{
						break;
					}
					Transform transform = component.transform;
					BoxCollider boxCollider = ((PileTicket)component).Box;
					if ((object)boxCollider == null)
					{
						break;
					}
					Vector3 center = boxCollider.center;
					if ((object)transform == null)
					{
						break;
					}
					Vector3 vector = transform.TransformPoint((Vector3)(&x));
					float num5 = vector.x - point.x;
					object obj = obj2 - obj2;
					float num6 = vector.z - point.z;
					float num7 = num5 * num5;
					object obj3 = obj * obj;
					float num8 = num6 * num6;
					float num9 = (float)obj3 + num7;
					float num10 = num9 + num8;
					bool flag2 = !(num10 < num3);
					float num11 = num3;
					if (!flag2)
					{
						num11 = num10;
					}
					bool flag3 = num10 < num3;
					int num12 = num2;
					if (!flag3)
					{
						num12 = num4;
					}
					num2++;
					x = center.x;
					num = num2;
					num3 = num11;
					num4 = num12;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				object obj4 = candidates._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				((List<System.__Canon>)(object)candidates).set_Item(num4, value);
				object obj5 = candidates._size - 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
				return result;
			}
		}
		return (PileTicket)(object)new NullReferenceException();
	}

	private unsafe List<PileTicket> FindCardsRestingOn(Vector3 position, Quaternion rotation)
	{
		//IL_0021: Expected VT, but got Ref
		//IL_0021: Expected VT, but got Ref
		//IL_0052: Expected VT, but got Ref
		//IL_0052: Expected VT, but got Ref
		//IL_007f: Expected Obj, but got I4
		//IL_0088: Expected Obj, but got I4
		//IL_0091: Expected Obj, but got I4
		//IL_009a: Expected Obj, but got I4
		//IL_00a3: Expected Obj, but got I4
		//IL_02c9: Expected I, but got Obj
		//IL_0259: Expected Obj, but got I
		//IL_00b6: Expected I, but got Obj
		//IL_026f: Expected Obj, but got I4
		//IL_00f7: Expected Obj, but got I
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected Obj, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected Obj, but got Unknown
		//IL_0142: Expected Obj, but got I4
		List<PileTicket> list = new List<PileTicket>();
		BoxCollider boxCollider = Box;
		Vector3 center = boxCollider.center;
		float num = default;
		float num2 = default;
		Vector3 vector = (Quaternion)(&num) * (Vector3)(&num2);
		object obj2 = default;
		object obj = obj2 + obj2;
		float x = rotation.x;
		int num3 = FindNeighbours((Vector3)(&num2), (Quaternion)(&num));
		if (num3 > 0)
		{
			object obj3 = 0;
			object obj4 = 0;
			object obj5 = 0;
			object obj6 = 32;
			object obj7 = 0;
			do
			{
				bool flag = obj3 != null;
				nint num4 = (nint)typeof(PileTicket);
				if (!flag)
				{
					num4 = (nint)typeof(PileTicket);
					obj3 = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v485 @ rax_v17 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
				object obj8 = 0;
				object obj9 = obj8;
				object obj10 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v163 @ rcx_v13+18]");
				if ((nint)obj10 < 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ r14_v7+v163 @ rcx_v13]");
					if (((Component)0).TryGetComponent<PileTicket>(out var component))
					{
						if (obj5 == null)
						{
							obj5 = 1;
						}
						if (component != this && !component.IsAwake)
						{
							Vector3 centre = component.Centre;
							BoxCollider boxCollider2 = Box;
							float num5 = boxCollider2.size.y * 0.5f;
							x = num5 + (float)obj;
							if (centre.y > x)
							{
								list.Add(component);
							}
						}
					}
					obj4++;
					obj7++;
					obj6 += 8;
					continue;
				}
				return (List<PileTicket>)(object)new IndexOutOfRangeException();
			}
			while ((nint)obj7 < num3);
		}
		return list;
	}

	private unsafe void WakeUnsupportedNeighbours(Vector3 position, Quaternion rotation, TicketPileCascade takeCascade)
	{
		//IL_0021: Expected VT, but got Ref
		//IL_0021: Expected VT, but got Ref
		//IL_0038: Expected VT, but got Ref
		//IL_0038: Expected VT, but got Ref
		//IL_0065: Expected Obj, but got I4
		//IL_006f: Expected Obj, but got I4
		//IL_0078: Expected Obj, but got I4
		//IL_0081: Expected Obj, but got I4
		//IL_0201: Expected I, but got Obj
		//IL_019f: Expected Obj, but got I
		//IL_00ae: Expected Obj, but got I
		//IL_0094: Expected I, but got Obj
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_01b5: Expected Obj, but got I4
		//IL_00f9: Expected Obj, but got I4
		BoxCollider boxCollider = Box;
		Vector3 center = boxCollider.center;
		float num = default;
		float num2 = default;
		Vector3 vector = (Quaternion)(&num) * (Vector3)(&num2);
		int num3 = FindNeighbours((Vector3)(&num2), (Quaternion)(&num));
		if (num3 <= 0)
		{
			return;
		}
		object obj = 0;
		object obj2 = 0;
		object obj3 = 32;
		object obj4 = 0;
		do
		{
			bool flag = obj != null;
			nint num4 = (nint)typeof(PileTicket);
			if (!flag)
			{
				num4 = (nint)typeof(PileTicket);
				obj = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ rax_v14 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
			object obj5 = 0;
			object obj6 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ r14_v7+v137 @ rcx_v11]");
			if (((Component)0).TryGetComponent<PileTicket>(out var component))
			{
				if (obj2 == null)
				{
					obj2 = 1;
				}
				if (component != this && !component.IsAwake && !component.IsSupported())
				{
					component.Wake(takeCascade);
				}
			}
			obj4++;
			obj3 += 8;
		}
		while ((nint)obj4 < num3);
	}

	private unsafe int FindNeighbours(Vector3 centre, Quaternion rotation)
	{
		//IL_010b: Expected I4, but got Obj
		//IL_0021: Expected I, but got Obj
		//IL_0142: Expected Obj, but got I
		//IL_0055: Expected VT, but got Ref
		//IL_0055: Expected VT, but got Ref
		//IL_0055: Expected VT, but got Ref
		//IL_0067: Expected I, but got Obj
		//IL_0077: Expected Obj, but got I
		BoxCollider boxCollider = Box;
		if ((object)boxCollider != null)
		{
			Vector3 size = boxCollider.size;
			nint num = (nint)typeof(PileTicket);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v8 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
			object results = 0;
			GameObject gameObject = base.gameObject;
			if ((object)gameObject != null)
			{
				int layer = gameObject.layer;
				float num3 = default;
				object obj = default;
				object obj2 = default;
				int mask = default;
				QueryTriggerInteraction queryTriggerInteraction = default;
				int num2 = Physics.OverlapBoxNonAlloc((Vector3)(&num3), (Vector3)(&obj), (Collider[])results, (Quaternion)(&obj2), mask, queryTriggerInteraction);
				nint num4 = (nint)typeof(PileTicket);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ rcx_v12 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
				object obj3 = 0;
				object obj4 = obj3;
				if (obj3 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ rax_v17+18]");
					if ((nint)num2 == 0)
					{
						string text = name;
						string message = text + " touches more colliders than its search holds, so some cards around it may not fall.";
						Debug.LogError(message, this);
					}
					return num2;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	private void IgnoreCascadeColliders()
	{
		TicketPileCascade ticketPileCascade = cascade;
		SetIgnored(ticketPileCascade.Taker__BackingField, ignored: true);
		TicketPile ticketPile = Pile;
		TicketRoom room = ticketPile.Room;
		SetIgnored(room.riderColliders, ignored: true);
	}

	private void RestoreCascadeColliders()
	{
		TicketPileCascade ticketPileCascade = cascade;
		SetIgnored(ticketPileCascade.Taker__BackingField, ignored: false);
		TicketPile ticketPile = Pile;
		TicketRoom room = ticketPile.Room;
		SetIgnored(room.riderColliders, ignored: false);
	}

	private void SetIgnored(IReadOnlyList<Collider> others, bool ignored)
	{
		//IL_01df: Expected Obj, but got I4
		//IL_01e8: Expected Obj, but got I4
		//IL_0263: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_001e: Expected Obj, but got I4
		//IL_0095: Expected I, but got Obj
		//IL_0172: Expected Obj, but got I
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_00cd: Expected Obj, but got I
		//IL_00d6: Expected Obj, but got I4
		//IL_01b5: Expected Obj, but got I
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		Collider other = default;
		while (true)
		{
			nint num = (nint)others;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Collider>>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0055;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Collider>>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ r8_v12+v112 @ rax_v21*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<Collider>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Collider>>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_0055;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ r8_v12+8+v214 @ rcx_v20*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_0064;
			IL_0064:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v211 @ rax_v3] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			nint num2 = (nint)others;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Collider>>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Collider>>)+90]");
				object obj12 = 0;
				object obj13 = 0;
				while (true)
				{
					object obj14 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r8_v9+v250 @ rcx_v13*8]");
					if (0 == (nint)typeof(IReadOnlyList<Collider>))
					{
						break;
					}
					obj13++;
					object obj15 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<UnityEngine.Collider>>)+126]");
					if ((nint)obj15 < 0)
					{
						continue;
					}
					goto IL_010d;
				}
				object obj16 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r8_v9+8+v306 @ rcx_v15*8]");
				object obj17 = (nint)0 + (nint)19;
				object obj18 = obj17 << 4;
				object obj19 = obj18 + num2;
				goto IL_011c;
			}
			goto IL_010d;
			IL_010d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_011c;
			IL_011c:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v303 @ rax_v6] (should have been resolved before IL gen)");
			SetIgnored(other, ignored);
			obj2++;
			obj = obj2;
			continue;
			IL_0055:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0064;
		}
	}

	private void SetIgnored(Collider other, bool ignored)
	{
		if (other != null && other.enabled)
		{
			GameObject gameObject = other.gameObject;
			if (gameObject.activeInHierarchy)
			{
				BoxCollider collider = Box;
				Physics.IgnoreCollision(collider, other, ignored);
			}
		}
	}

	static PileTicket()
	{
		//IL_007c: Expected I, but got Obj
		//IL_008c: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0045: Expected I, but got Obj
		//IL_0055: Expected Obj, but got I
		Collider[] array = new Collider[128];
		nint num = (nint)typeof(PileTicket);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rcx_v3 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
		object obj = 0;
		obj = array;
		Collider[] array2 = new Collider[4096];
		nint num2 = (nint)typeof(PileTicket);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rcx_v7 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
		object obj2 = 0;
		List<PileTicket> list = new List<PileTicket>();
		nint num3 = (nint)typeof(PileTicket);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rcx_v13 (Il2CppClass<GameScripts.TicketPiles.PileTicket>)+98]");
		object obj3 = 0;
	}
}
