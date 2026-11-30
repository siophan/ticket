using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketScanners.Common;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.PrizeBoards;

public class PrizeBoard : MonoBehaviour, IInjectable
{
	private TMP_Text multiplierText;

	private LocalizedString multiplierFormat;

	private TicketScannerConfig scannerConfig;

	private IUpgradesService upgradesService;

	private void Construct(IConfigsProvider configsProvider, IUpgradesService upgradesService)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00fd: Expected Obj, but got I
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v121 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdi_v1 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v3+8]");
		TicketScannerConfig config = ((IConfigsProvider)0).GetConfig<TicketScannerConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v138 @ rax_v4 (GameScripts.TicketScanners.Common.TicketScannerConfig)+8] (should have been resolved before IL gen)");
		TicketScannerConfig ticketScannerConfig = default;
		scannerConfig = ticketScannerConfig;
		this.upgradesService = upgradesService;
	}

	private unsafe void Start()
	{
		TicketScannerConfig.ScanMultiplier[] faces = BuildFaces();
		ShowMultiplierRange(faces);
		Action<UpgradeRank> action = OnUpgradePurchased;
		action._002Ector((object)this, (IntPtr)(nint)__ldftn(PrizeBoard.OnUpgradePurchased));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<Locale> value = ShowInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value;
	}

	private void OnDestroy()
	{
		Action<UpgradeRank> action = OnUpgradePurchased;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<Locale> value = ShowInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
	}

	private void ShowInLanguage(Locale language)
	{
		TicketScannerConfig.ScanMultiplier[] array = BuildFaces();
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 12 Invalid \"Jump target not found in method: 0x1806EDBF0\"");
	}

	private void OnUpgradePurchased(UpgradeRank rank)
	{
		TicketScannerConfig.ScanMultiplier[] array = BuildFaces();
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 12 Invalid \"Jump target not found in method: 0x1806EDBF0\"");
	}

	private TicketScannerConfig.ScanMultiplier[] BuildFaces()
	{
		//IL_0080: Expected I4, but got Obj
		if (upgradesService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si esi,xmm0\"");
			if (upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si r8d,xmm0\"");
				int jackpotMultiplier = default;
				if ((object)scannerConfig != null)
				{
					return scannerConfig.BuildFaces(jackpotMultiplier, (int)upgradesService);
				}
			}
		}
		return (TicketScannerConfig.ScanMultiplier[])(object)new NullReferenceException();
	}

	private void ShowMultiplierRange(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces)
	{
		//IL_050b: Expected Obj, but got I8
		//IL_0514: Expected Obj, but got I4
		//IL_0660: Expected I, but got Obj
		//IL_0068: Expected I, but got Obj
		//IL_0015: Expected Obj, but got I
		//IL_0379: Expected I4, but got Obj
		//IL_0099: Expected I, but got Obj
		//IL_02b2: Expected Obj, but got I
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Expected Obj, but got Unknown
		//IL_040f: Expected I4, but got Obj
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_03a7: Expected I, but got Obj
		//IL_03b7: Expected Obj, but got I
		//IL_03de: Expected I, but got Obj
		//IL_0124: Expected I, but got Obj
		//IL_00d1: Expected Obj, but got I
		//IL_043d: Expected I, but got Obj
		//IL_044d: Expected Obj, but got I
		//IL_0474: Expected I, but got Obj
		//IL_0173: Expected I, but got Obj
		//IL_02f5: Expected Obj, but got I
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected Obj, but got Unknown
		//IL_04c1: Expected I, but got Obj
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_01a7: Expected Obj, but got I
		//IL_020f: Expected I, but got Obj
		//IL_0338: Expected Obj, but got I
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected Obj, but got Unknown
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Expected Obj, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_028a: Expected Obj, but got I
		bool flag = faces == null;
		IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList = faces;
		PrizeBoard prizeBoard = this;
		IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList2 = null;
		IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList3 = null;
		object obj = 2147483648L;
		object obj2 = 2147483647;
		if (!flag)
		{
			object obj8 = default;
			object obj9 = default;
			object obj10 = default;
			object obj16 = default;
			object obj17 = default;
			object obj19 = default;
			object obj25 = default;
			object obj26 = default;
			object obj27 = default;
			object obj29 = default;
			object obj31 = default;
			object obj33 = default;
			while (true)
			{
				nint num = (nint)faces;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0051;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+90]");
				object obj3 = 0;
				IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList4 = null;
				while (true)
				{
					object obj4 = (object)readOnlyList4 + (object)readOnlyList4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ r8_v18+v170 @ rax_v42*8]");
					if (0 == (nint)typeof(IReadOnlyCollection<TicketScannerConfig.ScanMultiplier>))
					{
						break;
					}
					readOnlyList4 = (IReadOnlyList<TicketScannerConfig.ScanMultiplier>)(readOnlyList4 + 1);
					IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList5 = readOnlyList4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v152 @ r10_v2 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
					if ((nint)readOnlyList5 < 0)
					{
						continue;
					}
					goto IL_0051;
				}
				object obj5 = (object)readOnlyList4 + (object)readOnlyList4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ r8_v18+8+v274 @ rcx_v39*8]");
				object obj6 = (nint)0 + (nint)19;
				object obj7 = obj6 << 4;
				obj8 = obj7 + num;
				goto IL_0060;
				IL_01f8:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_0207;
				IL_011c:
				nint num2 = (nint)obj9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v428 @ rax_v17+8]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v428 @ rax_v17] (should have been resolved before IL gen)");
				bool flag2 = obj10 == null;
				readOnlyList = readOnlyList3;
				prizeBoard = (PrizeBoard)faces;
				if (flag2)
				{
					break;
				}
				nint num4 = (nint)faces;
				object obj11 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rax_v18+10]");
				if ((nint)obj11 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rax_v18+10]");
					obj2 = 0;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_01f8;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+90]");
				num2 = 0;
				IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList6 = null;
				while (true)
				{
					object obj12 = (object)readOnlyList6 + (object)readOnlyList6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v617 @ r9_v8 (Il2CppClass<System.Collections.Generic.IReadOnlyCollection`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+v619 @ rax_v25*8]");
					if (0 == (nint)typeof(IReadOnlyList<TicketScannerConfig.ScanMultiplier>))
					{
						break;
					}
					readOnlyList6 = (IReadOnlyList<TicketScannerConfig.ScanMultiplier>)(readOnlyList6 + 1);
					IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList7 = readOnlyList6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v4 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
					if ((nint)readOnlyList7 < 0)
					{
						continue;
					}
					goto IL_01f8;
				}
				object obj13 = (object)readOnlyList6 + (object)readOnlyList6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v617 @ r9_v8 (Il2CppClass<System.Collections.Generic.IReadOnlyCollection`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+8+v716 @ rcx_v26*8]");
				object obj14 = (nint)0 + (nint)19;
				object obj15 = obj14 << 4;
				obj16 = obj15 + num4;
				goto IL_0207;
				IL_0207:
				num2 = (nint)obj16;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v713 @ rax_v19+8]");
				num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v713 @ rax_v19] (should have been resolved before IL gen)");
				bool flag3 = obj17 == null;
				readOnlyList = readOnlyList3;
				prizeBoard = (PrizeBoard)faces;
				if (flag3)
				{
					break;
				}
				object obj18 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rax_v20+10]");
				if ((nint)obj18 <= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rax_v20+10]");
					obj = 0;
				}
				readOnlyList3 = (IReadOnlyList<TicketScannerConfig.ScanMultiplier>)(readOnlyList3 + 1);
				readOnlyList2 = readOnlyList3;
				continue;
				IL_0051:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_0060;
				IL_0060:
				num3 = (nint)obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v271 @ rax_v3] (should have been resolved before IL gen)");
				if (System.Runtime.CompilerServices.Unsafe.As<IReadOnlyList<TicketScannerConfig.ScanMultiplier>, UIntPtr>(ref readOnlyList2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19))
				{
					nint num5 = (nint)faces;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_010d;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+90]");
					object obj20 = 0;
					IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList8 = null;
					while (true)
					{
						object obj21 = (object)readOnlyList8 + (object)readOnlyList8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ r8_v15+v329 @ rcx_v32*8]");
						if (0 == (nint)typeof(IReadOnlyList<TicketScannerConfig.ScanMultiplier>))
						{
							break;
						}
						readOnlyList8 = (IReadOnlyList<TicketScannerConfig.ScanMultiplier>)(readOnlyList8 + 1);
						IReadOnlyList<TicketScannerConfig.ScanMultiplier> readOnlyList9 = readOnlyList8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ r10_v3 (Il2CppClass<System.Collections.Generic.IReadOnlyList`1<GameScripts.TicketScanners.Common.TicketScannerConfig+ScanMultiplier>>)+126]");
						if ((nint)readOnlyList9 < 0)
						{
							continue;
						}
						goto IL_010d;
					}
					object obj22 = (object)readOnlyList8 + (object)readOnlyList8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v324 @ r8_v15+8+v431 @ rcx_v34*8]");
					object obj23 = (nint)0 + (nint)19;
					object obj24 = obj23 << 4;
					obj9 = obj24 + num5;
					goto IL_011c;
				}
				TMP_Text tMP_Text = multiplierText;
				object[] array = new object[2];
				PrizeBoard prizeBoard2 = (PrizeBoard)(object)(int)obj25;
				if ((object)prizeBoard2 != null)
				{
					nint num6 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v576 @ rdx_v16 (Il2CppClass<System.Object[]>)+40]");
					readOnlyList = (IReadOnlyList<TicketScannerConfig.ScanMultiplier>)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag4 = obj26 == null;
					num2 = (nint)typeof(IReadOnlyCollection<TicketScannerConfig.ScanMultiplier>);
					prizeBoard = prizeBoard2;
					if (flag4)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						throw obj27;
					}
				}
				array[0] = prizeBoard2;
				object obj28 = (int)obj29;
				if (obj28 != null)
				{
					nint num7 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v748 @ rdx_v14 (Il2CppClass<System.Object[]>)+40]");
					object obj30 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag5 = obj31 == null;
					num2 = (nint)typeof(IReadOnlyCollection<TicketScannerConfig.ScanMultiplier>);
					object obj32 = obj28;
					if (flag5)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						throw obj33;
					}
				}
				array[1] = obj28;
				string localizedString = multiplierFormat.GetLocalizedString(array);
				nint num8 = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v761 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
				return;
				IL_010d:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
				goto IL_011c;
			}
		}
		throw new NullReferenceException();
	}

	public PrizeBoard()
	{
		LocalizedString localizedString = new LocalizedString();
		multiplierFormat = localizedString;
		base._002Ector();
	}
}
