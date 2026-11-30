using System;
using Cpp2ILInjected;
using GameScripts.UI.Common;
using GameScripts.UI.ProgressBars;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.TicketRooms;

public class ClearedTicketsView : UIPanel
{
	private TMP_Text countText;

	private ProgressBar bar;

	private string format;

	private int shownCleared;

	private int shownTotal;

	private void OnDestroy()
	{
		Action<Locale> value = ShowCountInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
	}

	public void Show(int clearedCount, int totalCount)
	{
		//IL_0075: Expected F4, but got I4
		//IL_0067: Expected F4, but got I4
		shownCleared = clearedCount;
		shownTotal = totalCount;
		ShowCount();
		Action<Locale> value = ShowCountInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		Action<Locale> value2 = ShowCountInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value2;
		float normalizedValue;
		if (totalCount > 0)
		{
			int num = clearedCount / totalCount;
			normalizedValue = num;
		}
		else
		{
			normalizedValue = 0f;
		}
		if (!base.IsVisible__BackingField)
		{
			bar.UpdateFillNow(normalizedValue);
		}
		else
		{
			bar.UpdateFillAnimated(normalizedValue);
		}
		ShowRoot();
	}

	public void HideNow()
	{
		Action<Locale> value = ShowCountInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		HideRootNow();
	}

	private void ShowCount()
	{
		//IL_0020: Expected I, but got Obj
		//IL_0033: Expected I4, but got Obj
		//IL_0040: Expected I4, but got Obj
		//IL_0071: Expected I, but got Obj
		TMP_Text tMP_Text = countText;
		Locale selectedLocale = LocalizationSettings.SelectedLocale;
		nint num = (nint)selectedLocale;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ rdx_v2 (Il2CppClass<UnityEngine.Localization.Locale>)+1D0] (should have been resolved before IL gen)");
		object obj = default;
		object arg = (int)obj;
		object obj2 = default;
		object arg2 = (int)obj2;
		IFormatProvider provider = default;
		string text = string.Format(provider, format, arg, arg2);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v134 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
	}

	private void ShowCountInLanguage(Locale language)
	{
		ShowCount();
	}

	public ClearedTicketsView()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929657]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		format = "{0:N0} / {1:N0}";
		base._002Ector();
	}
}
