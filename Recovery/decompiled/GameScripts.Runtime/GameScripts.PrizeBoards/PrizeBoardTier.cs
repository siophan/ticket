using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace GameScripts.PrizeBoards;

public class PrizeBoardTier : MonoBehaviour, IInjectable
{
	private TicketTierId tierId;

	private TMP_Text nameText;

	private RawImage symbol;

	private TMP_Text prizeText;

	private TMP_Text chanceText;

	private LocalizedString chanceFormat;

	private TicketTiersConfig tiersConfig;

	private LadyLuckConfig ladyLuckConfig;

	private IUpgradesService upgradesService;

	private void Construct(IConfigsProvider configsProvider, IUpgradesService upgradesService)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00d6: Expected I, but got Obj
		//IL_01c0: Expected Obj, but got I
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_016e: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I
		//IL_0117: Expected Obj, but got I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_0218: Expected Obj, but got I
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v9+v71 @ rax_v27*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v9+8+v126 @ rdx_v16*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rbp_v1 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rax_v3+8]");
		TicketTiersConfig config = ((IConfigsProvider)0).GetConfig<TicketTiersConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v143 @ rax_v4 (GameScripts.TicketTiers.TicketTiersConfig)+8] (should have been resolved before IL gen)");
		TicketTiersConfig ticketTiersConfig = default;
		tiersConfig = ticketTiersConfig;
		nint num4 = 0;
		nint num5 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v147 @ r9_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_014e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v147 @ r9_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ rcx_v14+v226 @ rax_v16*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v147 @ r9_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_014e;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ rcx_v14+8+v280 @ rdx_v13*8]");
		nint num6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ rbp_v2 (Il2CppMethodInfo)+50]");
		object obj15 = num6 + 0;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num5;
		goto IL_015d;
		IL_015d:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v282 @ rax_v7+8]");
		LadyLuckConfig config2 = ((IConfigsProvider)0).GetConfig<LadyLuckConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v287 @ rax_v8 (GameScripts.TicketTiers.LadyLuckConfig)+8] (should have been resolved before IL gen)");
		LadyLuckConfig ladyLuckConfig = default;
		this.ladyLuckConfig = ladyLuckConfig;
		this.upgradesService = upgradesService;
		return;
		IL_014e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_015d;
	}

	private void Start()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		TicketTierId lowestTier;
		if ((nint)obj > 0)
		{
			LadyLuckConfig ladyLuckConfig = this.ladyLuckConfig;
			lowestTier = ladyLuckConfig.LowestTier__BackingField;
		}
		else
		{
			lowestTier = TicketTierId.Common;
		}
		Fill(tiersConfig, 0f, lowestTier);
		Action<UpgradeRank> action = OnUpgradePurchased;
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
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		TicketTierId lowestTier;
		if ((nint)obj > 0)
		{
			LadyLuckConfig ladyLuckConfig = this.ladyLuckConfig;
			lowestTier = ladyLuckConfig.LowestTier__BackingField;
		}
		else
		{
			lowestTier = TicketTierId.Common;
		}
		Fill(tiersConfig, 0f, lowestTier);
	}

	private void OnUpgradePurchased(UpgradeRank rank)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		TicketTierId lowestTier;
		if ((nint)obj > 0)
		{
			LadyLuckConfig ladyLuckConfig = this.ladyLuckConfig;
			lowestTier = ladyLuckConfig.LowestTier__BackingField;
		}
		else
		{
			lowestTier = TicketTierId.Common;
		}
		ShowChance(tiersConfig, 0f, lowestTier);
	}

	private float GetLuck()
	{
		//IL_0015: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
		return 0f;
	}

	private TicketTierId GetLowestTier()
	{
		//IL_0076: Expected I4, but got Obj
		if (upgradesService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			if ((nint)obj <= 0)
			{
				return TicketTierId.Common;
			}
			LadyLuckConfig ladyLuckConfig = this.ladyLuckConfig;
			if ((object)this.ladyLuckConfig != null)
			{
				return ladyLuckConfig.LowestTier__BackingField;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (TicketTierId)ex;
	}

	private void Fill(TicketTiersConfig config, float luck, TicketTierId lowestTier)
	{
		//IL_0046: Expected I, but got Obj
		//IL_0067: Expected I, but got Obj
		//IL_00b8: Expected I, but got Obj
		TicketTiersConfig.TicketTierConfig config2 = config.GetConfig(tierId);
		TMP_Text tMP_Text = nameText;
		string localizedString = config2.DisplayName__BackingField.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v207 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = nameText;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v209 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		symbol.texture = config2.Symbol__BackingField;
		TMP_Text tMP_Text3 = prizeText;
		string text = config2.Payout__BackingField.ToSingleLineString();
		nint num3 = (nint)tMP_Text3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v211 @ r8_v8 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		ShowChance(config, luck, lowestTier);
	}

	private unsafe void ShowChance(TicketTiersConfig config, float luck, TicketTierId lowestTier)
	{
		//IL_01b3: Expected Obj, but got I4
		//IL_01c1: Expected I, but got Obj
		//IL_0039: Expected F4, but got Obj
		//IL_003d: Expected I, but got Obj
		//IL_0059: Expected Obj, but got Ref
		//IL_0067: Expected I, but got Obj
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected I, but got Unknown
		//IL_00f9: Expected Obj, but got I
		//IL_0112: Expected Obj, but got I
		//IL_009a: Expected I, but got Obj
		//IL_00aa: Expected Obj, but got I
		//IL_0156: Expected I, but got Obj
		//IL_016c: Expected I, but got Obj
		TMP_Text tMP_Text = chanceText;
		object[] array = new object[1];
		bool flag = (object)config == null;
		object[] array2 = (object[])1;
		nint num = (nint)typeof(object[]);
		if (!flag)
		{
			float luck2 = default;
			TicketTierId lowestTier2 = default;
			float chance = config.GetChance(tierId, luck2, lowestTier2);
			float num2 = chance * 100f;
			object obj = default;
			nint num3 = (nint)(object)(float)obj;
			bool flag2 = array == null;
			array2 = (object[])(&obj);
			num = (nint)typeof(float);
			if (!flag2)
			{
				if (num3 != 0)
				{
					nint num4 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v181 @ rdx_v12 (Il2CppClass<System.Object[]>)+40]");
					array2 = (object[])0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj2 = default;
					bool flag3 = obj2 == null;
					num = num3;
					if (flag3)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj3 = default;
						throw obj3;
					}
				}
				num = (nint)(array + 32);
				array[0] = num3;
				bool flag4 = chanceFormat == null;
				array2 = (object[])num3;
				if (!flag4)
				{
					string localizedString = chanceFormat.GetLocalizedString(array);
					bool flag5 = (object)chanceText == null;
					array2 = array;
					num = (nint)chanceFormat;
					if (!flag5)
					{
						nint num5 = (nint)tMP_Text;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v268 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	public PrizeBoardTier()
	{
		LocalizedString localizedString = new LocalizedString();
		chanceFormat = localizedString;
		base._002Ector();
	}
}
