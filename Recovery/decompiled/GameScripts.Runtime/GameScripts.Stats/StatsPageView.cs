using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.PlayerProgressService;
using GameScripts.StoryNotes;
using GameScripts.TicketTiers;
using GameScripts.UI.Common;
using GameScripts.UI.ProgressBars;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.Stats;

public class StatsPageView : UIPanel, IInjectable
{
	private StatRowView ticketsCleared;

	private ProgressBar clearedBar;

	private StatTierRowView[] tierRows;

	private StatRowView scratchedByYou;

	private StatRowView scratchedByCroupiers;

	private StatRowView luckyGlintsCaught;

	private StatRowView foilScratchedOff;

	private StatRowView earned;

	private StatRowView spent;

	private StatRowView biggestWin;

	private StatRowView jackpots;

	private StatRowView bestMultiplier;

	private StatRowView timePlayed;

	private StatRowView upgradesBought;

	private StatRowView storyNotesFound;

	private StatRowView codePiecesFound;

	private LocalizedString countFormat;

	private LocalizedString outOfFormat;

	private LocalizedString areaFormat;

	private LocalizedString multiplierFormat;

	private LocalizedString tierMultiplierFormat;

	private LocalizedString hoursFormat;

	private LocalizedString minutesFormat;

	private IPlayerProgressService playerProgressService;

	private IUpgradesService upgradesService;

	private IAnalyticsService analyticsService;

	private ILevelsService levelsService;

	private TicketTiersConfig tiersConfig;

	private StoryNotesConfig notesConfig;

