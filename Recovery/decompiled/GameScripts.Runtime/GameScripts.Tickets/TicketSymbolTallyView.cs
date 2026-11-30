using System;
using System.Globalization;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Currency.Common;
using GameScripts.TicketTiers;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Tickets;

public class TicketSymbolTallyView : UIPanel
{
	private TicketSymbolTallyRowView[] rows;

	private void OnDestroy()
	{
		Action<Locale> value = ShowTiersInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
	}

	public void Show(Func<TicketTierId, int> getFoundCount)
	{
		//IL_003c: Expected Obj, but got I4
		//IL_0045: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I4
		//IL_0057: Expected Obj, but got I4
		//IL_008e: Expected Obj, but got I
		//IL_00ad: Expected Obj, but got I
		//IL_0113: Expected Obj, but got I
		//IL_00ed: Expected Obj, but got I
		//IL_0132: Expected Obj, but got I
		//IL_0156: Expected Obj, but got I
		//IL_0180: Expected Obj, but got I
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		Action<Locale> value = ShowTiersInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		Action<Locale> value2 = ShowTiersInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value2;
		TicketSymbolTallyRowView[] array = rows;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		int num = default;
		int num2 = default;
		while ((nint)obj4 < array.Length)
		{
			TicketSymbolTallyRowView[] array2 = rows;
			Locale selectedLocale = LocalizationSettings.SelectedLocale;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r14_v5+v105 @ rax_v18 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
			((TicketSymbolTallyRowView)0).ShowTier(selectedLocale);
			TicketSymbolTallyRowView[] array3 = rows;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r14_v5+v86 @ rbx_v9 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rbx_v10+70]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rbx_v10+70]");
				TweenExtensions.Kill((Tween)0);
			}
			_ = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rbx_v10+58]");
			((CanvasGroup)0).alpha = 0f;
			TicketSymbolTallyRowView[] array4 = rows;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r14_v5+v109 @ rax_v23 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [getFoundCount @ rdx (System.Func`2<GameScripts.TicketTiers.TicketTierId, System.Int32>)+18] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rbx_v11+40]");
			object obj7 = 0;
			string text = num.ToString();
			object obj8 = obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ r8_v11+530]");
			obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v384 @ r8_v11+530] (should have been resolved before IL gen)");
			array = rows;
			obj2++;
			obj += 8;
			num = num2;
			obj4 = obj2;
		}
		MarkLeader();
		ShowRoot();
	}

	public void Hide()
	{
		Action<Locale> value = ShowTiersInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		HideRoot();
	}

	public void HideNow()
	{
		Action<Locale> value = ShowTiersInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		HideRootNow();
	}

	public void CountUp(TicketTierId symbol, int count)
	{
		//IL_003b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_007a: Expected Obj, but got I
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_017a: Expected I, but got Obj
		//IL_01bd: Expected I4, but got Obj
		//IL_01d3: Expected I, but got Obj
		TicketSymbolTallyRowView[] array = rows;
		if (rows != null)
		{
			nint num = 32;
			object obj = 0;
			object obj2 = 0;
			int num2 = default;
			int num3 = default;
			TicketTierId ticketTierId = default;
			object actualValue = default;
			while (true)
			{
				if ((nint)obj < array.Length)
				{
					if ((nint)obj2 < array.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbx_v1 (GameScripts.Tickets.TicketSymbolTallyRowView[])+v155 @ r9_v2 (Il2CppMethodInfo)]");
						TicketSymbolTallyRowView ticketSymbolTallyRowView = (TicketSymbolTallyRowView)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbx_v1 (GameScripts.Tickets.TicketSymbolTallyRowView[])+v155 @ r9_v2 (Il2CppMethodInfo)]");
						if ((nint)0 == 0)
						{
							break;
						}
						if (ticketSymbolTallyRowView.Symbol__BackingField != ticketTierId)
						{
							obj2++;
							num += 8;
							obj = obj2;
							continue;
						}
						TicketSymbolTallyRowView ticketSymbolTallyRowView2 = array[obj2];
						if ((object)array[obj2] == null)
						{
							break;
						}
						TMP_Text countText = ticketSymbolTallyRowView2.countText;
						ticketSymbolTallyRowView2.Count__BackingField = num2;
						string text = num3.ToString();
						bool flag = (object)ticketSymbolTallyRowView2.countText == null;
						ticketTierId = TicketTierId.Common;
						if (!flag)
						{
							nint num4 = (nint)countText;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+530]");
							num = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v239 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
							AttractAnimation pulse = ticketSymbolTallyRowView2.pulse;
							bool flag2 = (object)ticketSymbolTallyRowView2.pulse == null;
							ticketTierId = (TicketTierId)text;
							if (flag2)
							{
								break;
							}
							nint num5 = (nint)pulse;
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v243 @ rdx_v12 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimation>)+180] (should have been resolved before IL gen)");
							MarkLeader();
							return;
						}
						throw new NullReferenceException();
					}
					throw new IndexOutOfRangeException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_value_box\"");
				string text2 = name;
				string message = text2 + " has no row for this symbol.";
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException("symbol", actualValue, message);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				throw ex;
			}
		}
		throw new NullReferenceException();
	}

	private void StartFollowingLanguage()
	{
		Action<Locale> value = ShowTiersInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		Action<Locale> value2 = ShowTiersInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value2;
	}

	private void StopFollowingLanguage()
	{
		Action<Locale> value = ShowTiersInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
	}

	private void ShowTiersInLanguage(Locale language)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I
		//IL_0064: Expected Obj, but got I
		//IL_008b: Expected Obj, but got I
		//IL_009b: Expected Obj, but got I
		//IL_00b1: Expected Obj, but got I
		//IL_0104: Expected Obj, but got I
		//IL_0114: Expected Obj, but got I
		//IL_012a: Expected Obj, but got I
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		TicketSymbolTallyRowView[] array = rows;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		LocaleIdentifier localeIdentifier = default;
		while ((nint)obj2 < array.Length)
		{
			TicketSymbolTallyRowView[] array2 = rows;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r15_v5+v113 @ rax_v9 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
			Component component = (Component)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r15_v5+v113 @ rax_v9 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
			GameObject gameObject = ((Component)0).gameObject;
			gameObject.SetActive(value: true);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rbx_v6 (UnityEngine.Component)+68]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rbx_v6 (UnityEngine.Component)+30]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rcx_v7+10]");
			string localizedString = ((LocalizedString)0).GetLocalizedString();
			CultureInfo cultureInfo = localeIdentifier.CultureInfo;
			string text = localizedString.ToUpper(cultureInfo);
			object obj6 = obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v350 @ r8_v8+530] (should have been resolved before IL gen)");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rbx_v6 (UnityEngine.Component)+68]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rbx_v6 (UnityEngine.Component)+38]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v161 @ rcx_v12+40]");
			string text2 = ((Price)0).ToSingleLineString();
			object obj9 = obj8;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v352 @ r8_v10+530] (should have been resolved before IL gen)");
			array = rows;
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	private void MarkLeader()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_015e: Expected Obj, but got I4
		//IL_0051: Expected Obj, but got I
		//IL_0066: Expected Obj, but got I
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		//IL_0260: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected Obj, but got Unknown
		//IL_029e: Expected F4, but got I4
		//IL_01d4: Expected Obj, but got I
		//IL_0313: Expected Obj, but got I4
		TicketSymbolTallyRowView[] array = rows;
		object obj = 32;
		int num = 0;
		int num2 = 0;
		bool flag = false;
		int num3 = 0;
		while (num < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r8_v7+v13 @ rcx_v1 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rcx_v1 (GameScripts.Tickets.TicketSymbolTallyRowView[])+v52 @ r8_v7]");
			TicketSymbolTallyRowView ticketSymbolTallyRowView = (TicketSymbolTallyRowView)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ rax_v15+78]");
			if ((nint)0 <= (nint)num3)
			{
				if (ticketSymbolTallyRowView.Count__BackingField == num3)
				{
					flag = (byte)((flag ? 1u : 0u) + 1u) != 0;
					num2++;
					obj += 8;
					num = num2;
				}
				else
				{
					num2++;
					obj += 8;
					num = num2;
				}
			}
			else
			{
				num3 = ticketSymbolTallyRowView.Count__BackingField;
				num2++;
				obj += 8;
				num = num2;
				flag = true;
			}
		}
		TicketSymbolTallyRowView[] array2 = array;
		object obj3 = 32;
		int num4 = 0;
		for (int i = 0; num4 < array2.Length; array2 = rows, i++, obj3 += 8, num4 = i)
		{
			TicketSymbolTallyRowView ticketSymbolTallyRowView2;
			float alpha;
			if (num3 > 0 && flag)
			{
				TicketSymbolTallyRowView[] array3 = rows;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rsi_v4+v130 @ rax_v14 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
				ticketSymbolTallyRowView2 = (TicketSymbolTallyRowView)0;
				if (ticketSymbolTallyRowView2.Count__BackingField == num3)
				{
					if (ticketSymbolTallyRowView2.IsLeading__BackingField)
					{
						continue;
					}
					alpha = ticketSymbolTallyRowView2.leadGlowOpacity;
					ticketSymbolTallyRowView2.IsLeading__BackingField = flag;
					goto IL_02fd;
				}
			}
			TicketSymbolTallyRowView[] array4 = rows;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ rsi_v4+v142 @ rcx_v8 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
			ticketSymbolTallyRowView2 = (TicketSymbolTallyRowView)0;
			if (!ticketSymbolTallyRowView2.IsLeading__BackingField)
			{
				continue;
			}
			ticketSymbolTallyRowView2.IsLeading__BackingField = false;
			alpha = 0f;
			goto IL_02fd;
			IL_02fd:
			ticketSymbolTallyRowView2.FadeLeadGlow(alpha);
			obj = 0;
		}
	}

	private TicketSymbolTallyRowView GetRow(TicketTierId symbol)
	{
		//IL_003b: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I4
		//IL_007a: Expected Obj, but got I
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		TicketSymbolTallyRowView[] array = rows;
		if (rows != null)
		{
			nint num = 32;
			object obj = 0;
			object obj2 = 0;
			object actualValue = default;
			while (true)
			{
				if ((nint)obj < array.Length)
				{
					if ((nint)obj2 < array.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v2 (Il2CppMethodInfo)+v2 @ r11_v1 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
						object obj3 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v2 (Il2CppMethodInfo)+v2 @ r11_v1 (GameScripts.Tickets.TicketSymbolTallyRowView[])]");
						if ((nint)0 == 0)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v19 @ rcx_v16+20]");
						if ((nint)0 != (nint)symbol)
						{
							obj2++;
							num += 8;
							obj = obj2;
							continue;
						}
						return array[obj2];
					}
					throw new IndexOutOfRangeException();
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				Cpp2ILHelpers.NoteDecompilerIssue("Unknown call target operand: \"il2cpp_value_box\"");
				string text = name;
				string message = text + " has no row for this symbol.";
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException("symbol", actualValue, message);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
				throw ex;
			}
		}
		throw new NullReferenceException();
	}
}
