using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Croupiers;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.TicketScanners.Common;

public class TicketScannerStack : MonoBehaviour, IInjectable
{
	private float sendInterval = 0.2f;

	private CroupierConfig croupierConfig;

	private TicketStack stack;

	private TicketRoom room;

	private float nextSendTime;

	public IReadOnlyList<Ticket> Tickets
	{
		get
		{
			TicketStack ticketStack = Stack;
			if ((object)ticketStack != null)
			{
				return ticketStack.tickets;
			}
			return (IReadOnlyList<Ticket>)new NullReferenceException();
		}
	}

	private TicketStack Stack
	{
		get
		{
			if ((bool)stack)
			{
				return stack;
			}
			return stack = GetComponent<TicketStack>();
		}
	}

	private TicketRoom Room
	{
		get
		{
			if ((bool)room)
			{
				return room;
			}
			return room = GetComponentInParent<TicketRoom>();
		}
	}

	private void Construct(IConfigsProvider configsProvider)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r8_v5+v63 @ rax_v11*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r8_v5+8+v118 @ rdx_v8*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdi_v1 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ rax_v3+8]");
		CroupierConfig config = ((IConfigsProvider)0).GetConfig<CroupierConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v135 @ rax_v4 (GameScripts.Croupiers.CroupierConfig)+8] (should have been resolved before IL gen)");
		CroupierConfig croupierConfig = default;
		this.croupierConfig = croupierConfig;
	}

	private void Update()
	{
		SendTopTicketToMachineShortOfTickets();
	}

	public void Add(Ticket ticket)
	{
		TicketStack ticketStack = Stack;
		ticketStack.Push(ticket);
	}

	public unsafe void RestoreTicket(Ticket ticket)
	{
		//IL_004e: Expected VT, but got Ref
		//IL_004e: Expected VT, but got Ref
		Transform transform = base.transform;
		Vector3 position = transform.position;
		Transform transform2 = base.transform;
		Quaternion rotation = transform2.rotation;
		object obj = default;
		object obj2 = default;
		ticket.PlaceAt((Vector3)(&obj), (Quaternion)(&obj2));
		TicketStack ticketStack = Stack;
		ticketStack.Push(ticket);
	}

	private unsafe void SendTopTicketToMachineShortOfTickets()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_00fa: Expected VT, but got Ref
		//IL_0155: Expected Obj, but got I
		//IL_02ad: Expected VT, but got Ref
		//IL_02ba: Expected Ref, but got VT
		//IL_02ce: Expected Obj, but got Ref
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		TicketStack ticketStack = Stack;
		int num = ticketStack.FindTopIndex(false);
		if (num < 0)
		{
			return;
		}
		float time = Time.time;
		if (nextSendTime > time)
		{
			return;
		}
		TicketRoom ticketRoom = Room;
		if (!ticketRoom.IsRestored__BackingField)
		{
			return;
		}
		TicketRoom ticketRoom2 = Room;
		CroupierConfig croupierConfig = this.croupierConfig;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		ref TicketScanner nearest = ref System.Runtime.CompilerServices.Unsafe.As<object, TicketScanner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 127));
		Vector3 point = (Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 41));
		_ = position.x;
		_ = position.z;
		if (ticketRoom2.TryFindTicketScannerHoldingFewerThan(croupierConfig.TicketsKeptPerMachine__BackingField, point, out nearest))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rbp_v1+7F]");
			TicketScanner ticketScanner = (TicketScanner)0;
			TicketStack ticketStack2 = Stack;
			int index = ticketStack2.FindTopIndex(false);
			Ticket ticket = ticketStack2.TakeAt(index);
			List<System.__Canon> queuedTickets = (List<System.__Canon>)(object)ticketScanner.queuedTickets;
			_ = 0;
			int version = queuedTickets._version + 1;
			queuedTickets._version = version;
			System.__Canon[] items = queuedTickets._items;
			if (queuedTickets._size >= items.Length)
			{
				queuedTickets.AddWithResize((System.__Canon)(object)ticket);
			}
			else
			{
				int size = queuedTickets._size + 1;
				queuedTickets._size = size;
				int num2 = default;
				items[num2] = (System.__Canon)(object)ticket;
			}
			ticketScanner.ShowQueueFill();
			CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(ticketScanner);
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 4294967295L;
			ref TicketScanner._003CTakeInAsync_003Ed__62 stateMachine = ref System.Runtime.CompilerServices.Unsafe.As<object, TicketScanner._003CTakeInAsync_003Ed__62>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
			AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = (AsyncUniTaskVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 1));
			((AsyncUniTaskVoidMethodBuilder*)asyncUniTaskVoidMethodBuilder)->Start(ref stateMachine);
			_ = 0;
			object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 119));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			float time2 = Time.time;
			float num3 = time2 + sendInterval;
			nextSendTime = num3;
		}
	}
}
