using System;
using System.Collections.Generic;
using System.Text;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeCardView : UIPanel, IInjectable
{
	private TMP_Text title;

	private TMP_Text effectLine;

	private TMP_Text message;

	private TMP_Text footer;

	private LocalizedString buyFormat;

	private LocalizedString ownedText;

	private LocalizedString needsFormat;

	private LocalizedString needsSeparator;

	private LocalizedString notForSaleText;

	private LocalizedString fullGameText;

	private Color shortPriceColor;

	private readonly List<UpgradeRank> missingRequirements;

	private readonly StringBuilder requirementTitles;

	private IUpgradesService upgradesService;

	private UpgradesConfig config;

	private RectTransform rectTransform;

	private UpgradeRank shownRank;

	private bool isPriceShown;

	private bool isShownPriceCovered;

	public RectTransform RectTransform
	{
		get
		{
			if ((bool)rectTransform)
			{
				return rectTransform;
			}
			Transform transform = base.transform;
			bool flag = (object)transform == null;
			RectTransform result = null;
			if (!flag)
			{
				bool flag2 = (object)transform.GetType() != typeof(RectTransform);
				Transform transform2 = null;
				if (!flag2)
				{
					transform2 = transform;
				}
				bool flag3 = (object)transform2 == null;
				result = (RectTransform)transform2;
				if (flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					RectTransform result2 = default;
					return result2;
				}
			}
			rectTransform = result;
			return result;
		}
	}

	private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider)
	{
		this.upgradesService = upgradesService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		UpgradesConfig upgradesConfig = default;
		config = upgradesConfig;
	}

	public void ShowNode(UpgradeRank rank)
	{
		//IL_0022: Expected I, but got Obj
		//IL_005f: Expected I, but got Obj
		//IL_006d: Expected Obj, but got I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_038a: Expected F4, but got Obj
		//IL_00f8: Expected I, but got Obj
		//IL_024a: Expected I, but got Obj
		//IL_025a: Expected VT, but got I
		//IL_0187: Expected I, but got Obj
		//IL_0197: Expected VT, but got I
		//IL_0130: Expected Obj, but got I
		//IL_0139: Expected Obj, but got I4
		//IL_01dd: Expected Obj, but got I
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		UpgradesConfig upgradesConfig = config;
		UpgradeRankConfig rank2;
		UpgradeRank upgradeRank = default;
		UpgradeRankState upgradeRankState = default;
		object[] array;
		object obj11 = default;
		nint num;
		UpgradeRank upgradeRank2;
		float num3 = default;
		if ((object)config != null)
		{
			rank2 = config.GetRank(upgradeRank);
			num = (nint)this.upgradesService;
			if (this.upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
				shownRank = upgradeRank;
				num = (nint)this.upgradesService;
				object obj = upgradeRankState - 1;
				bool flag = (nint)obj < 1;
				object obj2 = obj - 1;
				bool flag2 = obj2 == null;
				bool flag3 = flag | flag2;
				isPriceShown = flag3;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
				bool flag4 = default;
				isShownPriceCovered = flag4;
				array = new object[1];
				if (rank2.ShownValueMultipliedBy__BackingField != UpgradeId.None)
				{
					IUpgradesService upgradesService = this.upgradesService;
					nint num2 = (nint)upgradesService;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v388 @ r10_v5 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
					if ((nint)0 >= (nint)0)
					{
						goto IL_0170;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v388 @ r10_v5 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+90]");
					object obj3 = 0;
					object obj4 = 0;
					while (true)
					{
						object obj5 = obj4 + obj4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ r8_v16+v438 @ rax_v31*8]");
						if (0 == (nint)typeof(IUpgradesService))
						{
							break;
						}
						obj4++;
						object obj6 = obj4;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v388 @ r10_v5 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
						if ((nint)obj6 < 0)
						{
							continue;
						}
						goto IL_0170;
					}
					object obj7 = obj4 + obj4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ r8_v16+8+v496 @ rcx_v28*8]");
					object obj8 = (nint)0 + (nint)1;
					object obj9 = obj8 + 19;
					object obj10 = obj9 << 4;
					obj11 = obj10 + num2;
					goto IL_017f;
				}
				num3 = rank2.Value__BackingField;
				upgradeRank2 = upgradeRank;
				goto IL_0381;
			}
		}
		throw new NullReferenceException();
		IL_0170:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_017f;
		IL_017f:
		num = (nint)obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v493 @ rax_v25+8]");
		upgradeRank2 = (UpgradeRank)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v493 @ rax_v25] (should have been resolved before IL gen)");
		num3 *= rank2.Value__BackingField;
		goto IL_0381;
		IL_0381:
		object obj12 = default;
		UpgradesConfig upgradesConfig2 = (UpgradesConfig)(object)(float)obj12;
		if ((object)upgradesConfig2 != null)
		{
			nint num4 = (nint)array;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v514 @ rdx_v17 (Il2CppClass<System.Object[]>)+40]");
			UpgradeRank upgradeRank3 = (UpgradeRank)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			object obj13 = default;
			bool flag5 = obj13 == null;
			upgradesConfig = upgradesConfig2;
			if (flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
				object obj14 = default;
				throw obj14;
			}
		}
		array[0] = upgradesConfig2;
		string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(((UpgradeCardConfig)rank2).EffectLine__BackingField, array);
		string footerText = GetFooter(upgradeRank, rank2, upgradeRankState);
		Show(rank2, localizedStringOrEmpty, footerText);
	}

	public void ShowBoardRoot()
	{
		//IL_0037: Expected Obj, but got I
		UpgradesConfig upgradesConfig = config;
		isPriceShown = false;
		UpgradeCardConfig upgradeCardConfig = upgradesConfig.Root__BackingField;
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rdx_v2 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
		object arguments = 0;
		string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(upgradeCardConfig.EffectLine__BackingField, (object[])arguments);
		string localizedString = notForSaleText.GetLocalizedString();
		Show(upgradeCardConfig, localizedStringOrEmpty, localizedString);
	}

	public void RefreshPrice()
	{
		if (base.IsVisible__BackingField && isPriceShown)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
			object obj = default;
			if ((nint)obj != (isShownPriceCovered ? 1 : 0))
			{
				ShowNode(shownRank);
			}
		}
	}

	public void Hide()
	{
		HideRoot();
	}

	public void HideNow()
	{
		HideRootNow();
	}

	private void Show(UpgradeCardConfig card, string effect, string footerText)
	{
		//IL_0025: Expected Obj, but got I
		//IL_0048: Expected I, but got Obj
		//IL_0069: Expected I, but got Obj
		//IL_0093: Expected Obj, but got I
		//IL_00c0: Expected I, but got Obj
		//IL_018d: Expected I, but got Obj
		TMP_Text tMP_Text = title;
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ rdx_v2 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
		object arguments = 0;
		string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(card.Title__BackingField, (object[])arguments);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v256 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = effectLine;
		nint num3 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v258 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v295 @ rdx_v7 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
		object arguments2 = 0;
		string localizedStringOrEmpty2 = LocalizedStringExtensions.GetLocalizedStringOrEmpty(card.Message__BackingField, (object[])arguments2);
		TMP_Text tMP_Text3 = message;
		nint num5 = (nint)tMP_Text3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v297 @ r8_v8 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		GameObject gameObject = message.gameObject;
		int num6 = localizedStringOrEmpty2._stringLength ^ localizedStringOrEmpty2._stringLength;
		int num7 = localizedStringOrEmpty2._stringLength & num6;
		bool flag = num7 < 0;
		bool flag2 = localizedStringOrEmpty2._stringLength < 0;
		bool flag3 = localizedStringOrEmpty2._stringLength == 0;
		bool flag4 = flag2 == flag;
		bool flag5 = !flag3;
		bool active = flag5 & flag4;
		gameObject.SetActive(active);
		TMP_Text tMP_Text4 = footer;
		nint num8 = (nint)tMP_Text4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v310 @ r8_v11 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		ShowRoot();
		RectTransform layoutRoot = RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRoot);
	}

	private string GetFooter(UpgradeRank rank, UpgradeRankConfig rankConfig, UpgradeRankState state)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0312: Expected I, but got Obj
		//IL_0322: Expected Obj, but got I
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Expected Obj, but got Unknown
		//IL_03c6: Expected VT, but got Obj
		//IL_00ff: Expected I, but got Obj
		//IL_010f: Expected VT, but got I
		//IL_01b3: Expected I, but got Obj
		//IL_01c3: Expected Obj, but got I
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected Obj, but got Unknown
		//IL_026f: Expected VT, but got Obj
		UpgradeRankState upgradeRankState = default;
		bool flag = upgradeRankState == UpgradeRankState.Owned;
		LocalizedString localizedString;
		UpgradeRankConfig upgradeRankConfig2 = default;
		object[] arguments;
		LocalizedString localizedString2;
		UpgradeRankConfig upgradeRankConfig;
		UpgradeCardView upgradeCardView2;
		if (!flag)
		{
			object obj = upgradeRankState - 1;
			UpgradeRank rank2 = default;
			if (!flag)
			{
				object obj2 = obj - 1;
				if (!flag)
				{
					object obj3 = obj2 - 1;
					localizedString = ((flag || (nint)obj3 != 1) ? notForSaleText : fullGameText);
					goto IL_0443;
				}
				object[] array = new object[2];
				string missingRequirementTitles = GetMissingRequirementTitles(rank2);
				bool flag2 = array == null;
				upgradeRankConfig = null;
				if (!flag2)
				{
					if (missingRequirementTitles != null)
					{
						nint num = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ rdx_v29 (Il2CppClass<System.Object[]>)+40]");
						UpgradeRank upgradeRank = (UpgradeRank)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj4 = default;
						bool flag3 = obj4 == null;
						upgradeRankConfig = null;
						UpgradeCardView upgradeCardView = (UpgradeCardView)(object)missingRequirementTitles;
						if (flag3)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							string text = default;
							throw text;
						}
					}
					if (array.Length > 0)
					{
						array[0] = missingRequirementTitles;
						string price = GetPrice(rank2, upgradeRankConfig2);
						if (price != null)
						{
							nint num2 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v504 @ rdx_v27 (Il2CppClass<System.Object[]>)+40]");
							object obj5 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj6 = default;
							bool flag4 = obj6 == null;
							upgradeRankState = UpgradeRankState.Owned;
							upgradeRankConfig = upgradeRankConfig2;
							string text2 = price;
							if (flag4)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								string text3 = default;
								throw text3;
							}
						}
						if (array.Length > 1)
						{
							upgradeCardView2 = (UpgradeCardView)(array + 40);
							array[1] = price;
							bool flag5 = needsFormat == null;
							upgradeRankState = UpgradeRankState.Owned;
							upgradeRankConfig = upgradeRankConfig2;
							rank2 = (UpgradeRank)price;
							if (flag5)
							{
								goto IL_040d;
							}
							arguments = array;
							localizedString2 = needsFormat;
							goto IL_04df;
						}
					}
					goto IL_0496;
				}
			}
			else
			{
				object[] array2 = new object[1];
				string price2 = GetPrice(rank2, upgradeRankConfig2);
				bool flag6 = array2 == null;
				upgradeRankState = UpgradeRankState.Owned;
				upgradeRankConfig = upgradeRankConfig2;
				if (!flag6)
				{
					if (price2 != null)
					{
						nint num3 = (nint)array2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ rdx_v17 (Il2CppClass<System.Object[]>)+40]");
						object obj7 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj8 = default;
						bool flag7 = obj8 == null;
						upgradeRankState = UpgradeRankState.Owned;
						string text4 = price2;
						if (flag7)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							object obj9 = default;
							throw obj9;
						}
					}
					if (array2.Length <= 0)
					{
						goto IL_0496;
					}
					upgradeCardView2 = (UpgradeCardView)(array2 + 32);
					array2[0] = price2;
					bool flag8 = buyFormat == null;
					upgradeRankState = UpgradeRankState.Owned;
					upgradeRankConfig = upgradeRankConfig2;
					rank2 = (UpgradeRank)price2;
					if (!flag8)
					{
						arguments = array2;
						localizedString2 = buyFormat;
						goto IL_04df;
					}
				}
			}
			goto IL_040d;
		}
		localizedString = ownedText;
		goto IL_0443;
		IL_04df:
		return localizedString2.GetLocalizedString(arguments);
		IL_0496:
		return (string)(object)new IndexOutOfRangeException();
		IL_0443:
		bool flag9 = localizedString == null;
		upgradeRankConfig = upgradeRankConfig2;
		upgradeCardView2 = (UpgradeCardView)(object)localizedString;
		if (!flag9)
		{
			return localizedString.GetLocalizedString();
		}
		goto IL_040d;
		IL_040d:
		throw new NullReferenceException();
	}

	private float GetShownValue(UpgradeRankConfig rankConfig)
	{
		//IL_003e: Expected I, but got Obj
		//IL_0076: Expected Obj, but got I
		//IL_007f: Expected Obj, but got I4
		//IL_010b: Expected Obj, but got I
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		if (rankConfig.ShownValueMultipliedBy__BackingField != UpgradeId.None)
		{
			IUpgradesService upgradesService = this.upgradesService;
			nint num = (nint)upgradesService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_00b6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v142 @ r8_v5+v145 @ rax_v9*8]");
				if (0 == (nint)typeof(IUpgradesService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ r10_v1 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_00b6;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v142 @ r8_v5+8+v203 @ rcx_v9*8]");
			object obj6 = (nint)0 + (nint)1;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_00c5;
		}
		return rankConfig.Value__BackingField;
		IL_00c5:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v200 @ rax_v3] (should have been resolved before IL gen)");
		object obj10 = default;
		return (float)obj10 * rankConfig.Value__BackingField;
		IL_00b6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00c5;
	}

	private string GetPrice(UpgradeRank rank, UpgradeRankConfig rankConfig)
	{
		string text = rankConfig.Price__BackingField.ToSingleLineString();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
		object obj = default;
		if (obj != null)
		{
			return text;
		}
		string[] array = new string[5];
		if (array != null)
		{
			array[0] = "<color=#";
			Color color = default;
			string text2 = ColorUtility.ToHtmlStringRGBA(ref color);
			array[1] = text2;
			array[2] = ">";
			array[3] = text;
			array[4] = "</color>";
			return string.Concat(array);
		}
		return (string)(object)new NullReferenceException();
	}

	private string GetMissingRequirementTitles(UpgradeRank rank)
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_039e: Expected Obj, but got I4
		//IL_02db: Expected Obj, but got I4
		//IL_02f1: Expected Obj, but got I
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected Obj, but got Unknown
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected Obj, but got Unknown
		//IL_0350: Expected I, but got Obj
		IUpgradesService upgradesService = this.upgradesService;
		if (this.upgradesService != null)
		{
			nint num = (nint)upgradesService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+90]");
			object obj = 0;
			int num2 = 0;
			while (true)
			{
				object obj2 = num2 + num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r8_v13+v237 @ rax_v23*8]");
				if (0 == (nint)typeof(IUpgradesService))
				{
					break;
				}
				num2++;
				int num3 = num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Upgrades.IUpgradesService>)+126]");
				if ((nint)num3 < (nint)0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj3 = num2 + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v234 @ r8_v13+8+v295 @ rcx_v23*8]");
			object obj4 = (nint)0 + (nint)7;
			object obj5 = obj4 + 19;
			object obj6 = obj5 << 4;
			object obj7 = obj6 + num;
			goto IL_0094;
		}
		goto IL_035a;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v292 @ rax_v4] (should have been resolved before IL gen)");
		if (requirementTitles != null)
		{
			StringBuilder stringBuilder = requirementTitles.Clear();
			List<UpgradeRank> list = missingRequirements;
			bool flag = missingRequirements == null;
			int num4 = 0;
			int num5 = 0;
			if (!flag)
			{
				while (true)
				{
					int num6 = num5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v8 (System.Collections.Generic.List`1<GameScripts.Upgrades.UpgradeRank>)+18]");
					if ((nint)num6 < (nint)0)
					{
						if (num4 > 0)
						{
							if (needsSeparator == null)
							{
								break;
							}
							string localizedString = needsSeparator.GetLocalizedString();
							if (requirementTitles == null)
							{
								break;
							}
							StringBuilder stringBuilder2 = requirementTitles.Append(localizedString);
						}
						if (missingRequirements == null)
						{
							break;
						}
						UpgradeRank rank2 = missingRequirements.get_Item(num4);
						if ((object)config == null)
						{
							break;
						}
						UpgradeRankConfig rank3 = config.GetRank(rank2);
						if (rank3 == null)
						{
							break;
						}
						object[] arguments = Array.Empty<object>();
						string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(((UpgradeCardConfig)rank3).Title__BackingField, arguments);
						if (requirementTitles == null)
						{
							break;
						}
						StringBuilder stringBuilder3 = requirementTitles.Append(localizedStringOrEmpty);
						list = missingRequirements;
						num4++;
						if (missingRequirements == null)
						{
							break;
						}
						num5 = num4;
						continue;
					}
					StringBuilder stringBuilder4 = requirementTitles;
					if (requirementTitles != null)
					{
						nint num7 = (nint)stringBuilder4;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v394 @ rdx_v7 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)");
					}
					break;
				}
			}
		}
		goto IL_035a;
		IL_035a:
		return (string)(object)new NullReferenceException();
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	public UpgradeCardView()
	{
		//IL_009e: Expected VT, but got I
		LocalizedString localizedString = new LocalizedString();
		buyFormat = localizedString;
		ownedText = new LocalizedString();
		needsFormat = new LocalizedString();
		needsSeparator = new LocalizedString();
		notForSaleText = new LocalizedString();
		fullGameText = new LocalizedString();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C30]");
		shortPriceColor = (Color)0;
		missingRequirements = new List<UpgradeRank>();
		requirementTitles = new StringBuilder();
		base._002Ector();
	}
}
