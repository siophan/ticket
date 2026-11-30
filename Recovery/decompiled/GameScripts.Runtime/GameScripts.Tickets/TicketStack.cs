using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.Tickets;

public class TicketStack : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public TicketStack _003C_003E4__this;

		public Ticket ticket;

		internal void _003CSettle_003Eb__0()
		{
			_003C_003E4__this.CoverTicketsUnder(ticket);
		}

		internal void _003CSettle_003Eb__1()
		{
			_003C_003E4__this.CoverTicketsUnder(ticket);
		}
	}

	private float ticketSpacing = 0.0025f;

	private float positionJitter = 0.006f;

	private float angleJitter = 7f;

	private float settleDuration = 0.3f;

	private bool isInHands = true;

	private readonly List<Ticket> tickets;

	public int Count
	{
		get
		{
			//IL_0041: Expected I4, but got Obj
			List<Ticket> list = tickets;
			if (tickets != null)
			{
				return list._size;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public bool IsEmpty
	{
		get
		{
			//IL_0050: Expected I4, but got Obj
			List<Ticket> list = tickets;
			if (tickets != null)
			{
				return list._size == 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool HasPrizeTicket
	{
		get
		{
			int num = FindTopIndex(isCodeTicket: false);
			int num2 = num >> 31;
			return (byte)(num2 ^ 1) != 0;
		}
	}

	public bool HasCodeTicket
	{
		get
		{
			int num = FindTopIndex(isCodeTicket: true);
			int num2 = num >> 31;
			return (byte)(num2 ^ 1) != 0;
		}
	}

	public IReadOnlyList<Ticket> Tickets => tickets;

	public unsafe void Push(Ticket ticket)
	{
		//IL_0113: Expected VT, but got Ref
		//IL_0113: Expected VT, but got Ref
		float minInclusive = positionJitter ^ -0f;
		float num = UnityEngine.Random.Range(minInclusive, positionJitter);
		float minInclusive2 = positionJitter ^ -0f;
		float num2 = UnityEngine.Random.Range(minInclusive2, positionJitter);
		float minInclusive3 = angleJitter ^ -0f;
		float num3 = UnityEngine.Random.Range(minInclusive3, angleJitter);
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		List<System.__Canon> list = (List<System.__Canon>)(object)tickets;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)ticket);
		}
		else
		{
			int size = list._size + 1;
			list._size = size;
			int num4 = default;
			items[num4] = (System.__Canon)(object)ticket;
		}
		object obj = default;
		Settle(ticket, (Vector3)(&euler), (Quaternion)(&obj));
	}

	public Ticket TakeTopPrizeTicket()
	{
		int index = FindTopIndex(isCodeTicket: false);
		return TakeAt(index);
	}

	public Ticket TakeTopCodeTicket()
	{
		int index = FindTopIndex(isCodeTicket: true);
		return TakeAt(index);
	}

	private int FindTopIndex(bool isCodeTicket)
	{
		//IL_0114: Expected I4, but got Obj
		//IL_0101: Expected I4, but got I8
		List<Ticket> list = tickets;
		bool flag = (nint)tickets < 0;
		if (tickets != null)
		{
			int num = list._size - 1;
			if (flag)
			{
				goto IL_00f7;
			}
			Ticket ticket = default;
			while (tickets != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				if ((object)ticket == null)
				{
					break;
				}
				bool isCodeTicket2 = ticket.IsCodeTicket;
				if (isCodeTicket2 != isCodeTicket)
				{
					num--;
					if ((isCodeTicket2 ? 1 : 0) >= (isCodeTicket ? 1 : 0))
					{
						continue;
					}
					goto IL_00f7;
				}
				return num;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
		IL_00f7:
		return -1;
	}

	private unsafe Ticket TakeAt(int index)
	{
		//IL_0121: Expected Obj, but got I4
		//IL_0289: Expected VT, but got Ref
		//IL_0289: Expected VT, but got Ref
		Ticket ticket = default;
		if (tickets != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (tickets != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
				if ((object)ticket != null)
				{
					TicketCovering covering = ticket.Covering;
					if ((object)covering != null)
					{
						covering.Uncover();
						List<Ticket> list = tickets;
						if (tickets != null)
						{
							if (list._size <= 0)
							{
								goto IL_0180;
							}
							object obj = list._size - 1;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							Ticket ticket2 = default;
							if ((object)ticket2 != null)
							{
								TicketCovering covering2 = ticket2.Covering;
								if ((object)covering2 != null)
								{
									covering2.Uncover();
									goto IL_0180;
								}
							}
						}
					}
				}
			}
		}
		goto IL_02e8;
		IL_0180:
		List<Ticket> list2 = tickets;
		if (tickets != null)
		{
			int num = index;
			int num2 = index;
			Component component = default;
			Ticket ticket3 = default;
			object obj2 = default;
			float x = default;
			object obj3 = default;
			while (true)
			{
				if (num2 < list2._size)
				{
					if (tickets == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if ((object)component == null)
					{
						break;
					}
					Transform transform = component.transform;
					if ((object)transform == null)
					{
						break;
					}
					Vector3 localPosition = transform.localPosition;
					if (tickets == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					Quaternion localRotation = transform.localRotation;
					Settle(ticket3, (Vector3)(&obj2), (Quaternion)(&x));
					list2 = tickets;
					num++;
					if (tickets == null)
					{
						break;
					}
					x = localRotation.x;
					obj2 = obj3;
					num2 = num;
					continue;
				}
				return ticket;
			}
		}
		goto IL_02e8;
		IL_02e8:
		return (Ticket)(object)new NullReferenceException();
	}

	private void UncoverTopTicket()
	{
		//IL_0047: Expected Obj, but got I4
		List<Ticket> list = tickets;
		if (list._size > 0)
		{
			object obj = list._size - 1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Ticket ticket = default;
			TicketCovering covering = ticket.Covering;
			covering.Uncover();
		}
	}

	private void CoverTicketsUnder(Ticket ticket)
	{
		//IL_0026: Expected Obj, but got I4
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		bool flag = (nint)tickets < 0;
		int num = ((List<System.__Canon>)(object)tickets).LastIndexOf((System.__Canon)(object)ticket);
		object obj = num - 1;
		if (flag)
		{
			return;
		}
		Ticket ticket2 = default;
		TicketCovering covering2;
		Ticket ticket3 = default;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			TicketCovering covering = ticket2.Covering;
			if (!covering.IsCovered__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				covering2 = ticket3.Covering;
				covering2.Cover();
				obj--;
				continue;
			}
			break;
		}
		while ((nint)covering2 >= 0);
	}

	private unsafe void SettleFrom(int index)
	{
		//IL_009f: Expected VT, but got Ref
		//IL_009f: Expected VT, but got Ref
		List<Ticket> list = tickets;
		int num = index;
		int num2 = index;
		Component component = default;
		Ticket ticket = default;
		object obj = default;
		float x = default;
		object obj2 = default;
		while (num < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Transform transform = component.transform;
			Vector3 localPosition = transform.localPosition;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Quaternion localRotation = transform.localRotation;
			Settle(ticket, (Vector3)(&obj), (Quaternion)(&x));
			list = tickets;
			num2++;
			x = localRotation.x;
			obj = obj2;
			num = num2;
		}
	}

	private unsafe void Settle(Ticket ticket, Vector3 localPosition, Quaternion localRotation)
	{
		//IL_00dd: Expected VT, but got Ref
		//IL_00dd: Expected VT, but got Ref
		//IL_008d: Expected VT, but got Ref
		//IL_008d: Expected VT, but got Ref
		_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass24_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.ticket = ticket;
		object obj = default;
		object obj2 = default;
		float duration = default;
		TweenCallback onArrived = default;
		if (!isInHands)
		{
			Transform stack = transform;
			TweenCallback tweenCallback = () =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.CoverTicketsUnder(CS_0024_003C_003E8__locals8.ticket);
			};
			CS_0024_003C_003E8__locals8.ticket.Stow(stack, (Vector3)(&obj), (Quaternion)(&obj2), duration, onArrived);
		}
		else
		{
			Transform stack2 = transform;
			TweenCallback tweenCallback2 = () =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.CoverTicketsUnder(CS_0024_003C_003E8__locals8.ticket);
			};
			CS_0024_003C_003E8__locals8.ticket.Stow(stack2, (Vector3)(&obj), (Quaternion)(&obj2), duration, onArrived);
		}
	}

	public TicketStack()
	{
		List<Ticket> list = new List<Ticket>();
		tickets = list;
		base._002Ector();
	}
}
