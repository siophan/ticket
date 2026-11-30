using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Services.TutorialService;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Tutorials;

[Serializable]
public class TakeTicketTutorial : SpotlightTutorial
{
	protected override LayerMask SightBlockers
	{
		get
		{
			//IL_0006: Expected VT, but got I4
			return (LayerMask)0;
		}
	}

	public TakeTicketTutorial()
	{
		base.settleDelay = 1f;
		((Tutorial)this)._002Ector();
	}

	private TakeTicketTutorial(TakeTicketTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
	{
		base.settleDelay = 1f;
		base._002Ector(config, tutorialService);
		base.action = ((SpotlightTutorial)authored).action;
		base.settleDelay = ((SpotlightTutorial)authored).settleDelay;
	}

	public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
	{
		TakeTicketTutorial takeTicketTutorial = (TakeTicketTutorial)new Tutorial(config, tutorialService);
		((SpotlightTutorial)takeTicketTutorial).settleDelay = 1f;
		if (this != null)
		{
			((SpotlightTutorial)takeTicketTutorial).action = base.action;
			((SpotlightTutorial)takeTicketTutorial).settleDelay = base.settleDelay;
			return takeTicketTutorial;
		}
		return (Tutorial)(object)new NullReferenceException();
	}

	protected override bool IsDone(TicketRoom room)
	{
		//IL_00aa: Expected I4, but got Obj
		if ((object)room != null)
		{
			int takenCardCount = room.TakenCardCount;
			int num = takenCardCount ^ takenCardCount;
			int num2 = takenCardCount & num;
			bool flag = num2 < 0;
			bool flag2 = takenCardCount < 0;
			bool flag3 = takenCardCount == 0;
			bool flag4 = flag2 == flag;
			bool flag5 = !flag3;
			return flag5 & flag4;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	protected override bool IsDue(TicketRoom room)
	{
		//IL_00d1: Expected I4, but got Obj
		if ((object)room != null && (object)room.playerHands != null)
		{
			int freeCarryRoom = room.playerHands.FreeCarryRoom;
			int num = freeCarryRoom ^ freeCarryRoom;
			int num2 = freeCarryRoom & num;
			bool flag = num2 < 0;
			bool flag2 = freeCarryRoom < 0;
			bool flag3 = freeCarryRoom == 0;
			bool flag4 = flag2 == flag;
			bool flag5 = !flag3;
			return flag5 & flag4;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	protected override Collider FindTarget(TicketRoom room)
	{
		PileTicket pileTicket = FindNearestOpenCard(room);
		if (pileTicket != null)
		{
			if ((object)pileTicket != null)
			{
				return pileTicket.Collider;
			}
			return (Collider)(object)new NullReferenceException();
		}
		return null;
	}

	protected override bool IsStillTarget(TicketRoom room, Collider target)
	{
		//IL_00b5: Expected I4, but got Obj
		if ((bool)target)
		{
			if ((object)target != null)
			{
				if (!target.TryGetComponent<PileTicket>(out var component))
				{
					goto IL_00a1;
				}
				if ((object)component != null)
				{
					return component.IsOpen();
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_00a1;
		IL_00a1:
		return false;
	}

	private static PileTicket FindNearestOpenCard(TicketRoom room)
	{
		//IL_006c: Expected Obj, but got I4
		//IL_00f6: Expected I, but got Obj
		//IL_012e: Expected Obj, but got I
		//IL_0325: Expected Obj, but got I
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Expected Obj, but got Unknown
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected Obj, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_01e8: Expected Obj, but got I4
		if ((object)room != null && (object)room.playerHands != null)
		{
			Transform transform = room.playerHands.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				object obj = 0;
				float x = position.x;
				PileTicket pileTicket = null;
				PileTicket pileTicket2 = null;
				PileTicket result = null;
				float num = 3.4028235E+38f;
				object obj2 = default;
				TicketPile ticketPile = default;
				object obj9 = default;
				while (room.piles != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					if (System.Runtime.CompilerServices.Unsafe.As<PileTicket, UIntPtr>(ref pileTicket) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
					{
						List<TicketPile> piles = room.piles;
						if (room.piles == null)
						{
							break;
						}
						nint num2 = (nint)piles;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
						if ((nint)0 >= (nint)0)
						{
							goto IL_016a;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+90]");
						object obj3 = 0;
						PileTicket pileTicket3 = null;
						while (true)
						{
							object obj4 = (object)pileTicket3 + (object)pileTicket3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ r8_v14+v332 @ rax_v26*8]");
							if (0 == (nint)typeof(IReadOnlyList<TicketPile>))
							{
								break;
							}
							pileTicket3 = (PileTicket)(pileTicket3 + 1);
							PileTicket pileTicket4 = pileTicket3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ r10_v3 (Il2CppClass<System.Collections.Generic.List`1<GameScripts.TicketPiles.TicketPile>>)+126]");
							if ((nint)pileTicket4 < 0)
							{
								continue;
							}
							goto IL_016a;
						}
						object obj5 = (object)pileTicket3 + (object)pileTicket3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v329 @ r8_v14+8+v390 @ rcx_v23*8]");
						object obj6 = (nint)0 + (nint)19;
						object obj7 = obj6 << 4;
						object obj8 = obj7 + num2;
						goto IL_0179;
					}
					return result;
					IL_0179:
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v387 @ rax_v10] (should have been resolved before IL gen)");
					bool flag = (object)ticketPile == null;
					int num3 = 0;
					if (flag)
					{
						break;
					}
					while (true)
					{
						int cardCount = ticketPile.CardCount;
						if (num3 >= cardCount)
						{
							break;
						}
						PileTicket card = ticketPile.GetCard(num3);
						if (obj == null)
						{
							obj = 1;
						}
						if (card != null)
						{
							if ((object)card == null)
							{
								goto end_IL_03f6;
							}
							Vector3 centre = card.Centre;
							float num4 = centre.x - position.x;
							float num5 = centre.y - (float)obj9;
							float num6 = centre.z - position.z;
							float num7 = num4 * num4;
							float num8 = num5 * num5;
							x = num6 * num6;
							float num9 = num7 + num8;
							float num10 = num9 + x;
							if (num10 < num && card.IsOpen())
							{
								result = card;
								num = num10;
							}
						}
						num3++;
					}
					pileTicket2 = (PileTicket)(pileTicket2 + 1);
					pileTicket = pileTicket2;
					continue;
					IL_016a:
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
					goto IL_0179;
					continue;
					end_IL_03f6:
					break;
				}
			}
		}
		return (PileTicket)(object)new NullReferenceException();
	}
}