	private void Construct(IPlayerProgressService playerProgressService, IUpgradesService upgradesService, IAnalyticsService analyticsService, ILevelsService levelsService, IConfigsProvider configsProvider)
	{
		//IL_00ba: Expected Obj, but got I
		//IL_005a: Expected Obj, but got I
		//IL_0063: Expected Obj, but got I4
		//IL_011b: Expected Obj, but got I
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		this.playerProgressService = playerProgressService;
		this.upgradesService = upgradesService;
		this.analyticsService = analyticsService;
		ILevelsService levelsService2 = default;
		this.levelsService = levelsService2;
		nint num = 0;
		object obj2 = default;
		object obj = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_009a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r8_v5+v82 @ rcx_v16*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v1+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_009a;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ r8_v5+8+v135 @ rdx_v14*8]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj8 = num2 + 0;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + obj;
		goto IL_00a9;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a9;
		IL_00a9:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ rax_v8+8]");
		TicketTiersConfig config = ((IConfigsProvider)0).GetConfig<TicketTiersConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v152 @ rax_v9 (GameScripts.TicketTiers.TicketTiersConfig)+8] (should have been resolved before IL gen)");
		TicketTiersConfig ticketTiersConfig = default;
		tiersConfig = ticketTiersConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		StoryNotesConfig storyNotesConfig = default;
		notesConfig = storyNotesConfig;
	}

	public void Show(int boughtUpgradeCount, int upgradeCount)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		PlayerProgress playerProgress = default;
		ShowTickets(playerProgress.Stats__BackingField);
		ShowBills(playerProgress.Stats__BackingField);
		ShowGame(playerProgress, boughtUpgradeCount, upgradeCount);
		ShowRoot();
	}

	public void Hide()
	{
		HideRoot();
	}

	private unsafe void ShowTickets(StatsData stats)
	{
		//IL_1506: Expected I, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_009c: Expected I, but got Obj
		//IL_00d3: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00fb: Expected Obj, but got I
		//IL_0120: Expected I, but got Obj
		//IL_0286: Expected Obj, but got I
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected Obj, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_013f: Expected Obj, but got I
		//IL_0166: Expected I, but got Obj
		//IL_01a7: Expected I4, but got Obj
		//IL_01d0: Expected I, but got Obj
		//IL_02d3: Expected I, but got Obj
		//IL_0211: Expected I, but got Obj
		//IL_0248: Expected I, but got Obj
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected Obj, but got Unknown
		//IL_036a: Expected Obj, but got I
		//IL_0391: Expected I, but got Obj
		//IL_02fd: Expected I, but got Obj
		//IL_030d: Expected Obj, but got I
		//IL_0334: Expected I, but got Obj
		//IL_03c8: Expected I, but got Obj
		//IL_03d0: Expected I, but got Obj
		//IL_03de: Expected I, but got Obj
		//IL_0406: Expected Obj, but got I
		//IL_0422: Expected I, but got Obj
		//IL_042a: Expected I, but got Obj
		//IL_0438: Expected I, but got Obj
		//IL_044e: Expected I, but got Obj
		//IL_0488: Expected Obj, but got I
		//IL_04a7: Expected I, but got Obj
		//IL_04c6: Expected Obj, but got I
		//IL_04de: Expected I, but got Obj
		//IL_052f: Expected F4, but got I4
		//IL_15b7: Expected I, but got Obj
		//IL_0572: Expected F4, but got I4
		//IL_05f0: Expected I, but got Obj
		//IL_0589: Invalid comparison between I4 and F4
		//IL_0615: Expected Obj, but got I4
		//IL_0626: Expected Obj, but got I4
		//IL_0635: Expected I, but got Obj
		//IL_05be: Expected F4, but got I4
		//IL_0e4c: Expected I4, but got Obj
		//IL_0e91: Expected I, but got Obj
		//IL_06a2: Expected Obj, but got I
		//IL_0f49: Expected Obj, but got I
		//IL_0f76: Expected Obj, but got I
		//IL_0fb2: Expected I, but got Obj
		//IL_103d: Expected I, but got Obj
		//IL_0fea: Expected Obj, but got I
		//IL_1117: Expected I, but got Obj
		//IL_10ea: Expected Obj, but got I
		//IL_1100: Unknown result type (might be due to invalid IL or missing references)
		//IL_1105: Expected Obj, but got Unknown
		//IL_1142: Expected I, but got Obj
		//IL_0ffd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1002: Expected Obj, but got Unknown
		//IL_1158: Expected I, but got Obj
		//IL_11a1: Expected Obj, but got I
		//IL_129b: Expected I, but got Obj
		//IL_11e3: Expected Obj, but got I
		//IL_082a: Expected I, but got Obj
		//IL_0832: Expected I4, but got Obj
		//IL_1210: Expected Obj, but got I
		//IL_1316: Expected Obj, but got I
		//IL_12c5: Expected I, but got Obj
		//IL_124d: Expected Obj, but got I
		//IL_1343: Expected Obj, but got I
		//IL_08cc: Expected I, but got Obj
		//IL_08d4: Expected I4, but got Obj
		//IL_127f: Expected I, but got Obj
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Expected Obj, but got Unknown
		//IL_088c: Expected I, but got Obj
		//IL_0894: Expected I4, but got Obj
		//IL_1380: Expected Obj, but got I
		//IL_0976: Expected I, but got Obj
		//IL_0900: Expected I, but got Obj
		//IL_0908: Expected I4, but got Obj
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Expected Obj, but got Unknown
		//IL_0a30: Expected I4, but got Obj
		//IL_13ca: Expected I4, but got F4
		//IL_13d3: Expected F4, but got I4
		//IL_0926: Expected Obj, but got I
		//IL_092b: Expected I, but got Obj
		//IL_0a61: Expected Obj, but got I
		//IL_0a75: Expected I, but got Obj
		//IL_0a7d: Expected I4, but got Obj
		//IL_1401: Expected I, but got Obj
		//IL_1411: Expected Obj, but got I
		//IL_142f: Expected I, but got Obj
		//IL_0aae: Expected I, but got Obj
		//IL_0ab6: Expected I4, but got Obj
		//IL_1484: Expected Obj, but got I
		//IL_0aff: Expected I, but got Obj
		//IL_14b1: Expected Obj, but got I
		//IL_0b65: Expected Obj, but got I
		//IL_0b84: Expected I4, but got Obj
		//IL_0b9a: Expected I, but got Obj
		//IL_0ba7: Expected I4, but got VT
		//IL_0bf0: Expected Obj, but got I
		//IL_0c18: Expected Obj, but got I
		//IL_0c28: Expected Obj, but got I
		//IL_0c44: Expected I, but got Obj
		//IL_0c51: Expected I4, but got Obj
		//IL_0c67: Expected I, but got Obj
		//IL_0c74: Expected I4, but got VT
		//IL_0c9e: Expected Obj, but got I
		//IL_0cd3: Expected I, but got Obj
		//IL_0d0c: Expected I4, but got Obj
		//IL_0d1c: Expected Obj, but got I
		//IL_0d3b: Expected Obj, but got I
		//IL_0d67: Expected Obj, but got I
		//IL_0d94: Expected Obj, but got I
		//IL_0da2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da7: Expected Obj, but got Unknown
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Expected Obj, but got Unknown
		//IL_0dd5: Expected I, but got Obj
		//IL_0e01: Expected I4, but got VT
		//IL_0e11: Expected I4, but got Obj
		//IL_0e1e: Expected I, but got Obj
		Component component = (Component)levelsService;
		bool flag = levelsService == null;
		nint num = (nint)stats;
		Component component2 = this;
		object obj9 = default;
		if (!flag)
		{
			nint num2 = (nint)component;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r10_v19 (Il2CppClass<UnityEngine.Component>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r10_v19 (Il2CppClass<UnityEngine.Component>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r8_v67+v233 @ rax_v163*8]");
				if (0 == (nint)typeof(ILevelsService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r10_v19 (Il2CppClass<UnityEngine.Component>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v230 @ r8_v67+8+v293 @ rcx_v131*8]");
			object obj6 = (nint)0 + (nint)10;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			obj9 = obj8 + num2;
			goto IL_0094;
		}
		goto IL_14d7;
		IL_0094:
		nint num3 = (nint)obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ rax_v46+8]");
		num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v290 @ rax_v46] (should have been resolved before IL gen)");
		object obj10 = default;
		bool flag2 = obj10 == null;
		nint num4 = (nint)typeof(ILevelsService);
		component2 = (Component)levelsService;
		if (!flag2)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v47+28]");
			component2 = (Component)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v47+28]");
			bool flag3 = (nint)0 == 0;
			num4 = (nint)typeof(ILevelsService);
			if (!flag3)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v47+28]");
				CodeTicketDealer component3 = ((Component)0).GetComponent<CodeTicketDealer>();
				bool flag4 = (object)component3 == null;
				num = 0;
				num4 = (nint)typeof(ILevelsService);
				if (!flag4)
				{
					int prizeTicketCount = component3.PrizeTicketCount;
					UIPanel uIPanel = ticketsCleared;
					object[] array = new object[2];
					ProgressBar progressBar = default;
					Component component4 = (Component)(object)(int)progressBar;
					bool flag5 = array == null;
					num = (nint)(&progressBar);
					num4 = (nint)typeof(ILevelsService);
					component2 = (Component)(object)typeof(int);
					if (!flag5)
					{
						if ((object)component4 != null)
						{
							nint num5 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v582 @ rdx_v116 (Il2CppClass<System.Object[]>)+40]");
							num = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj11 = default;
							bool flag6 = obj11 == null;
							num4 = (nint)typeof(ILevelsService);
							component2 = component4;
							if (flag6)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								IntPtr intPtr = default;
								throw intPtr;
							}
						}
						array[0] = component4;
						int num7 = default;
						nint num6 = (nint)(object)num7;
						if (num6 != 0)
						{
							nint num8 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v839 @ rdx_v114 (Il2CppClass<System.Object[]>)+40]");
							object obj12 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj13 = default;
							bool flag7 = obj13 == null;
							num4 = (nint)typeof(ILevelsService);
							IntPtr intPtr2 = num6;
							if (flag7)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								ProgressBar progressBar2 = default;
								throw progressBar2;
							}
						}
						component2 = (Component)(array + 40);
						array[1] = num6;
						bool flag8 = outOfFormat == null;
						num = num6;
						num4 = (nint)typeof(ILevelsService);
						if (!flag8)
						{
							string localizedString = outOfFormat.GetLocalizedString(array);
							bool flag9 = (object)ticketsCleared == null;
							num3 = unchecked((nint)null);
							num = (nint)array;
							num4 = (nint)typeof(ILevelsService);
							component2 = (Component)(object)outOfFormat;
							if (!flag9)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rbp_v19 (GameScripts.UI.Common.UIPanel)+48]");
								component2 = (Component)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rbp_v19 (GameScripts.UI.Common.UIPanel)+48]");
								bool flag10 = (nint)0 == 0;
								num3 = unchecked((nint)null);
								num = (nint)array;
								num4 = (nint)typeof(ILevelsService);
								if (!flag10)
								{
									nint num9 = (nint)component2;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1246 @ r8_v22 (Il2CppClass<UnityEngine.Component>)+530]");
									num4 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1246 @ r8_v22 (Il2CppClass<UnityEngine.Component>)+538]");
									num3 = 0;
									Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1246 @ r8_v22 (Il2CppClass<UnityEngine.Component>)+530] (should have been resolved before IL gen)");
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rbp_v19 (GameScripts.UI.Common.UIPanel)+50]");
									component2 = (Component)0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rbp_v19 (GameScripts.UI.Common.UIPanel)+50]");
									bool flag11 = (nint)0 == 0;
									num = (nint)localizedString;
									if (!flag11)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rbp_v19 (GameScripts.UI.Common.UIPanel)+50]");
										GameObject gameObject = ((Component)0).gameObject;
										bool flag12 = (object)gameObject == null;
										num = unchecked((nint)null);
										if (!flag12)
										{
											gameObject.SetActive(value: false);
											((UIPanel)ticketsCleared).ShowRoot();
											ProgressBar progressBar3 = clearedBar;
											bool flag13 = prizeTicketCount <= 0;
											float normalizedValue = 0f;
											if (!flag13)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v319 @ rcx_v24 (UnityEngine.Component)+D0]");
												int num10 = (int)((nint)0 / (nint)prizeTicketCount);
												bool flag14 = 0 > num10;
												int num11 = prizeTicketCount;
												normalizedValue = 0f;
												if (!flag14)
												{
													bool flag15 = (float)num10 > 1f;
													num11 = prizeTicketCount;
													normalizedValue = 1f;
													if (!flag15)
													{
														num11 = prizeTicketCount;
														normalizedValue = num10;
													}
												}
											}
											bool flag16 = (object)progressBar3 == null;
											num3 = unchecked((nint)null);
											TicketTierId ticketTierId = TicketTierId.Common;
											if (!flag16)
											{
												progressBar3.UpdateFillNow(normalizedValue);
												StatTierRowView[] array2 = tierRows;
												bool flag17 = tierRows == null;
												num3 = unchecked((nint)null);
												ticketTierId = TicketTierId.Common;
												progressBar3 = null;
												if (!flag17)
												{
													object obj14 = 32;
													num7 = prizeTicketCount;
													object obj15 = 32;
													progressBar = null;
													ProgressBar progressBar4 = null;
													num3 = unchecked((nint)null);
													TicketTierId ticketTierId2 = TicketTierId.Common;
													ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary = null;
													object obj16 = default;
													object obj17 = default;
													object obj18 = default;
													ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary4 = default;
													object obj26 = default;
													object obj27 = default;
													int num17 = default;
													object obj28 = default;
													IntPtr intPtr3 = default;
													object obj31 = default;
													object obj32 = default;
													object obj37 = default;
													object obj39 = default;
													object obj42 = default;
													ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary5 = default;
													int num25 = default;
													while (true)
													{
														TicketTiersConfig.TicketTierConfig config;
														ProgressBar progressBar8;
														ProgressBar progressBar9;
														object[] array4;
														if ((nint)configsContainerDictionary < array2.Length)
														{
															StatTierRowView[] array3 = tierRows;
															if (tierRows != null)
															{
																if ((nint)progressBar4 >= array3.Length)
																{
																	goto IL_15e6;
																}
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v699 @ rdi_v22+v719 @ rax_v127 (GameScripts.Stats.StatTierRowView[])]");
																UIPanel uIPanel2 = (UIPanel)0;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v699 @ rdi_v22+v719 @ rax_v127 (GameScripts.Stats.StatTierRowView[])]");
																if ((nint)0 != 0)
																{
																	configsContainerDictionary = tiersConfig;
																	if ((object)tiersConfig != null)
																	{
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+58]");
																		ticketTierId2 = TicketTierId.Common;
																		TicketTiersConfig ticketTiersConfig = tiersConfig;
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+58]");
																		config = ticketTiersConfig.GetConfig(TicketTierId.Common);
																		configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)tierRows;
																		bool flag18 = tierRows == null;
																		num3 = 0;
																		if (!flag18)
																		{
																			ProgressBar progressBar5 = progressBar4;
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v914 @ rcx_v103 (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>)+18]");
																			bool flag19 = (nint)progressBar5 >= 0;
																			num3 = 0;
																			if (flag19)
																			{
																				goto IL_15e6;
																			}
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v699 @ rdi_v22+v914 @ rcx_v103 (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>)]");
																			ticketTierId2 = TicketTierId.Common;
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v699 @ rdi_v22+v914 @ rcx_v103 (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>)]");
																			bool flag20 = (nint)0 == 0;
																			num3 = 0;
																			if (!flag20)
																			{
																				bool flag21 = stats == null;
																				num3 = 0;
																				if (!flag21)
																				{
																					ProgressBar progressBar6 = null;
																					num3 = 0;
																					while (true)
																					{
																						ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary2 = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)stats.ClearedByTier__BackingField;
																						if (stats.ClearedByTier__BackingField == null)
																						{
																							break;
																						}
																						ProgressBar progressBar7 = progressBar6;
																						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v899 @ rax_v130 (GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>)+18]");
																						if ((nint)progressBar7 < 0)
																						{
																							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
																							bool flag22 = obj16 == null;
																							num3 = unchecked((nint)null);
																							ticketTierId2 = (TicketTierId)progressBar6;
																							configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)stats.ClearedByTier__BackingField;
																							if (flag22)
																							{
																								break;
																							}
																							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v900 @ rax_v154+10]");
																							nint num12 = 0;
																							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v865 @ rbx_v31 (GameScripts.UI.ProgressBars.ProgressBar)+58]");
																							if (num12 != 0)
																							{
																								progressBar6 = (ProgressBar)(progressBar6 + 1);
																								num3 = unchecked((nint)null);
																								ticketTierId2 = (TicketTierId)progressBar6;
																								configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)stats.ClearedByTier__BackingField;
																								continue;
																							}
																							configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)stats.ClearedByTier__BackingField;
																							bool flag23 = stats.ClearedByTier__BackingField == null;
																							num3 = unchecked((nint)null);
																							ticketTierId2 = (TicketTierId)progressBar6;
																							if (flag23)
																							{
																								break;
																							}
																							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
																							bool flag24 = obj17 == null;
																							num3 = unchecked((nint)null);
																							ticketTierId2 = (TicketTierId)progressBar6;
																							if (flag24)
																							{
																								break;
																							}
																							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v901 @ rax_v155+14]");
																							progressBar8 = (ProgressBar)0;
																							num3 = unchecked((nint)null);
																						}
																						else
																						{
																							progressBar8 = null;
																						}
																						progressBar9 = (ProgressBar)(object)num7;
																						array4 = new object[1];
																						bool flag25 = array4 == null;
																						ticketTierId2 = TicketTierId.Rare;
																						configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)typeof(object[]);
																						if (flag25)
																						{
																							break;
																						}
																						goto IL_093a;
																					}
																				}
																			}
																		}
																	}
																}
															}
															goto IL_15da;
														}
														UIPanel uIPanel3 = scratchedByYou;
														ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary3 = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)(int)progressBar;
														object[] array5 = new object[1];
														bool flag26 = (object)configsContainerDictionary3 == null;
														TicketTierId ticketTierId3 = TicketTierId.Rare;
														ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> typeFromHandle = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)typeof(object[]);
														if (!flag26)
														{
															nint num13 = (nint)array5;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2012 @ rdx_v90 (Il2CppClass<System.Object[]>)+40]");
															ticketTierId3 = TicketTierId.Common;
															Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
															bool flag27 = obj18 == null;
															typeFromHandle = configsContainerDictionary3;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2012 @ rdx_v90 (Il2CppClass<System.Object[]>)+40]");
															ticketTierId2 = TicketTierId.Common;
															configsContainerDictionary = configsContainerDictionary3;
															if (flag27)
															{
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																throw configsContainerDictionary4;
															}
														}
														ProgressBar progressBar10;
														if (array5.Length > 0)
														{
															array5[0] = configsContainerDictionary3;
															string localizedString2 = countFormat.GetLocalizedString(array5);
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ rbp_v21 (GameScripts.UI.Common.UIPanel)+48]");
															object obj19 = 0;
															object obj20 = obj19;
															Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2059 @ r8_v28+530] (should have been resolved before IL gen)");
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ rbp_v21 (GameScripts.UI.Common.UIPanel)+50]");
															GameObject gameObject2 = ((Component)0).gameObject;
															gameObject2.SetActive(value: false);
															uIPanel3.ShowRoot();
															progressBar10 = (ProgressBar)upgradesService;
															nint num14 = (nint)progressBar10;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2116 @ r9_v23 (Il2CppClass<GameScripts.UI.ProgressBars.ProgressBar>)+126]");
															if ((nint)0 >= (nint)0)
															{
																goto IL_1026;
															}
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2116 @ r9_v23 (Il2CppClass<GameScripts.UI.ProgressBars.ProgressBar>)+90]");
															object obj21 = 0;
															ProgressBar progressBar11 = null;
															while (true)
															{
																object obj22 = (object)progressBar11 + (object)progressBar11;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2130 @ r8_v48+v2135 @ rax_v120*8]");
																if (0 == (nint)typeof(IUpgradesService))
																{
																	break;
																}
																progressBar11 = (ProgressBar)(progressBar11 + 1);
																ProgressBar progressBar12 = progressBar11;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2116 @ r9_v23 (Il2CppClass<GameScripts.UI.ProgressBars.ProgressBar>)+126]");
																if ((nint)progressBar12 < 0)
																{
																	continue;
																}
																goto IL_1026;
															}
															object obj23 = (object)progressBar11 + (object)progressBar11;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2130 @ r8_v48+8+v2189 @ rcx_v98*8]");
															object obj24 = (nint)0 + (nint)19;
															object obj25 = obj24 << 4;
															obj26 = obj25 + num14;
															goto IL_1035;
														}
														throw new IndexOutOfRangeException();
														IL_15da:
														throw new NullReferenceException();
														IL_15e6:
														throw new IndexOutOfRangeException();
														IL_1035:
														num4 = (nint)obj26;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2186 @ rax_v76+8]");
														num3 = 0;
														Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2186 @ rax_v76] (should have been resolved before IL gen)");
														UIPanel uIPanel4 = scratchedByCroupiers;
														int num15;
														if ((nint)obj27 <= 0)
														{
															bool flag28 = (object)uIPanel4 == null;
															ticketTierId = (TicketTierId)20;
															progressBar3 = progressBar10;
															if (flag28)
															{
																break;
															}
															uIPanel4.HideRoot();
															num15 = stats.ScratchedByPlayer__BackingField;
														}
														else
														{
															nint num16 = (nint)(object)num17;
															object[] array6 = new object[1];
															bool flag29 = num16 == 0;
															TicketTierId ticketTierId4 = TicketTierId.Rare;
															nint num18 = (nint)typeof(object[]);
															if (!flag29)
															{
																nint num19 = (nint)array6;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2291 @ rdx_v87 (Il2CppClass<System.Object[]>)+40]");
																ticketTierId4 = TicketTierId.Common;
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																bool flag30 = obj28 == null;
																num18 = num16;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2291 @ rdx_v87 (Il2CppClass<System.Object[]>)+40]");
																ticketTierId3 = TicketTierId.Common;
																typeFromHandle = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)num16;
																if (flag30)
																{
																	Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																	throw intPtr3;
																}
															}
															if (array6.Length <= 0)
															{
																throw new IndexOutOfRangeException();
															}
															array6[0] = num16;
															string localizedString3 = countFormat.GetLocalizedString(array6);
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ rdi_v24 (GameScripts.UI.Common.UIPanel)+48]");
															object obj29 = 0;
															object obj30 = obj29;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2333 @ r8_v43+530]");
															num4 = 0;
															Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2333 @ r8_v43+530] (should have been resolved before IL gen)");
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ rdi_v24 (GameScripts.UI.Common.UIPanel)+50]");
															GameObject gameObject3 = ((Component)0).gameObject;
															gameObject3.SetActive(value: false);
															uIPanel4.ShowRoot();
															num15 = stats.ScratchedByCroupiers__BackingField;
															num3 = unchecked((nint)null);
														}
														UIPanel uIPanel5 = luckyGlintsCaught;
														nint num20 = (nint)(object)num15;
														object[] array7 = new object[1];
														if (num20 != 0)
														{
															nint num21 = (nint)array7;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2316 @ rdx_v76 (Il2CppClass<System.Object[]>)+40]");
															TicketTierId ticketTierId4 = TicketTierId.Common;
															Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
															bool flag31 = obj31 == null;
															nint num18 = num20;
															if (flag31)
															{
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																throw obj32;
															}
														}
														array7[0] = num20;
														string localizedString4 = countFormat.GetLocalizedString(array7);
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1417 @ rbp_v23 (GameScripts.UI.Common.UIPanel)+48]");
														object obj33 = 0;
														object obj34 = obj33;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2337 @ r8_v35+530]");
														num4 = 0;
														Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2337 @ r8_v35+530] (should have been resolved before IL gen)");
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1417 @ rbp_v23 (GameScripts.UI.Common.UIPanel)+50]");
														GameObject gameObject4 = ((Component)0).gameObject;
														gameObject4.SetActive(value: false);
														uIPanel5.ShowRoot();
														UIPanel uIPanel6 = foilScratchedOff;
														object[] array8 = new object[1];
														int num11 = (int)stats.FoilScratchedOff__BackingField;
														object obj35 = (float)num7;
														if (obj35 != null)
														{
															nint num22 = (nint)array8;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2359 @ rdx_v74 (Il2CppClass<System.Object[]>)+40]");
															object obj36 = 0;
															Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
															bool flag32 = obj37 == null;
															num3 = unchecked((nint)null);
															object obj38 = obj35;
															if (flag32)
															{
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																throw obj39;
															}
														}
														array8[0] = obj35;
														string localizedString5 = areaFormat.GetLocalizedString(array8);
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1474 @ rbp_v24 (GameScripts.UI.Common.UIPanel)+48]");
														object obj40 = 0;
														object obj41 = obj40;
														Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2372 @ r8_v39+530] (should have been resolved before IL gen)");
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1474 @ rbp_v24 (GameScripts.UI.Common.UIPanel)+50]");
														GameObject gameObject5 = ((Component)0).gameObject;
														gameObject5.SetActive(value: false);
														uIPanel6.ShowRoot();
														return;
														IL_1026:
														Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
														goto IL_1035;
														IL_093a:
														bool flag33 = (object)progressBar9 == null;
														ticketTierId2 = TicketTierId.Rare;
														ProgressBar progressBar13 = (ProgressBar)(object)typeof(object[]);
														if (!flag33)
														{
															nint num23 = (nint)array4;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2103 @ rdx_v110 (Il2CppClass<System.Object[]>)+40]");
															ticketTierId2 = TicketTierId.Common;
															Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
															bool flag34 = obj42 == null;
															progressBar13 = progressBar9;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2103 @ rdx_v110 (Il2CppClass<System.Object[]>)+40]");
															ticketTierId = TicketTierId.Common;
															progressBar3 = progressBar9;
															if (flag34)
															{
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																throw configsContainerDictionary5;
															}
														}
														bool flag35 = array4.Length <= 0;
														configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)progressBar13;
														if (!flag35)
														{
															configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(array4 + 32);
															array4[0] = progressBar9;
															bool flag36 = countFormat == null;
															ticketTierId2 = (TicketTierId)progressBar9;
															if (!flag36)
															{
																string localizedString6 = countFormat.GetLocalizedString(array4);
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+60]");
																object obj43 = 0;
																bool flag37 = config == null;
																num3 = unchecked((nint)null);
																ticketTierId2 = (TicketTierId)array4;
																configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)countFormat;
																if (!flag37)
																{
																	bool flag38 = config.DisplayName__BackingField == null;
																	num3 = unchecked((nint)null);
																	ticketTierId2 = (TicketTierId)array4;
																	configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)config.DisplayName__BackingField;
																	if (!flag38)
																	{
																		string localizedString7 = config.DisplayName__BackingField.GetLocalizedString();
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+60]");
																		bool flag39 = (nint)0 == 0;
																		num3 = unchecked((nint)null);
																		ticketTierId2 = TicketTierId.Common;
																		configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)config.DisplayName__BackingField;
																		if (!flag39)
																		{
																			object obj44 = obj43;
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2285 @ r8_v53+530]");
																			num4 = 0;
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2285 @ r8_v53+538]");
																			num3 = 0;
																			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2285 @ r8_v53+530] (should have been resolved before IL gen)");
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+60]");
																			configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)0;
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+60]");
																			bool flag40 = (nint)0 == 0;
																			ticketTierId2 = (TicketTierId)localizedString7;
																			if (!flag40)
																			{
																				nint num24 = (nint)configsContainerDictionary;
																				num11 = (int)config.Color__BackingField;
																				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2304 @ r8_v55 (Il2CppClass<GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>>)+2A8]");
																				num3 = 0;
																				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2304 @ r8_v55 (Il2CppClass<GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>>)+2A0] (should have been resolved before I…");
																				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+68]");
																				bool flag41 = (nint)0 == 0;
																				ticketTierId2 = (TicketTierId)(int)(&num25);
																				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+68]");
																				configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)0;
																				if (!flag41)
																				{
																					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+68]");
																					((RawImage)0).texture = config.Symbol__BackingField;
																					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+48]");
																					configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)0;
																					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+48]");
																					bool flag42 = (nint)0 == 0;
																					num3 = unchecked((nint)null);
																					ticketTierId2 = (TicketTierId)config.Symbol__BackingField;
																					if (!flag42)
																					{
																						nint num26 = (nint)configsContainerDictionary;
																						num11 = (int)config.Color__BackingField;
																						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2329 @ r8_v58 (Il2CppClass<GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>>)+2A8]");
																						num3 = 0;
																						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2329 @ r8_v58 (Il2CppClass<GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>>)+2A0] (should have been resolved before I…");
																						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+48]");
																						configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)0;
																						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+48]");
																						bool flag43 = (nint)0 == 0;
																						ticketTierId2 = (TicketTierId)(int)(&num25);
																						if (!flag43)
																						{
																							nint num27 = (nint)configsContainerDictionary;
																							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2331 @ r8_v60 (Il2CppClass<GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>>)+538]");
																							num3 = 0;
																							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2331 @ r8_v60 (Il2CppClass<GameScripts.Services.ConfigsProvider.ConfigsContainerDictionary`2<GameScripts.TicketTiers.TicketTiersConfig+TicketTierConfig, GameScripts.TicketTiers.TicketTierId>>)+530] (should have been resolved before I…");
																							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+50]");
																							bool flag44 = (nint)0 == 0;
																							ticketTierId2 = (TicketTierId)localizedString6;
																							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+50]");
																							configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)0;
																							if (!flag44)
																							{
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+50]");
																								GameObject gameObject6 = ((Component)0).gameObject;
																								bool flag45 = (object)gameObject6 == null;
																								ticketTierId2 = TicketTierId.Common;
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r15_v26 (GameScripts.UI.Common.UIPanel)+50]");
																								configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)0;
																								if (!flag45)
																								{
																									gameObject6.SetActive(value: false);
																									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v699 @ rdi_v22+v719 @ rax_v127 (GameScripts.Stats.StatTierRowView[])]");
																									((UIPanel)0).ShowRoot();
																									progressBar4 = (ProgressBar)(progressBar + 1);
																									array2 = tierRows;
																									obj15 = obj14 + 8;
																									bool flag46 = tierRows == null;
																									num3 = unchecked((nint)null);
																									ticketTierId = TicketTierId.Common;
																									progressBar3 = progressBar4;
																									if (flag46)
																									{
																										break;
																									}
																									num25 = (int)config.Color__BackingField;
																									obj14 = obj15;
																									num7 = (int)progressBar8;
																									progressBar = progressBar4;
																									num3 = unchecked((nint)null);
																									ticketTierId2 = TicketTierId.Common;
																									configsContainerDictionary = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)progressBar4;
																									continue;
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
															goto IL_15da;
														}
														goto IL_15e6;
													}
												}
											}
											throw new NullReferenceException();
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_14d7;
		IL_14d7:
		throw new NullReferenceException();
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	private void ShowBills(StatsData stats)
	{
		//IL_003d: Expected I8, but got Obj
		//IL_006a: Expected I, but got Obj
		//IL_0095: Expected Obj, but got I
		//IL_00b1: Expected I, but got Obj
		//IL_00cf: Expected I, but got Obj
		//IL_00df: Expected Obj, but got I
		//IL_0128: Expected Obj, but got I
		//IL_0147: Expected Obj, but got I
		//IL_016f: Expected Obj, but got I
		//IL_01be: Expected I, but got Obj
		//IL_01e4: Expected I8, but got Obj
		//IL_0211: Expected I, but got Obj
		//IL_023c: Expected Obj, but got I
		//IL_0258: Expected I, but got Obj
		//IL_0276: Expected I, but got Obj
		//IL_0286: Expected Obj, but got I
		//IL_02cf: Expected Obj, but got I
		//IL_02ee: Expected Obj, but got I
		//IL_0316: Expected Obj, but got I
		//IL_035f: Expected I4, but got Obj
		//IL_038c: Expected I, but got Obj
		//IL_03b7: Expected Obj, but got I
		//IL_03d3: Expected I, but got Obj
		//IL_03f1: Expected I, but got Obj
		//IL_0401: Expected Obj, but got I
		//IL_044a: Expected Obj, but got I
		//IL_0469: Expected Obj, but got I
		//IL_0491: Expected Obj, but got I
		//IL_05ad: Expected I4, but got Obj
		//IL_05d4: Expected Obj, but got I
		//IL_0503: Expected I4, but got Obj
		//IL_0601: Expected Obj, but got I
		//IL_0531: Expected I, but got Obj
		//IL_0541: Expected Obj, but got I
		//IL_055f: Expected I, but got Obj
		UIPanel uIPanel = earned;
		bool flag = stats == null;
		StatsData statsData = stats;
		StatsPageView statsPageView = this;
		if (!flag)
		{
			bool flag2 = stats.Earned__BackingField == null;
			statsData = stats;
			statsPageView = this;
			if (!flag2)
			{
				object obj2 = default;
				object obj = (ulong)(long)obj2;
				string text = FormatCount(obj);
				bool flag3 = (object)earned == null;
				nint num = unchecked((nint)null);
				statsData = (StatsData)obj;
				statsPageView = this;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rsi_v1 (GameScripts.UI.Common.UIPanel)+48]");
					statsPageView = (StatsPageView)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rsi_v1 (GameScripts.UI.Common.UIPanel)+48]");
					bool flag4 = (nint)0 == 0;
					num = unchecked((nint)null);
					statsData = (StatsData)obj;
					if (!flag4)
					{
						nint num2 = (nint)statsPageView;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v309 @ r8_v7 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530]");
						object obj3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v309 @ r8_v7 (Il2CppClass<GameScripts.Stats.StatsPageView>)+538]");
						num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v309 @ r8_v7 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530] (should have been resolved before IL gen)");
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rsi_v1 (GameScripts.UI.Common.UIPanel)+50]");
						bool flag5 = (nint)0 == 0;
						statsData = (StatsData)(object)text;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rsi_v1 (GameScripts.UI.Common.UIPanel)+50]");
						statsPageView = (StatsPageView)0;
						if (!flag5)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rsi_v1 (GameScripts.UI.Common.UIPanel)+50]");
							GameObject gameObject = ((Component)0).gameObject;
							bool flag6 = (object)gameObject == null;
							statsData = null;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rsi_v1 (GameScripts.UI.Common.UIPanel)+50]");
							statsPageView = (StatsPageView)0;
							if (!flag6)
							{
								gameObject.SetActive(value: false);
								((UIPanel)earned).ShowRoot();
								UIPanel uIPanel2 = spent;
								bool flag7 = stats.Spent__BackingField == null;
								num = unchecked((nint)null);
								statsData = null;
								statsPageView = (StatsPageView)(object)earned;
								if (!flag7)
								{
									object obj5 = default;
									object obj4 = (ulong)(long)obj5;
									string text2 = FormatCount(obj4);
									bool flag8 = (object)spent == null;
									num = unchecked((nint)null);
									statsData = (StatsData)obj4;
									statsPageView = this;
									if (!flag8)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rsi_v7 (GameScripts.UI.Common.UIPanel)+48]");
										statsPageView = (StatsPageView)0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rsi_v7 (GameScripts.UI.Common.UIPanel)+48]");
										bool flag9 = (nint)0 == 0;
										num = unchecked((nint)null);
										statsData = (StatsData)obj4;
										if (!flag9)
										{
											nint num3 = (nint)statsPageView;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ r8_v11 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530]");
											obj3 = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v526 @ r8_v11 (Il2CppClass<GameScripts.Stats.StatsPageView>)+538]");
											num = 0;
											Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v526 @ r8_v11 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530] (should have been resolved before IL gen)");
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rsi_v7 (GameScripts.UI.Common.UIPanel)+50]");
											bool flag10 = (nint)0 == 0;
											statsData = (StatsData)(object)text2;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rsi_v7 (GameScripts.UI.Common.UIPanel)+50]");
											statsPageView = (StatsPageView)0;
											if (!flag10)
											{
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rsi_v7 (GameScripts.UI.Common.UIPanel)+50]");
												GameObject gameObject2 = ((Component)0).gameObject;
												bool flag11 = (object)gameObject2 == null;
												statsData = null;
												Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rsi_v7 (GameScripts.UI.Common.UIPanel)+50]");
												statsPageView = (StatsPageView)0;
												if (!flag11)
												{
													gameObject2.SetActive(value: false);
													((UIPanel)spent).ShowRoot();
													ShowBiggestWin(stats);
													UIPanel uIPanel3 = jackpots;
													object obj7 = default;
													object obj6 = (int)obj7;
													string text3 = FormatCount(obj6);
													bool flag12 = (object)jackpots == null;
													num = unchecked((nint)null);
													statsData = (StatsData)obj6;
													statsPageView = this;
													if (!flag12)
													{
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rsi_v8 (GameScripts.UI.Common.UIPanel)+48]");
														statsPageView = (StatsPageView)0;
														Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rsi_v8 (GameScripts.UI.Common.UIPanel)+48]");
														bool flag13 = (nint)0 == 0;
														num = unchecked((nint)null);
														statsData = (StatsData)obj6;
														if (!flag13)
														{
															nint num4 = (nint)statsPageView;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ r8_v16 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530]");
															obj3 = 0;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ r8_v16 (Il2CppClass<GameScripts.Stats.StatsPageView>)+538]");
															num = 0;
															Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v539 @ r8_v16 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530] (should have been resolved before IL gen)");
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rsi_v8 (GameScripts.UI.Common.UIPanel)+50]");
															bool flag14 = (nint)0 == 0;
															statsData = (StatsData)(object)text3;
															Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rsi_v8 (GameScripts.UI.Common.UIPanel)+50]");
															statsPageView = (StatsPageView)0;
															if (!flag14)
															{
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rsi_v8 (GameScripts.UI.Common.UIPanel)+50]");
																GameObject gameObject3 = ((Component)0).gameObject;
																bool flag15 = (object)gameObject3 == null;
																statsData = null;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rsi_v8 (GameScripts.UI.Common.UIPanel)+50]");
																statsPageView = (StatsPageView)0;
																if (!flag15)
																{
																	gameObject3.SetActive(value: false);
																	((UIPanel)jackpots).ShowRoot();
																	UIPanel uIPanel4 = bestMultiplier;
																	if (stats.BestMultiplier__BackingField > 0)
																	{
																		object[] array = new object[1];
																		object obj8 = default;
																		StatsPageView statsPageView2 = (StatsPageView)(object)(int)obj8;
																		if ((object)statsPageView2 != null)
																		{
																			nint num5 = (nint)array;
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v593 @ rdx_v38 (Il2CppClass<System.Object[]>)+40]");
																			statsData = (StatsData)0;
																			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																			object obj9 = default;
																			bool flag16 = obj9 == null;
																			num = unchecked((nint)null);
																			statsPageView = statsPageView2;
																			if (flag16)
																			{
																				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																				object obj10 = default;
																				throw obj10;
																			}
																		}
																		array[0] = statsPageView2;
																		string localizedString = multiplierFormat.GetLocalizedString(array);
																	}
																	else
																	{
																		object obj11 = default;
																		object count = (int)obj11;
																		string localizedString = FormatCount(count);
																	}
																	Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ rsi_v9 (GameScripts.UI.Common.UIPanel)+48]");
																	object obj12 = 0;
																	object obj13 = obj12;
																	Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v606 @ r8_v20+530] (should have been resolved before IL gen)");
																	Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ rsi_v9 (GameScripts.UI.Common.UIPanel)+50]");
																	GameObject gameObject4 = ((Component)0).gameObject;
																	gameObject4.SetActive(value: false);
																	uIPanel4.ShowRoot();
																	return;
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
				}
			}
		}
		throw new NullReferenceException();
	}

	private void ShowBiggestWin(StatsData stats)
	{
		//IL_028a: Expected I4, but got Obj
		//IL_02b1: Expected Obj, but got I
		//IL_02de: Expected Obj, but got I
		//IL_00f1: Expected I4, but got Obj
		//IL_00a0: Expected I, but got Obj
		//IL_011f: Expected I, but got Obj
		//IL_01af: Expected I8, but got Obj
		//IL_01d6: Expected Obj, but got I
		//IL_01fd: Expected Obj, but got I
		//IL_0224: Expected Obj, but got I
		//IL_0251: Expected Obj, but got I
		StatsData statsData = default;
		CurrencyData currencyData = statsData.BiggestWin__BackingField;
		object obj = default;
		if (currencyData.Amount__BackingField != 0)
		{
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(statsData.BiggestWinTier__BackingField);
			object[] array = new object[2];
			string localizedString = config.DisplayName__BackingField.GetLocalizedString();
			if (localizedString != null)
			{
				nint num = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v573 @ rdx_v33 (Il2CppClass<System.Object[]>)+40]");
				TicketTiersConfig.TicketTierConfig config2 = ((ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)localizedString).GetConfig(TicketTierId.Common);
				if (config2 == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary = default;
					throw configsContainerDictionary;
				}
			}
			array[0] = localizedString;
			ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary2 = (ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId>)(object)(int)obj;
			if ((object)configsContainerDictionary2 != null)
			{
				nint num2 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v602 @ rdx_v31 (Il2CppClass<System.Object[]>)+40]");
				TicketTierId ticketTierId = TicketTierId.Common;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v602 @ rdx_v31 (Il2CppClass<System.Object[]>)+40]");
				TicketTiersConfig.TicketTierConfig config3 = configsContainerDictionary2.GetConfig(TicketTierId.Common);
				bool flag = config3 == null;
				ConfigsContainerDictionary<TicketTiersConfig.TicketTierConfig, TicketTierId> configsContainerDictionary3 = configsContainerDictionary2;
				if (flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj2 = default;
					throw obj2;
				}
			}
			array[1] = configsContainerDictionary2;
			string localizedString2 = tierMultiplierFormat.GetLocalizedString(array);
			UIPanel uIPanel = biggestWin;
			object obj3 = default;
			object count = (ulong)(long)obj3;
			string text = FormatCount(count);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rbx_v9 (GameScripts.UI.Common.UIPanel)+48]");
			object obj4 = 0;
			object obj5 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v621 @ r8_v13+530] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rbx_v9 (GameScripts.UI.Common.UIPanel)+50]");
			object obj6 = 0;
			object obj7 = obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v623 @ r8_v15+530] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rbx_v9 (GameScripts.UI.Common.UIPanel)+50]");
			object obj8 = 0;
			object obj9 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v625 @ r8_v17+2A0] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rbx_v9 (GameScripts.UI.Common.UIPanel)+50]");
			GameObject gameObject = ((Component)0).gameObject;
			gameObject.SetActive(value: true);
			uIPanel.ShowRoot();
		}
		else
		{
			UIPanel uIPanel2 = biggestWin;
			object count2 = (int)obj;
			string text2 = FormatCount(count2);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rbx_v6 (GameScripts.UI.Common.UIPanel)+48]");
			object obj10 = 0;
			object obj11 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v481 @ r8_v7+530] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rbx_v6 (GameScripts.UI.Common.UIPanel)+50]");
			GameObject gameObject2 = ((Component)0).gameObject;
			gameObject2.SetActive(value: false);
			uIPanel2.ShowRoot();
		}
	}

	private unsafe void ShowGame(PlayerProgress progress, int boughtUpgradeCount, int upgradeCount)
	{
		//IL_0ffa: Expected VT, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected VT, but got I4
		//IL_1022: Expected Obj, but got VT
		//IL_00ec: Expected F8, but got I4
		//IL_010b: Expected I, but got Obj
		//IL_035c: Expected Obj, but got VT
		//IL_0372: Expected Obj, but got I
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected Obj, but got Unknown
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected VT, but got Unknown
		//IL_0071: Invalid comparison between VT and I
		//IL_012e: Expected Obj, but got I
		//IL_014e: Expected F8, but got I4
		//IL_016d: Expected I, but got Obj
		//IL_0183: Expected I, but got Obj
		//IL_01cd: Expected F8, but got I4
		//IL_01d5: Expected VT, but got Obj
		//IL_01e5: Expected Obj, but got I
		//IL_0204: Expected Obj, but got I
		//IL_0220: Expected F8, but got I4
		//IL_0229: Expected VT, but got I4
		//IL_0239: Expected Obj, but got I
		//IL_0286: Expected I4, but got Obj
		//IL_02a7: Expected F8, but got I4
		//IL_02b8: Expected VT, but got Ref
		//IL_03bb: Expected I4, but got Obj
		//IL_03bf: Expected VT, but got Obj
		//IL_03cd: Invalid comparison between VT and I4
		//IL_02f9: Expected I, but got Obj
		//IL_0309: Expected VT, but got I
		//IL_032b: Expected F8, but got I4
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Expected Obj, but got Unknown
		//IL_045a: Expected Obj, but got VT
		//IL_0474: Expected F8, but got I4
		//IL_03e9: Expected I, but got Obj
		//IL_03f9: Expected Obj, but got I
		//IL_041b: Expected F8, but got I4
		//IL_04c0: Expected F8, but got I4
		//IL_04d1: Expected VT, but got Obj
		//IL_04f9: Expected Obj, but got I
		//IL_0519: Expected F8, but got I4
		//IL_052a: Expected VT, but got Obj
		//IL_0540: Expected I, but got Obj
		//IL_058a: Expected F8, but got I4
		//IL_0592: Expected VT, but got Obj
		//IL_05a2: Expected Obj, but got I
		//IL_05c1: Expected Obj, but got I
		//IL_05dd: Expected F8, but got I4
		//IL_05e6: Expected VT, but got I4
		//IL_05f6: Expected Obj, but got I
		//IL_0652: Expected F8, but got I4
		//IL_0664: Expected VT, but got I4
		//IL_06aa: Expected F8, but got I4
		//IL_06bc: Expected VT, but got I4
		//IL_06d3: Expected I4, but got Obj
		//IL_06d7: Expected VT, but got Obj
		//IL_06ef: Expected F8, but got I4
		//IL_0700: Expected VT, but got Ref
		//IL_0725: Invalid comparison between VT and I4
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Expected Obj, but got Unknown
		//IL_07b2: Expected Obj, but got VT
		//IL_07d6: Expected F8, but got I4
		//IL_0741: Expected I, but got Obj
		//IL_0751: Expected Obj, but got I
		//IL_0773: Expected F8, but got I4
		//IL_0812: Expected F8, but got I4
		//IL_083a: Expected I4, but got Obj
		//IL_083e: Expected VT, but got Obj
		//IL_0847: Invalid comparison between VT and I4
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c2: Expected Obj, but got Unknown
		//IL_08d4: Expected Obj, but got VT
		//IL_08ee: Expected F8, but got I4
		//IL_0863: Expected I, but got Obj
		//IL_0873: Expected Obj, but got I
		//IL_0895: Expected F8, but got I4
		//IL_093a: Expected F8, but got I4
		//IL_094b: Expected VT, but got Obj
		//IL_0973: Expected Obj, but got I
		//IL_0993: Expected F8, but got I4
		//IL_09a4: Expected VT, but got Obj
		//IL_09ba: Expected I, but got Obj
		//IL_0a04: Expected F8, but got I4
		//IL_0a0c: Expected VT, but got Obj
		//IL_0a1c: Expected Obj, but got I
		//IL_0a3b: Expected Obj, but got I
		//IL_0a57: Expected F8, but got I4
		//IL_0a60: Expected VT, but got I4
		//IL_0a70: Expected Obj, but got I
		//IL_0ade: Expected F8, but got I4
		//IL_0af0: Expected VT, but got I4
		//IL_0b07: Expected VT, but got I4
		//IL_0b19: Expected VT, but got I4
		//IL_0b22: Expected VT, but got I4
		//IL_116e: Expected F8, but got I4
		//IL_0b3d: Invalid comparison between VT and Obj
		//IL_0bf7: Expected I4, but got Obj
		//IL_0bfb: Expected VT, but got Obj
		//IL_0c13: Expected F8, but got I4
		//IL_0c23: Expected VT, but got Ref
		//IL_0b76: Expected F8, but got I4
		//IL_0c48: Invalid comparison between VT and I4
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc2: Expected Obj, but got Unknown
		//IL_0cd4: Expected Obj, but got VT
		//IL_0cfe: Expected F8, but got I4
		//IL_0ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bab: Expected VT, but got Unknown
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb9: Expected VT, but got Unknown
		//IL_0c64: Expected I, but got Obj
		//IL_0c74: Expected Obj, but got I
		//IL_0c96: Expected F8, but got I4
		//IL_0d39: Expected F8, but got I4
		//IL_0d60: Expected I4, but got Obj
		//IL_0d64: Expected VT, but got Obj
		//IL_0d6d: Invalid comparison between VT and I4
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de7: Expected Obj, but got Unknown
		//IL_0df9: Expected Obj, but got VT
		//IL_0e13: Expected F8, but got I4
		//IL_0d89: Expected I, but got Obj
		//IL_0d99: Expected Obj, but got I
		//IL_0dbb: Expected F8, but got I4
		//IL_0e5e: Expected F8, but got I4
		//IL_0e6f: Expected VT, but got Obj
		//IL_0e97: Expected Obj, but got I
		//IL_0eb7: Expected F8, but got I4
		//IL_0ec8: Expected VT, but got Obj
		//IL_0ede: Expected I, but got Obj
		//IL_0f28: Expected F8, but got I4
		//IL_0f30: Expected VT, but got Obj
		//IL_0f40: Expected Obj, but got I
		//IL_0f5f: Expected Obj, but got I
		//IL_0f7b: Expected F8, but got I4
		//IL_0f84: Expected VT, but got I4
		//IL_0f94: Expected Obj, but got I
		IAnalyticsService analyticsService = this.analyticsService;
		UIPanel uIPanel = timePlayed;
		bool flag = this.analyticsService == null;
		TimeSpan timeSpan = (TimeSpan)progress;
		nint num = upgradeCount;
		StatsPageView statsPageView = this;
		if (!flag)
		{
			nint num2 = (nint)analyticsService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v9 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v9 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+90]");
			object obj = 0;
			TimeSpan timeSpan2 = (TimeSpan)0;
			while (true)
			{
				object obj2 = timeSpan2 + timeSpan2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v558 @ r8_v31+v561 @ rax_v91*8]");
				if (0 == (nint)typeof(IAnalyticsService))
				{
					break;
				}
				timeSpan2++;
				TimeSpan timeSpan3 = timeSpan2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ r10_v9 (Il2CppClass<GameScripts.Services.AnalyticsService.Common.IAnalyticsService>)+126]");
				if (timeSpan3 < (object)0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj3 = timeSpan2 + timeSpan2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v558 @ r8_v31+8+v619 @ rcx_v76*8]");
			object obj4 = (nint)0 + (nint)1;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num2;
			goto IL_0094;
		}
		goto IL_0fc1;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v616 @ rax_v24] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm0\"");
		TimeSpan timeSpan4 = TimeSpan.FromSeconds(0.0);
		string text = FormatTime(timeSpan4);
		bool flag2 = (object)timePlayed == null;
		double num3 = 0.0;
		int num4 = 0;
		timeSpan = timeSpan4;
		num = (nint)typeof(IAnalyticsService);
		statsPageView = this;
		if (!flag2)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdi_v1 (GameScripts.UI.Common.UIPanel)+48]");
			statsPageView = (StatsPageView)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdi_v1 (GameScripts.UI.Common.UIPanel)+48]");
			bool flag3 = (nint)0 == 0;
			num3 = 0.0;
			num4 = 0;
			timeSpan = timeSpan4;
			num = (nint)typeof(IAnalyticsService);
			if (!flag3)
			{
				nint num5 = (nint)statsPageView;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v759 @ r8_v12 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530]");
				num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v759 @ r8_v12 (Il2CppClass<GameScripts.Stats.StatsPageView>)+538]");
				num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v759 @ r8_v12 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdi_v1 (GameScripts.UI.Common.UIPanel)+50]");
				bool flag4 = (nint)0 == 0;
				num3 = 0.0;
				timeSpan = (TimeSpan)text;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdi_v1 (GameScripts.UI.Common.UIPanel)+50]");
				statsPageView = (StatsPageView)0;
				if (!flag4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdi_v1 (GameScripts.UI.Common.UIPanel)+50]");
					GameObject gameObject = ((Component)0).gameObject;
					bool flag5 = (object)gameObject == null;
					num3 = 0.0;
					timeSpan = (TimeSpan)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rdi_v1 (GameScripts.UI.Common.UIPanel)+50]");
					statsPageView = (StatsPageView)0;
					if (!flag5)
					{
						gameObject.SetActive(value: false);
						((UIPanel)timePlayed).ShowRoot();
						UIPanel uIPanel2 = upgradesBought;
						object[] array = new object[2];
						object obj8 = default;
						StatsPageView statsPageView2 = (StatsPageView)(object)(int)obj8;
						bool flag6 = array == null;
						num3 = 0.0;
						num4 = 0;
						timeSpan = (TimeSpan)(&obj8);
						statsPageView = (StatsPageView)(object)typeof(int);
						if (!flag6)
						{
							if ((object)statsPageView2 != null)
							{
								nint num6 = (nint)array;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v927 @ rdx_v74 (Il2CppClass<System.Object[]>)+40]");
								timeSpan = (TimeSpan)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
								object obj9 = default;
								bool flag7 = obj9 == null;
								num3 = 0.0;
								num4 = 0;
								statsPageView = statsPageView2;
								if (flag7)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
									TimeSpan timeSpan5 = default;
									throw timeSpan5;
								}
							}
							array[0] = statsPageView2;
							object obj10 = default;
							TimeSpan timeSpan6 = (TimeSpan)(object)(int)obj10;
							if (timeSpan6 != (TimeSpan)(object)0)
							{
								nint num7 = (nint)array;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1163 @ rdx_v72 (Il2CppClass<System.Object[]>)+40]");
								object obj11 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
								object obj12 = default;
								bool flag8 = obj12 == null;
								num3 = 0.0;
								num4 = 0;
								TimeSpan timeSpan7 = timeSpan6;
								if (flag8)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
									TimeSpan timeSpan8 = default;
									throw timeSpan8;
								}
							}
							statsPageView = (StatsPageView)(array + 40);
							array[1] = timeSpan6;
							bool flag9 = outOfFormat == null;
							num3 = 0.0;
							num4 = 0;
							timeSpan = timeSpan6;
							if (!flag9)
							{
								string localizedString = outOfFormat.GetLocalizedString(array);
								bool flag10 = (object)upgradesBought == null;
								num3 = 0.0;
								num4 = 0;
								timeSpan = (TimeSpan)array;
								statsPageView = (StatsPageView)(object)outOfFormat;
								if (!flag10)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r14_v9 (GameScripts.UI.Common.UIPanel)+48]");
									statsPageView = (StatsPageView)0;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r14_v9 (GameScripts.UI.Common.UIPanel)+48]");
									bool flag11 = (nint)0 == 0;
									num3 = 0.0;
									num4 = 0;
									timeSpan = (TimeSpan)array;
									if (!flag11)
									{
										nint num8 = (nint)statsPageView;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1176 @ r8_v16 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530]");
										num = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1176 @ r8_v16 (Il2CppClass<GameScripts.Stats.StatsPageView>)+538]");
										num4 = 0;
										Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1176 @ r8_v16 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530] (should have been resolved before IL gen)");
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r14_v9 (GameScripts.UI.Common.UIPanel)+50]");
										bool flag12 = (nint)0 == 0;
										num3 = 0.0;
										timeSpan = (TimeSpan)localizedString;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r14_v9 (GameScripts.UI.Common.UIPanel)+50]");
										statsPageView = (StatsPageView)0;
										if (!flag12)
										{
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r14_v9 (GameScripts.UI.Common.UIPanel)+50]");
											GameObject gameObject2 = ((Component)0).gameObject;
											bool flag13 = (object)gameObject2 == null;
											num3 = 0.0;
											timeSpan = (TimeSpan)0;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r14_v9 (GameScripts.UI.Common.UIPanel)+50]");
											statsPageView = (StatsPageView)0;
											if (!flag13)
											{
												gameObject2.SetActive(value: false);
												((UIPanel)upgradesBought).ShowRoot();
												UIPanel uIPanel3 = storyNotesFound;
												object[] array2 = new object[2];
												bool flag14 = progress == null;
												num3 = 0.0;
												num4 = 0;
												timeSpan = (TimeSpan)2;
												statsPageView = (StatsPageView)(object)typeof(object[]);
												if (!flag14)
												{
													statsPageView = (StatsPageView)(object)progress.StoryNotes__BackingField;
													bool flag15 = progress.StoryNotes__BackingField == null;
													num3 = 0.0;
													num4 = 0;
													timeSpan = (TimeSpan)2;
													if (!flag15)
													{
														object obj13 = default;
														TimeSpan timeSpan9 = (TimeSpan)(object)(int)obj13;
														bool flag16 = array2 == null;
														num3 = 0.0;
														num4 = 0;
														timeSpan = (TimeSpan)(&obj13);
														statsPageView = (StatsPageView)(object)typeof(int);
														if (!flag16)
														{
															if (timeSpan9 != (TimeSpan)(object)0)
															{
																nint num9 = (nint)array2;
																Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1192 @ rdx_v70 (Il2CppClass<System.Object[]>)+40]");
																object obj14 = 0;
																Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																object obj15 = default;
																bool flag17 = obj15 == null;
																num3 = 0.0;
																num4 = 0;
																TimeSpan timeSpan10 = timeSpan9;
																if (flag17)
																{
																	Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																	TimeSpan timeSpan11 = default;
																	throw timeSpan11;
																}
															}
															statsPageView = (StatsPageView)(array2 + 32);
															array2[0] = timeSpan9;
															StoryNotesConfig storyNotesConfig = notesConfig;
															bool flag18 = (object)notesConfig == null;
															num3 = 0.0;
															num4 = 0;
															timeSpan = timeSpan9;
															if (!flag18)
															{
																bool flag19 = storyNotesConfig.Notes__BackingField == null;
																num3 = 0.0;
																num4 = 0;
																timeSpan = timeSpan9;
																if (!flag19)
																{
																	object obj16 = default;
																	TimeSpan timeSpan12 = (TimeSpan)(object)(int)obj16;
																	if (timeSpan12 != (TimeSpan)(object)0)
																	{
																		nint num10 = (nint)array2;
																		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1219 @ rdx_v68 (Il2CppClass<System.Object[]>)+40]");
																		object obj17 = 0;
																		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																		object obj18 = default;
																		bool flag20 = obj18 == null;
																		num3 = 0.0;
																		num4 = 0;
																		TimeSpan timeSpan13 = timeSpan12;
																		if (flag20)
																		{
																			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																			TimeSpan timeSpan14 = default;
																			throw timeSpan14;
																		}
																	}
																	statsPageView = (StatsPageView)(array2 + 40);
																	array2[1] = timeSpan12;
																	bool flag21 = outOfFormat == null;
																	num3 = 0.0;
																	num4 = 0;
																	timeSpan = timeSpan12;
																	if (!flag21)
																	{
																		string localizedString2 = outOfFormat.GetLocalizedString(array2);
																		bool flag22 = (object)storyNotesFound == null;
																		num3 = 0.0;
																		num4 = 0;
																		timeSpan = (TimeSpan)array2;
																		statsPageView = (StatsPageView)(object)outOfFormat;
																		if (!flag22)
																		{
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r14_v10 (GameScripts.UI.Common.UIPanel)+48]");
																			statsPageView = (StatsPageView)0;
																			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r14_v10 (GameScripts.UI.Common.UIPanel)+48]");
																			bool flag23 = (nint)0 == 0;
																			num3 = 0.0;
																			num4 = 0;
																			timeSpan = (TimeSpan)array2;
																			if (!flag23)
																			{
																				nint num11 = (nint)statsPageView;
																				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1232 @ r8_v20 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530]");
																				num = 0;
																				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1232 @ r8_v20 (Il2CppClass<GameScripts.Stats.StatsPageView>)+538]");
																				num4 = 0;
																				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1232 @ r8_v20 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530] (should have been resolved before IL gen)");
																				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r14_v10 (GameScripts.UI.Common.UIPanel)+50]");
																				bool flag24 = (nint)0 == 0;
																				num3 = 0.0;
																				timeSpan = (TimeSpan)localizedString2;
																				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r14_v10 (GameScripts.UI.Common.UIPanel)+50]");
																				statsPageView = (StatsPageView)0;
																				if (!flag24)
																				{
																					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r14_v10 (GameScripts.UI.Common.UIPanel)+50]");
																					GameObject gameObject3 = ((Component)0).gameObject;
																					bool flag25 = (object)gameObject3 == null;
																					num3 = 0.0;
																					timeSpan = (TimeSpan)0;
																					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v115 @ r14_v10 (GameScripts.UI.Common.UIPanel)+50]");
																					statsPageView = (StatsPageView)0;
																					if (!flag25)
																					{
																						gameObject3.SetActive(value: false);
																						((UIPanel)storyNotesFound).ShowRoot();
																						UIPanel uIPanel4 = codePiecesFound;
																						object[] array3 = new object[2];
																						VaultData vaultData = progress.Vault__BackingField;
																						bool flag26 = progress.Vault__BackingField == null;
																						num3 = 0.0;
																						num4 = 0;
																						timeSpan = (TimeSpan)0;
																						statsPageView = (StatsPageView)(object)typeof(object[]);
																						TimeSpan timeSpan15 = (TimeSpan)0;
																						int num12 = 0;
																						TimeSpan timeSpan16 = (TimeSpan)0;
																						TimeSpan timeSpan17 = (TimeSpan)0;
																						if (!flag26)
																						{
																							StatsPageView statsPageView3 = default;
																							object obj19 = default;
																							object obj21 = default;
																							TimeSpan timeSpan21 = default;
																							object obj22 = default;
																							object obj24 = default;
																							object obj25 = default;
																							while (true)
																							{
																								statsPageView = (StatsPageView)(object)vaultData.Fragments__BackingField;
																								bool flag27 = vaultData.Fragments__BackingField == null;
																								num3 = 0.0;
																								num4 = num12;
																								timeSpan = timeSpan16;
																								if (flag27)
																								{
																									break;
																								}
																								if (timeSpan16 < (object)((MonoBehaviour)statsPageView).m_CancellationTokenSource)
																								{
																									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
																									bool flag28 = (object)statsPageView3 == null;
																									num3 = 0.0;
																									num4 = 0;
																									timeSpan = timeSpan15;
																									statsPageView = statsPageView3;
																									if (flag28)
																									{
																										break;
																									}
																									timeSpan15++;
																									TimeSpan timeSpan18 = timeSpan17 + 1;
																									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v190 @ rax_v78 (GameScripts.Stats.StatsPageView)+29]");
																									if ((nint)0 == 0)
																									{
																										timeSpan18 = timeSpan17;
																									}
																									num12 = 0;
																									timeSpan16 = timeSpan15;
																									timeSpan17 = timeSpan18;
																									continue;
																								}
																								TimeSpan timeSpan19 = (TimeSpan)(object)(int)obj19;
																								bool flag29 = array3 == null;
																								num3 = 0.0;
																								num4 = num12;
																								timeSpan = (TimeSpan)(&obj19);
																								statsPageView = (StatsPageView)(object)typeof(int);
																								if (flag29)
																								{
																									break;
																								}
																								if (timeSpan19 != (TimeSpan)(object)0)
																								{
																									nint num13 = (nint)array3;
																									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1286 @ rdx_v64 (Il2CppClass<System.Object[]>)+40]");
																									object obj20 = 0;
																									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																									bool flag30 = obj21 == null;
																									num3 = 0.0;
																									num4 = num12;
																									TimeSpan timeSpan20 = timeSpan19;
																									if (flag30)
																									{
																										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																										throw timeSpan21;
																									}
																								}
																								statsPageView = (StatsPageView)(array3 + 32);
																								array3[0] = timeSpan19;
																								VaultData vaultData2 = progress.Vault__BackingField;
																								bool flag31 = progress.Vault__BackingField == null;
																								num3 = 0.0;
																								num4 = num12;
																								timeSpan = timeSpan19;
																								if (flag31)
																								{
																									break;
																								}
																								bool flag32 = vaultData2.Fragments__BackingField == null;
																								num3 = 0.0;
																								num4 = num12;
																								timeSpan = timeSpan19;
																								if (flag32)
																								{
																									break;
																								}
																								TimeSpan timeSpan22 = (TimeSpan)(object)(int)obj22;
																								if (timeSpan22 != (TimeSpan)(object)0)
																								{
																									nint num14 = (nint)array3;
																									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1313 @ rdx_v62 (Il2CppClass<System.Object[]>)+40]");
																									object obj23 = 0;
																									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
																									bool flag33 = obj24 == null;
																									num3 = 0.0;
																									num4 = num12;
																									TimeSpan timeSpan23 = timeSpan22;
																									if (flag33)
																									{
																										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
																										throw obj25;
																									}
																								}
																								statsPageView = (StatsPageView)(array3 + 40);
																								array3[1] = timeSpan22;
																								bool flag34 = outOfFormat == null;
																								num3 = 0.0;
																								num4 = num12;
																								timeSpan = timeSpan22;
																								if (flag34)
																								{
																									break;
																								}
																								string localizedString3 = outOfFormat.GetLocalizedString(array3);
																								bool flag35 = (object)codePiecesFound == null;
																								num3 = 0.0;
																								num4 = 0;
																								timeSpan = (TimeSpan)array3;
																								statsPageView = (StatsPageView)(object)outOfFormat;
																								if (flag35)
																								{
																									break;
																								}
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r14_v11 (GameScripts.UI.Common.UIPanel)+48]");
																								statsPageView = (StatsPageView)0;
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r14_v11 (GameScripts.UI.Common.UIPanel)+48]");
																								bool flag36 = (nint)0 == 0;
																								num3 = 0.0;
																								num4 = 0;
																								timeSpan = (TimeSpan)array3;
																								if (flag36)
																								{
																									break;
																								}
																								nint num15 = (nint)statsPageView;
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1326 @ r8_v25 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530]");
																								num = 0;
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1326 @ r8_v25 (Il2CppClass<GameScripts.Stats.StatsPageView>)+538]");
																								num4 = 0;
																								Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v1326 @ r8_v25 (Il2CppClass<GameScripts.Stats.StatsPageView>)+530] (should have been resolved before IL gen)");
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r14_v11 (GameScripts.UI.Common.UIPanel)+50]");
																								bool flag37 = (nint)0 == 0;
																								num3 = 0.0;
																								timeSpan = (TimeSpan)localizedString3;
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r14_v11 (GameScripts.UI.Common.UIPanel)+50]");
																								statsPageView = (StatsPageView)0;
																								if (flag37)
																								{
																									break;
																								}
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r14_v11 (GameScripts.UI.Common.UIPanel)+50]");
																								GameObject gameObject4 = ((Component)0).gameObject;
																								bool flag38 = (object)gameObject4 == null;
																								num3 = 0.0;
																								timeSpan = (TimeSpan)0;
																								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r14_v11 (GameScripts.UI.Common.UIPanel)+50]");
																								statsPageView = (StatsPageView)0;
																								if (flag38)
																								{
																									break;
																								}
																								gameObject4.SetActive(value: false);
																								((UIPanel)codePiecesFound).ShowRoot();
																								return;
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
		goto IL_0fc1;
		IL_0fc1:
		throw new NullReferenceException();
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	private string FormatCount(object count)
	{
		//IL_011c: Expected Obj, but got I4
		//IL_012a: Expected I, but got Obj
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_005b: Expected I, but got Obj
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected I, but got Unknown
		object[] array = new object[1];
		bool flag = array == null;
		object obj = 1;
		nint num = (nint)typeof(object[]);
		if (!flag)
		{
			if (count != null)
			{
				nint num2 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdx_v9 (Il2CppClass<System.Object[]>)+40]");
				obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj2 = default;
				bool flag2 = obj2 == null;
				num = (nint)count;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj3 = default;
					throw obj3;
				}
			}
			if (array.Length <= 0)
			{
				return (string)(object)new IndexOutOfRangeException();
			}
			num = (nint)(array + 32);
			array[0] = count;
			bool flag3 = countFormat == null;
			obj = count;
			if (!flag3)
			{
				return countFormat.GetLocalizedString(array);
			}
		}
		throw new NullReferenceException();
	}

	private unsafe string FormatTime(TimeSpan time)
	{
		//IL_0401: Expected I, but got Obj
		//IL_02da: Expected I4, but got Obj
		//IL_02de: Expected I, but got Obj
		//IL_0303: Expected I, but got Obj
		//IL_0074: Expected I4, but got Obj
		//IL_0078: Expected I, but got Obj
		//IL_009d: Expected I, but got Obj
		//IL_00d0: Expected I, but got Obj
		//IL_0336: Expected I, but got Obj
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Expected I, but got Unknown
		//IL_03b7: Expected Obj, but got I
		//IL_00e6: Expected I, but got Obj
		//IL_0171: Expected Obj, but got I
		//IL_018c: Expected I4, but got Obj
		//IL_0190: Expected I, but got Obj
		//IL_01b5: Expected I, but got Obj
		//IL_01cb: Expected I, but got Obj
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected I, but got Unknown
		//IL_0264: Expected Obj, but got I
		nint num = (nint)typeof(TimeSpan);
		TimeSpan timeSpan = default;
		double totalHours = timeSpan.TotalHours;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"comisd xmm0,qword ptr [182F533D0h]\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rcx_v2 (Il2CppClass<System.TimeSpan>)+DC]");
		LocalizedString localizedString;
		object obj = default;
		object[] arguments;
		nint num7;
		nint num6;
		if ((nint)0 >= (nint)0)
		{
			localizedString = hoursFormat;
			object[] array = new object[2];
			totalHours = timeSpan.TotalHours;
			nint num2 = (nint)(object)(int)obj;
			bool flag = array == null;
			nint num3 = (nint)(&obj);
			nint num4 = (nint)typeof(int);
			if (!flag)
			{
				bool flag2 = num2 == 0;
				num3 = (nint)(&obj);
				num4 = (nint)typeof(int);
				if (!flag2)
				{
					nint num5 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rdx_v32 (Il2CppClass<System.Object[]>)+40]");
					num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj2 = default;
					bool flag3 = obj2 == null;
					num4 = num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v207 @ rdx_v32 (Il2CppClass<System.Object[]>)+40]");
					num6 = 0;
					num7 = num2;
					if (flag3)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						IntPtr intPtr = default;
						throw intPtr;
					}
				}
				if (array.Length > 0)
				{
					array[0] = num2;
					int minutes = timeSpan.Minutes;
					object obj3 = default;
					nint num8 = (nint)(object)(int)obj3;
					bool flag4 = num8 == 0;
					num3 = (nint)(&obj3);
					num4 = (nint)typeof(int);
					if (!flag4)
					{
						nint num9 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v472 @ rdx_v30 (Il2CppClass<System.Object[]>)+40]");
						num3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj4 = default;
						bool flag5 = obj4 == null;
						num4 = num8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v472 @ rdx_v30 (Il2CppClass<System.Object[]>)+40]");
						nint num10 = 0;
						IntPtr intPtr2 = num8;
						if (flag5)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							IntPtr intPtr3 = default;
							throw intPtr3;
						}
					}
					if (array.Length > 1)
					{
						num4 = (nint)(array + 40);
						array[1] = num8;
						bool flag6 = localizedString == null;
						arguments = array;
						num3 = num8;
						if (!flag6)
						{
							goto IL_0291;
						}
						goto IL_0406;
					}
				}
				throw new IndexOutOfRangeException();
			}
			goto IL_0406;
		}
		localizedString = minutesFormat;
		object[] array2 = new object[1];
		int minutes2 = timeSpan.Minutes;
		nint num11 = (nint)(object)(int)obj;
		bool flag7 = array2 == null;
		num6 = (nint)(&obj);
		num7 = (nint)typeof(int);
		if (!flag7)
		{
			if (num11 != 0)
			{
				nint num12 = (nint)array2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rdx_v17 (Il2CppClass<System.Object[]>)+40]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj5 = default;
				bool flag8 = obj5 == null;
				nint num4 = num11;
				if (flag8)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj6 = default;
					throw obj6;
				}
			}
			if (array2.Length <= 0)
			{
				return (string)(object)new IndexOutOfRangeException();
			}
			num7 = (nint)(array2 + 32);
			array2[0] = num11;
			bool flag9 = localizedString != null;
			arguments = array2;
			num6 = num11;
			if (flag9)
			{
				goto IL_0291;
			}
		}
		throw new NullReferenceException();
		IL_0406:
		throw new NullReferenceException();
		IL_0291:
		return localizedString.GetLocalizedString(arguments);
	}

	private static int CountFoundCodePieces(VaultData vault)
	{
		//IL_00e7: Expected I4, but got Obj
		bool flag = vault == null;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (!flag)
		{
			object obj = default;
			while (true)
			{
				List<CodeFragmentData> list = vault.Fragments__BackingField;
				if (vault.Fragments__BackingField == null)
				{
					break;
				}
				if (num < list._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj == null)
					{
						break;
					}
					num2++;
					int num4 = num3 + 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v24 @ rax_v4+29]");
					if ((nint)0 == 0)
					{
						num4 = num3;
					}
					num = num2;
					num3 = num4;
					continue;
				}
				return num3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	public StatsPageView()
	{
		LocalizedString localizedString = new LocalizedString();
		countFormat = localizedString;
		outOfFormat = new LocalizedString();
		areaFormat = new LocalizedString();
		multiplierFormat = new LocalizedString();
		tierMultiplierFormat = new LocalizedString();
		hoursFormat = new LocalizedString();
		minutesFormat = new LocalizedString();
		base._002Ector();
	}
}
