using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Players;
using GameScripts.Services.TutorialService;
using GameScripts.TicketRooms;
using GameScripts.TicketScanners.Common;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Tutorials;

[Serializable]
public class SendTicketTutorial : SpotlightTutorial
{
	public SendTicketTutorial()
	{
		base.settleDelay = 1f;
		((Tutorial)this)._002Ector();
	}

	private SendTicketTutorial(SendTicketTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
	{
		base.settleDelay = 1f;
		base._002Ector(config, tutorialService);
		base.action = ((SpotlightTutorial)authored).action;
		base.settleDelay = ((SpotlightTutorial)authored).settleDelay;
	}

	public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
	{
		SendTicketTutorial sendTicketTutorial = (SendTicketTutorial)new Tutorial(config, tutorialService);
		((SpotlightTutorial)sendTicketTutorial).settleDelay = 1f;
		if (this != null)
		{
			((SpotlightTutorial)sendTicketTutorial).action = base.action;
			((SpotlightTutorial)sendTicketTutorial).settleDelay = base.settleDelay;
			return sendTicketTutorial;
		}
		return (Tutorial)(object)new NullReferenceException();
	}

	protected override bool IsDone(TicketRoom room)
	{
		//IL_0229: Expected I4, but got Obj
		//IL_0232: Expected Obj, but got I4
		//IL_023b: Expected Obj, but got I4
		//IL_00b5: Expected I, but got Obj
		//IL_00ed: Expected Obj, but got I
		//IL_00f6: Expected Obj, but got I4
		//IL_01ed: Expected Obj, but got I
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		if ((object)room != null)
		{
			if (room.PaidTicketCount__BackingField > 0)
			{
				goto IL_0042;
			}
			object obj = 0;
			object obj2 = 0;
			object obj3 = default;
			object obj12 = default;
			object obj13 = default;
			while (room.ticketScanners != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					TicketScanner[] ticketScanners = room.ticketScanners;
					if (room.ticketScanners == null)
					{
						break;
					}
					nint num = (nint)ticketScanners;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_012d;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
					object obj4 = 0;
					object obj5 = 0;
					while (true)
					{
						object obj6 = obj5 + obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r8_v10+v269 @ rcx_v13*8]");
						if (0 == (nint)typeof(IReadOnlyList<TicketScanner>))
						{
							break;
						}
						obj5++;
						object obj7 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
						if ((nint)obj7 < 0)
						{
							continue;
						}
						goto IL_012d;
					}
					object obj8 = obj5 + obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ r8_v10+8+v325 @ rcx_v15*8]");
					object obj9 = (nint)0 + (nint)19;
					object obj10 = obj9 << 4;
					object obj11 = obj10 + num;
					goto IL_013c;
				}
				return false;
				IL_013c:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v326 @ rax_v9] (should have been resolved before IL gen)");
				if (obj12 == null)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rax_v10+60]");
				if ((nint)0 == 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if ((nint)obj13 <= 0)
				{
					obj++;
					obj2 = obj;
					continue;
				}
				goto IL_0042;
				IL_012d:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_013c;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0042:
		return true;
	}

	protected override bool IsDue(TicketRoom room)
	{
		//IL_01c6: Expected I4, but got Obj
		//IL_004c: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_006b: Expected I, but got Obj
		//IL_00a3: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I4
		//IL_017c: Expected Obj, but got I
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		if ((object)room != null && (object)room.playerHands != null)
		{
			IReadOnlyList<Ticket> stackedTickets = room.playerHands.StackedTickets;
			bool flag = stackedTickets == null;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = default;
				object obj12 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
					{
						nint num = (nint)stackedTickets;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_00e3;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+90]");
						object obj4 = 0;
						object obj5 = 0;
						while (true)
						{
							object obj6 = obj5 + obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ r8_v9+v221 @ rcx_v13*8]");
							if (0 == (nint)typeof(IReadOnlyList<Ticket>))
							{
								break;
							}
							obj5++;
							object obj7 = obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+126]");
							if ((nint)obj7 < 0)
							{
								continue;
							}
							goto IL_00e3;
						}
						object obj8 = obj5 + obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ r8_v9+8+v278 @ rcx_v15*8]");
						object obj9 = (nint)0 + (nint)19;
						object obj10 = obj9 << 4;
						object obj11 = obj10 + num;
						goto IL_00f2;
					}
					return false;
					IL_00f2:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v275 @ rax_v10] (should have been resolved before IL gen)");
					if (obj12 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rax_v11+A4]");
					if ((nint)0 != -1)
					{
						obj2++;
						obj = obj2;
						continue;
					}
					return true;
					IL_00e3:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_00f2;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	protected unsafe override Collider FindTarget(TicketRoom room)
	{
		//IL_0079: Expected VT, but got Ref
		if ((object)room != null && (object)room.playerHands != null)
		{
			Transform transform = room.playerHands.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				object obj = default;
				if (!room.TryFindTicketScannerHoldingFewerThan(2147483647, (Vector3)(&obj), out var nearest))
				{
					return null;
				}
				if ((object)nearest != null)
				{
					return nearest.GetComponent<Collider>();
				}
			}
		}
		return (Collider)(object)new NullReferenceException();
	}

	protected override bool IsStillTarget(TicketRoom room, Collider target)
	{
		//IL_00b5: Expected I4, but got Obj
		if ((bool)target)
		{
			if ((object)target != null)
			{
				if (!target.TryGetComponent<TicketScanner>(out var component))
				{
					goto IL_00a1;
				}
				if ((object)component != null)
				{
					return component.HasRoom;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_00a1;
		IL_00a1:
		return false;
	}

	private static bool HasQueuedTicket(TicketRoom room)
	{
		//IL_01ff: Expected Obj, but got I4
		//IL_0208: Expected Obj, but got I4
		//IL_01e7: Expected I4, but got Obj
		//IL_0065: Expected I, but got Obj
		//IL_009d: Expected Obj, but got I
		//IL_00a6: Expected Obj, but got I4
		//IL_019d: Expected Obj, but got I
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		bool flag = (object)room == null;
		object obj = 0;
		object obj2 = 0;
		if (!flag)
		{
			object obj3 = default;
			object obj12 = default;
			object obj13 = default;
			while (room.ticketScanners != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					TicketScanner[] ticketScanners = room.ticketScanners;
					if (room.ticketScanners == null)
					{
						break;
					}
					nint num = (nint)ticketScanners;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_00dd;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
					object obj4 = 0;
					object obj5 = 0;
					while (true)
					{
						object obj6 = obj5 + obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r8_v9+v234 @ rcx_v12*8]");
						if (0 == (nint)typeof(IReadOnlyList<TicketScanner>))
						{
							break;
						}
						obj5++;
						object obj7 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
						if ((nint)obj7 < 0)
						{
							continue;
						}
						goto IL_00dd;
					}
					object obj8 = obj5 + obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v229 @ r8_v9+8+v290 @ rcx_v14*8]");
					object obj9 = (nint)0 + (nint)19;
					object obj10 = obj9 << 4;
					object obj11 = obj10 + num;
					goto IL_00ec;
				}
				return false;
				IL_00ec:
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v287 @ rax_v7] (should have been resolved before IL gen)");
				if (obj12 == null)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v8+60]");
				if ((nint)0 == 0)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				if ((nint)obj13 <= 0)
				{
					obj++;
					obj2 = obj;
					continue;
				}
				return true;
				IL_00dd:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_00ec;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private static bool HasStackedPrizeTicket(PlayerHands hands)
	{
		//IL_01a4: Expected I4, but got Obj
		//IL_002a: Expected Obj, but got I4
		//IL_0033: Expected Obj, but got I4
		//IL_0049: Expected I, but got Obj
		//IL_0081: Expected Obj, but got I
		//IL_008a: Expected Obj, but got I4
		//IL_015a: Expected Obj, but got I
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		if ((object)hands != null)
		{
			IReadOnlyList<Ticket> stackedTickets = hands.StackedTickets;
			bool flag = stackedTickets == null;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = default;
				object obj12 = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
					{
						nint num = (nint)stackedTickets;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_00c1;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+90]");
						object obj4 = 0;
						object obj5 = 0;
						while (true)
						{
							object obj6 = obj5 + obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ r8_v9+v210 @ rcx_v13*8]");
							if (0 == (nint)typeof(IReadOnlyList<Ticket>))
							{
								break;
							}
							obj5++;
							object obj7 = obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.Tickets.Ticket>>)+126]");
							if ((nint)obj7 < 0)
							{
								continue;
							}
							goto IL_00c1;
						}
						object obj8 = obj5 + obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ r8_v9+8+v267 @ rcx_v15*8]");
						object obj9 = (nint)0 + (nint)19;
						object obj10 = obj9 << 4;
						object obj11 = obj10 + num;
						goto IL_00d0;
					}
					return false;
					IL_00d0:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v264 @ rax_v10] (should have been resolved before IL gen)");
					if (obj12 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ rax_v11+A4]");
					if ((nint)0 != -1)
					{
						obj2++;
						obj = obj2;
						continue;
					}
					return true;
					IL_00c1:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_00d0;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
