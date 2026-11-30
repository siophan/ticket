using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.LuckyGlints;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Stats;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketRooms;

public class TicketRoomStats : MonoBehaviour, IInjectable
{
	private IPlayerProgressService playerProgressService;

	private TicketRoom room;

	private LuckyGlint luckyGlint;

	private void Construct(IPlayerProgressService playerProgressService)
	{
		this.playerProgressService = playerProgressService;
	}

	private void Awake()
	{
		TicketRoom component = GetComponent<TicketRoom>();
		room = component;
		LuckyGlint component2 = GetComponent<LuckyGlint>();
		luckyGlint = component2;
	}

	private void Start()
	{
		//IL_0027: Expected Obj, but got I4
		//IL_0030: Expected Obj, but got I4
		//IL_003d: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		//IL_007e: Expected Obj, but got I4
		//IL_0217: Expected Obj, but got I
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_0116: Expected I, but got Obj
		//IL_014e: Expected Obj, but got I
		//IL_0157: Expected Obj, but got I4
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_025a: Expected Obj, but got I
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected Obj, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		Action value = CountLuckyGlint;
		luckyGlint.OnGlintTaken += value;
		TicketRoom ticketRoom = room;
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		TicketScanner ticketScanner = default;
		while (true)
		{
			TicketScanner[] ticketScanners = ticketRoom.ticketScanners;
			nint num = (nint)ticketScanners;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00b5;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r8_v16+v252 @ rax_v31*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketScanner>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_00b5;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r8_v16+8+v310 @ rcx_v26*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_00c4;
			IL_00c4:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v307 @ rax_v9] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			TicketRoom ticketRoom2 = room;
			TicketScanner[] ticketScanners2 = ticketRoom2.ticketScanners;
			nint num2 = (nint)ticketScanners2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
				object obj12 = 0;
				object obj13 = 0;
				while (true)
				{
					object obj14 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ r8_v13+v346 @ rcx_v19*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketScanner>))
					{
						break;
					}
					obj13++;
					object obj15 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
					if ((nint)obj15 < 0)
					{
						continue;
					}
					goto IL_018e;
				}
				object obj16 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ r8_v13+8+v402 @ rcx_v21*8]");
				object obj17 = (nint)0 + (nint)19;
				object obj18 = obj17 << 4;
				object obj19 = obj18 + num2;
				goto IL_019d;
			}
			goto IL_018e;
			IL_018e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_019d;
			IL_019d:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v399 @ rax_v13] (should have been resolved before IL gen)");
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> value2 = CountPaidTicket;
			ticketScanner.OnTicketPaidOut += value2;
			ticketRoom = room;
			obj++;
			obj2 = obj;
			continue;
			IL_00b5:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00c4;
		}
	}

	private void OnDestroy()
	{
		//IL_0027: Expected Obj, but got I4
		//IL_0030: Expected Obj, but got I4
		//IL_003d: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		//IL_007e: Expected Obj, but got I4
		//IL_0217: Expected Obj, but got I
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_0116: Expected I, but got Obj
		//IL_014e: Expected Obj, but got I
		//IL_0157: Expected Obj, but got I4
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_025a: Expected Obj, but got I
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected Obj, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		Action value = CountLuckyGlint;
		luckyGlint.OnGlintTaken -= value;
		TicketRoom ticketRoom = room;
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		TicketScanner ticketScanner = default;
		while (true)
		{
			TicketScanner[] ticketScanners = ticketRoom.ticketScanners;
			nint num = (nint)ticketScanners;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00b5;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r8_v16+v252 @ rax_v31*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketScanner>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_00b5;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ r8_v16+8+v310 @ rcx_v26*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_00c4;
			IL_00c4:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v307 @ rax_v9] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			TicketRoom ticketRoom2 = room;
			TicketScanner[] ticketScanners2 = ticketRoom2.ticketScanners;
			nint num2 = (nint)ticketScanners2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
				object obj12 = 0;
				object obj13 = 0;
				while (true)
				{
					object obj14 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ r8_v13+v346 @ rcx_v19*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketScanner>))
					{
						break;
					}
					obj13++;
					object obj15 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
					if ((nint)obj15 < 0)
					{
						continue;
					}
					goto IL_018e;
				}
				object obj16 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ r8_v13+8+v402 @ rcx_v21*8]");
				object obj17 = (nint)0 + (nint)19;
				object obj18 = obj17 << 4;
				object obj19 = obj18 + num2;
				goto IL_019d;
			}
			goto IL_018e;
			IL_018e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_019d;
			IL_019d:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v399 @ rax_v13] (should have been resolved before IL gen)");
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> value2 = CountPaidTicket;
			ticketScanner.OnTicketPaidOut -= value2;
			ticketRoom = room;
			obj++;
			obj2 = obj;
			continue;
			IL_00b5:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00c4;
		}
	}

	private void CountPaidTicket(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
	{
		//IL_003f: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v4+58]");
		Price payout2 = default;
		((StatsData)0).CountPaidTicket(tier, face.Multiplier__BackingField, face.IsJackpot__BackingField, payout2);
	}

	private void CountLuckyGlint()
	{
		//IL_0025: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+58]");
		((StatsData)0).CountLuckyGlint();
	}
}
