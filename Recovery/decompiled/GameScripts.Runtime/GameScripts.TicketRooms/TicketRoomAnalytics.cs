using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketRooms;

public class TicketRoomAnalytics : MonoBehaviour, IInjectable
{
	private IAnalyticsService analyticsService;

	private TicketRoom room;

	private void Construct(IAnalyticsService analyticsService)
	{
		this.analyticsService = analyticsService;
	}

	private void Awake()
	{
		TicketRoom component = GetComponent<TicketRoom>();
		room = component;
	}

	private void Start()
	{
		//IL_0051: Expected Obj, but got I4
		//IL_005a: Expected Obj, but got I4
		//IL_0067: Expected I, but got Obj
		//IL_009f: Expected Obj, but got I
		//IL_00a8: Expected Obj, but got I4
		//IL_0241: Expected Obj, but got I
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_0140: Expected I, but got Obj
		//IL_0178: Expected Obj, but got I
		//IL_0181: Expected Obj, but got I4
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected Obj, but got Unknown
		//IL_0284: Expected Obj, but got I
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		Action value = ReportPaidTicketCount;
		room.OnRestored += value;
		Action value2 = ReportPaidTicketCount;
		room.OnPaidTicketCountChanged += value2;
		TicketRoom ticketRoom = room;
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		TicketScanner ticketScanner = default;
		while (true)
		{
			TicketScanner[] ticketScanners = ticketRoom.ticketScanners;
			nint num = (nint)ticketScanners;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00df;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r8_v18+v274 @ rax_v34*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketScanner>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_00df;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r8_v18+8+v332 @ rcx_v29*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_00ee;
			IL_00ee:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v329 @ rax_v12] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			TicketRoom ticketRoom2 = room;
			TicketScanner[] ticketScanners2 = ticketRoom2.ticketScanners;
			nint num2 = (nint)ticketScanners2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
				object obj12 = 0;
				object obj13 = 0;
				while (true)
				{
					object obj14 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ r8_v15+v368 @ rcx_v22*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketScanner>))
					{
						break;
					}
					obj13++;
					object obj15 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
					if ((nint)obj15 < 0)
					{
						continue;
					}
					goto IL_01b8;
				}
				object obj16 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ r8_v15+8+v424 @ rcx_v24*8]");
				object obj17 = (nint)0 + (nint)19;
				object obj18 = obj17 << 4;
				object obj19 = obj18 + num2;
				goto IL_01c7;
			}
			goto IL_01b8;
			IL_01b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_01c7;
			IL_01c7:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v421 @ rax_v16] (should have been resolved before IL gen)");
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> value3 = ReportPayout;
			ticketScanner.OnTicketPaidOut += value3;
			ticketRoom = room;
			obj++;
			obj2 = obj;
			continue;
			IL_00df:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00ee;
		}
	}

	private void OnDestroy()
	{
		//IL_0051: Expected Obj, but got I4
		//IL_005a: Expected Obj, but got I4
		//IL_0067: Expected I, but got Obj
		//IL_009f: Expected Obj, but got I
		//IL_00a8: Expected Obj, but got I4
		//IL_0241: Expected Obj, but got I
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_0140: Expected I, but got Obj
		//IL_0178: Expected Obj, but got I
		//IL_0181: Expected Obj, but got I4
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected Obj, but got Unknown
		//IL_0284: Expected Obj, but got I
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		Action value = ReportPaidTicketCount;
		room.OnRestored -= value;
		Action value2 = ReportPaidTicketCount;
		room.OnPaidTicketCountChanged -= value2;
		TicketRoom ticketRoom = room;
		object obj = 0;
		object obj2 = 0;
		object obj11 = default;
		TicketScanner ticketScanner = default;
		while (true)
		{
			TicketScanner[] ticketScanners = ticketRoom.ticketScanners;
			nint num = (nint)ticketScanners;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00df;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj4 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r8_v18+v274 @ rax_v34*8]");
				if (0 == (nint)typeof(IReadOnlyCollection<TicketScanner>))
				{
					break;
				}
				obj4++;
				object obj6 = obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r10_v3 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
				if ((nint)obj6 < 0)
				{
					continue;
				}
				goto IL_00df;
			}
			object obj7 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v271 @ r8_v18+8+v332 @ rcx_v29*8]");
			object obj8 = (nint)0 + (nint)19;
			object obj9 = obj8 << 4;
			object obj10 = obj9 + num;
			goto IL_00ee;
			IL_00ee:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v329 @ rax_v12] (should have been resolved before IL gen)");
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
			{
				break;
			}
			TicketRoom ticketRoom2 = room;
			TicketScanner[] ticketScanners2 = ticketRoom2.ticketScanners;
			nint num2 = (nint)ticketScanners2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
			if ((nint)0 < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+90]");
				object obj12 = 0;
				object obj13 = 0;
				while (true)
				{
					object obj14 = obj13 + obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ r8_v15+v368 @ rcx_v22*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketScanner>))
					{
						break;
					}
					obj13++;
					object obj15 = obj13;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v4 (Il2CppClass<GameScripts.TicketScanners.Common.TicketScanner[]>)+126]");
					if ((nint)obj15 < 0)
					{
						continue;
					}
					goto IL_01b8;
				}
				object obj16 = obj13 + obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v363 @ r8_v15+8+v424 @ rcx_v24*8]");
				object obj17 = (nint)0 + (nint)19;
				object obj18 = obj17 << 4;
				object obj19 = obj18 + num2;
				goto IL_01c7;
			}
			goto IL_01b8;
			IL_01b8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_01c7;
			IL_01c7:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v421 @ rax_v16] (should have been resolved before IL gen)");
			Action<TicketTierId, TicketScannerConfig.ScanMultiplier, Price> value3 = ReportPayout;
			ticketScanner.OnTicketPaidOut -= value3;
			ticketRoom = room;
			obj++;
			obj2 = obj;
			continue;
			IL_00df:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_00ee;
		}
	}

	private void ReportPaidTicketCount()
	{
		TicketRoom ticketRoom = room;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	private void ReportPayout(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
	{
		//IL_0057: Expected I8, but got I4
		//IL_0064: Expected I, but got Obj
		//IL_009c: Expected Obj, but got I
		//IL_00a5: Expected I8, but got I4
		//IL_0163: Expected Obj, but got I8
		//IL_0103: Expected Obj, but got I8
		//IL_0119: Expected Obj, but got I
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (payout.TryGet(CurrencyId.Bills, out var thisCurrency))
		{
			ulong amount = thisCurrency.Amount;
			ulong num = amount;
		}
		else
		{
			ulong num = 0uL;
		}
		IAnalyticsService analyticsService = this.analyticsService;
		nint num2 = (nint)analyticsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ r9_v3 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00dc;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ r9_v3 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+90]");
		object obj = 0;
		ulong num3 = 0uL;
		while (true)
		{
			object obj2 = num3 + num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r8_v7+v209 @ rax_v13*8]");
			if (0 == (nint)typeof(IAnalyticsManager))
			{
				break;
			}
			num3++;
			ulong num4 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ r9_v3 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
			if ((long)num4 < 0L)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj3 = num3 + num3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r8_v7+8+v264 @ rcx_v10*8]");
		object obj4 = (nint)0 + (nint)13;
		object obj5 = obj4 + 19;
		object obj6 = obj5 << 4;
		object obj7 = obj6 + num2;
		goto IL_00eb;
		IL_00eb:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v261 @ rax_v6] (should have been resolved before IL gen)");
		return;
		IL_00dc:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00eb;
	}
}
