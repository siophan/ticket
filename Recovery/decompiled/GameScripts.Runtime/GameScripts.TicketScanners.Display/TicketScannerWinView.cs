using System;
using Cpp2ILInjected;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Currency.Common;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.TicketScanners.Display;

public class TicketScannerWinView : UIPanel
{
	private TMP_Text amountText;

	private TMP_Text tierText;

	private AttractAnimation pop;

	private LocalizedString multipliedTierFormat;

	private LocalizedString jackpotFormat;

	private Color jackpotColor;

	private Color? tierLineColor;

	private TicketTiersConfig.TicketTierConfig shownTier;

	private TicketScannerConfig.ScanMultiplier shownFace;

	private void OnDestroy()
	{
		if (shownTier != null)
		{
			TicketTiersConfig.TicketTierConfig ticketTierConfig = shownTier;
			LocalizedString.ChangeHandler value = ShowTierName;
			ticketTierConfig.DisplayName__BackingField.StringChanged -= value;
		}
	}

	public void Show(Price payout, TicketTiersConfig.TicketTierConfig tier, TicketScannerConfig.ScanMultiplier face)
	{
		//IL_0211: Invalid comparison between VT and I4
		//IL_0068: Expected I, but got Obj
		//IL_0078: Expected Obj, but got I
		//IL_001c: Expected I, but got Obj
		//IL_003b: Expected VT, but got I4
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00df: Expected VT, but got Obj
		//IL_00ec: Expected I, but got Obj
		//IL_018b: Expected I, but got Obj
		//IL_0193: Expected I, but got Obj
		//IL_01a3: Expected Obj, but got I
		//IL_0150: Expected Obj, but got I4
		//IL_01fc: Expected I, but got Obj
		object obj2 = default;
		object obj5 = default;
		while (true)
		{
			if ((Color)tierLineColor == (Color)(object)0)
			{
				TMP_Text tMP_Text = tierText;
				nint num = (nint)tMP_Text;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v104 @ r8_v17 (Il2CppClass<TMPro.TMP_Text>)+290] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DBE0");
				tierLineColor = (Color?)(object)0;
				_ = 0;
				object obj = obj2;
			}
			TMP_Text tMP_Text2 = amountText;
			string text = payout.ToSingleLineStringWithPlus();
			nint num2 = (nint)tMP_Text2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v316 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v316 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			TMP_Text tMP_Text3 = tierText;
			if (face.IsJackpot__BackingField)
			{
				Color color = jackpotColor;
			}
			else
			{
				object obj4 = this + 128;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DF50");
				Color color = (Color)obj5;
			}
			nint num3 = (nint)tMP_Text3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v333 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
			if (shownTier != null)
			{
				TicketTiersConfig.TicketTierConfig ticketTierConfig = shownTier;
				LocalizedString.ChangeHandler value = ShowTierName;
				ticketTierConfig.DisplayName__BackingField.StringChanged -= value;
				obj3 = 0;
			}
			shownTier = tier;
			shownFace = face;
			TMP_Text tMP_Text4 = tierText;
			nint num4 = (nint)typeof(string);
			nint num5 = (nint)tMP_Text4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v372 @ rax_v13 (Il2CppClass<System.String>)+98]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v373 @ r8_v9 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			LocalizedString.ChangeHandler value2 = ShowTierName;
			tier.DisplayName__BackingField.StringChanged += value2;
			ShowRoot();
			AttractAnimation attractAnimation = pop;
			nint num6 = (nint)attractAnimation;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v381 @ rdx_v15 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180] (should have been resolved before IL gen)");
		}
	}

	public void Hide()
	{
		HideRoot();
	}

	private void ShowTierName(string tierName)
	{
		//IL_002b: Expected I, but got Obj
		//IL_003b: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		TMP_Text tMP_Text = tierText;
		string text = FormatTierLine(tierName, shownFace);
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v18 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v21 @ r9_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private unsafe string FormatTierLine(string tierName, TicketScannerConfig.ScanMultiplier face)
	{
		//IL_0289: Expected I4, but got Obj
		//IL_028d: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I4
		//IL_0083: Expected I, but got Obj
		//IL_0325: Expected Obj, but got I
		//IL_02d4: Expected I, but got Obj
		//IL_02e4: Expected Obj, but got I
		//IL_00a9: Expected Obj, but got I4
		//IL_0128: Expected I, but got Obj
		//IL_00cd: Expected I, but got Obj
		//IL_00dd: Expected Obj, but got I
		//IL_0151: Expected I4, but got Obj
		//IL_0155: Expected I, but got Obj
		//IL_0171: Expected Obj, but got Ref
		//IL_017f: Expected I, but got Obj
		//IL_0195: Expected I, but got Obj
		//IL_01a5: Expected Obj, but got I
		//IL_01d6: Expected Obj, but got I
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected I, but got Unknown
		//IL_022e: Expected Obj, but got I
		//IL_0247: Expected Obj, but got I
		object obj2 = default;
		if (!face.IsJackpot__BackingField)
		{
			string text2 = default;
			if (face.Multiplier__BackingField > 1)
			{
				object[] array = new object[2];
				bool flag = array == null;
				string text = (string)2;
				nint num = (nint)typeof(object[]);
				if (!flag)
				{
					bool flag2 = text2 == null;
					text = (string)2;
					string text3 = (string)(object)typeof(object[]);
					if (!flag2)
					{
						nint num2 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v312 @ rdx_v27 (Il2CppClass<System.Object[]>)+40]");
						text = (string)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj = default;
						bool flag3 = obj == null;
						text3 = text2;
						if (flag3)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							IntPtr intPtr = default;
							throw intPtr;
						}
					}
					bool flag4 = array.Length <= 0;
					num = (nint)text3;
					if (!flag4)
					{
						array[0] = text2;
						nint num3 = (nint)(object)(int)obj2;
						bool flag5 = num3 == 0;
						text = (string)(&obj2);
						num = (nint)typeof(int);
						if (!flag5)
						{
							nint num4 = (nint)array;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v469 @ rdx_v25 (Il2CppClass<System.Object[]>)+40]");
							text = (string)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj3 = default;
							bool flag6 = obj3 == null;
							num = num3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v469 @ rdx_v25 (Il2CppClass<System.Object[]>)+40]");
							string text4 = (string)0;
							IntPtr intPtr2 = num3;
							if (flag6)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								IntPtr intPtr3 = default;
								throw intPtr3;
							}
						}
						if (array.Length > 1)
						{
							num = (nint)(array + 40);
							array[1] = num3;
							bool flag7 = multipliedTierFormat == null;
							text = (string)num3;
							if (!flag7)
							{
								return multipliedTierFormat.GetLocalizedString(array);
							}
							goto IL_035c;
						}
					}
					throw new IndexOutOfRangeException();
				}
				goto IL_035c;
			}
			return text2;
		}
		object[] array2 = new object[1];
		nint num5 = (nint)(object)(int)obj2;
		if (array2 != null)
		{
			if (num5 != 0)
			{
				nint num6 = (nint)array2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v339 @ rdx_v16 (Il2CppClass<System.Object[]>)+40]");
				string text = (string)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj4 = default;
				bool flag8 = obj4 == null;
				nint num = num5;
				if (flag8)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj5 = default;
					throw obj5;
				}
			}
			array2[0] = num5;
			if (jackpotFormat != null)
			{
				return jackpotFormat.GetLocalizedString(array2);
			}
		}
		return (string)(object)new NullReferenceException();
		IL_035c:
		throw new NullReferenceException();
	}

	public TicketScannerWinView()
	{
		//IL_0030: Expected VT, but got I
		LocalizedString localizedString = new LocalizedString();
		multipliedTierFormat = localizedString;
		jackpotFormat = new LocalizedString();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F539A0]");
		jackpotColor = (Color)0;
		base._002Ector();
	}
}
