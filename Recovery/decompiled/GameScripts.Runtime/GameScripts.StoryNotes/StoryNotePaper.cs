using System;
using Cpp2ILInjected;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.StoryNotes;

public class StoryNotePaper : MonoBehaviour
{
	private TMP_Text message;

	private StoryNoteConfig note;

	private void OnDestroy()
	{
		Action<Locale> value = ShowInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
	}

	public void Show(StoryNoteConfig note)
	{
		//IL_0025: Expected Obj, but got I
		//IL_0048: Expected I, but got Obj
		this.note = note;
		TMP_Text tMP_Text = message;
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ rdx_v3 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
		object arguments = 0;
		string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(note.Message__BackingField, (object[])arguments);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v151 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		Action<Locale> value = ShowInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
		Action<Locale> value2 = ShowInLanguage;
		LocalizationSettings.SelectedLocaleChanged += value2;
	}

	private void ShowInLanguage(Locale language)
	{
		//IL_0025: Expected Obj, but got I
		//IL_0048: Expected I, but got Obj
		//IL_0058: Expected Obj, but got I
		//IL_0068: Expected Obj, but got I
		while (true)
		{
			StoryNoteConfig storyNoteConfig = note;
			TMP_Text tMP_Text = message;
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ rdx_v2 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
			object arguments = 0;
			string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty(storyNoteConfig.Message__BackingField, (object[])arguments);
			nint num2 = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v116 @ r9_v1 (should have been resolved before IL gen)");
		}
	}
}
