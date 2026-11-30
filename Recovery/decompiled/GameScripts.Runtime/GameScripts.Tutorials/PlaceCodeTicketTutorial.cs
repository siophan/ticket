using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Services.TutorialService;
using GameScripts.TicketRooms;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Tutorials;

[Serializable]
public class PlaceCodeTicketTutorial : SpotlightTutorial
{
	public PlaceCodeTicketTutorial()
	{
		base.settleDelay = 1f;
		((Tutorial)this)._002Ector();
	}

	private PlaceCodeTicketTutorial(PlaceCodeTicketTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
	{
		base.settleDelay = 1f;
		base._002Ector(config, tutorialService);
		base.action = ((SpotlightTutorial)authored).action;
		base.settleDelay = ((SpotlightTutorial)authored).settleDelay;
	}

	public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
	{
		PlaceCodeTicketTutorial placeCodeTicketTutorial = (PlaceCodeTicketTutorial)new Tutorial(config, tutorialService);
		((SpotlightTutorial)placeCodeTicketTutorial).settleDelay = 1f;
		if (this != null)
		{
			((SpotlightTutorial)placeCodeTicketTutorial).action = base.action;
			((SpotlightTutorial)placeCodeTicketTutorial).settleDelay = base.settleDelay;
			return placeCodeTicketTutorial;
		}
		return (Tutorial)(object)new NullReferenceException();
	}

	protected override bool IsDone(TicketRoom room)
	{
		//IL_01ce: Expected I4, but got Obj
		//IL_005e: Expected Obj, but got I4
		//IL_0067: Expected Obj, but got I4
		//IL_007d: Expected I, but got Obj
		//IL_00b5: Expected Obj, but got I
		//IL_00be: Expected Obj, but got I4
		//IL_0184: Expected Obj, but got I
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		if ((object)room != null)
		{
			CodeStand codeStand = room.codeStand;
			if ((object)room.codeStand != null)
			{
				CodeStandSlot[] slots = codeStand.slots;
				bool flag = codeStand.slots == null;
				object obj = 0;
				object obj2 = 0;
				if (!flag)
				{
					object obj3 = default;
					CodeStandSlot codeStandSlot = default;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
						{
							nint num = (nint)slots;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v4 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+126]");
							if ((nint)0 >= (nint)0)
							{
								goto IL_00f5;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v4 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+90]");
							object obj4 = 0;
							object obj5 = 0;
							while (true)
							{
								object obj6 = obj5 + obj5;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ r8_v9+v222 @ rcx_v13*8]");
								if (0 == (nint)typeof(IReadOnlyList<CodeStandSlot>))
								{
									break;
								}
								obj5++;
								object obj7 = obj5;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v4 (Il2CppClass<GameScripts.Vaults.CodeStandSlot[]>)+126]");
								if ((nint)obj7 < 0)
								{
									continue;
								}
								goto IL_00f5;
							}
							object obj8 = obj5 + obj5;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v217 @ r8_v9+8+v279 @ rcx_v15*8]");
							object obj9 = (nint)0 + (nint)19;
							object obj10 = obj9 << 4;
							object obj11 = obj10 + num;
							goto IL_0104;
						}
						return false;
						IL_0104:
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v276 @ rax_v9] (should have been resolved before IL gen)");
						if ((object)codeStandSlot == null)
						{
							break;
						}
						if (!codeStandSlot.IsTaken)
						{
							obj2++;
							obj = obj2;
							continue;
						}
						return true;
						IL_00f5:
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
						goto IL_0104;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	protected override bool IsDue(TicketRoom room)
	{
		//IL_0064: Expected I4, but got Obj
		if ((object)room != null && (object)room.playerHands != null)
		{
			return room.playerHands.HasStackedCodeTicket;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	protected override Collider FindTarget(TicketRoom room)
	{
		if ((object)room != null)
		{
			CodeStand codeStand = room.codeStand;
			if ((object)room.codeStand != null)
			{
				return codeStand.Body__BackingField;
			}
		}
		return (Collider)(object)new NullReferenceException();
	}

	protected override bool IsStillTarget(TicketRoom room, Collider target)
	{
		return true;
	}
}
