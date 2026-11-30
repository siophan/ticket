using System;
using System.Globalization;
using Cpp2ILInjected;
using GameScripts.BugReports;
using GameScripts.UI.Windows.DebugMenu.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class LogDetailsView : MonoBehaviour
{
	private TMP_Text title;

	private TMP_Text body;

	private ScrollRect scrollRect;

	private string titleFormat;

	private string repeatsFormat;

	private Color errorColor;

	private Color warningColor;

	private Color messageColor;

	private string nothingPickedText;

	private int maxCharacters;

	private void Awake()
	{
		//IL_001d: Expected I, but got Obj
		//IL_0025: Expected I, but got Obj
		//IL_0035: Expected Obj, but got I
		//IL_0056: Expected I, but got Obj
		//IL_0077: Expected I, but got Obj
		TMP_Text tMP_Text = title;
		nint num = (nint)typeof(string);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ rax_v3 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v16 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = body;
		nint num3 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		ScrollRect scrollRect = this.scrollRect;
		nint num4 = (nint)scrollRect;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v100 @ rdx_v5 (Il2CppClass<UnityEngine.UI.ScrollRect>)+3E0] (should have been resolved before IL gen)");
		ScrollRect scrollRect2 = this.scrollRect;
		Vector2 anchoredPosition = default;
		scrollRect2.m_Content.anchoredPosition = anchoredPosition;
	}

	public void Show(LogEntry entry)
	{
		//IL_0060: Expected I, but got Obj
		//IL_0070: Expected Obj, but got I
		//IL_00b6: Expected I, but got Obj
		//IL_0179: Expected I, but got Obj
		//IL_00ff: Expected I, but got Obj
		//IL_010f: Expected Obj, but got I
		//IL_02a7: Expected I, but got Obj
		//IL_02c8: Expected I, but got Obj
		TMP_Text tMP_Text = title;
		int num = default;
		object arg = (LogType)num;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		DateTime dateTime = default;
		string arg2 = dateTime.ToString("HH:mm:ss.fff", invariantCulture);
		string text = string.Format(titleFormat, arg, arg2);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v415 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v415 @ r8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		if (entry.RepeatCount__BackingField > 1)
		{
			TMP_Text tMP_Text2 = title;
			nint num3 = (nint)tMP_Text2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v453 @ rdx_v27 (Il2CppClass<TMPro.TMP_Text>)+520] (should have been resolved before IL gen)");
			object arg3 = num;
			string text2 = string.Format(repeatsFormat, arg3);
			string text4 = default;
			string text3 = text4 + text2;
			nint num4 = (nint)tMP_Text2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ r8_v22 (Il2CppClass<TMPro.TMP_Text>)+530]");
			obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v506 @ r8_v22 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		}
		TMP_Text tMP_Text3 = title;
		if (entry.IsError)
		{
			Color color = errorColor;
		}
		else if (entry.IsWarning)
		{
			Color color = warningColor;
		}
		else
		{
			Color color = messageColor;
		}
		nint num5 = (nint)tMP_Text3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v507 @ r8_v9 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		string text5 = entry.StackTrace__BackingField;
		string text8;
		if (text5._stringLength > 0)
		{
			string text6 = entry.Message__BackingField.TrimEnd();
			string text7 = entry.StackTrace__BackingField.TrimEnd();
			text8 = text6 + "\n\n" + text7;
		}
		else
		{
			text8 = entry.Message__BackingField.TrimEnd();
		}
		bool flag = text8._stringLength <= maxCharacters;
		string source = text8;
		if (!flag)
		{
			string text9 = text8.Substring(0, maxCharacters);
			string text10 = text9 + "…";
			source = text10;
		}
		TMP_Text tMP_Text4 = body;
		string text11 = FontSafeText.Make(source, tMP_Text4.m_fontAsset);
		nint num6 = (nint)tMP_Text4;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v582 @ r8_v14 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		ScrollRect scrollRect = this.scrollRect;
		nint num7 = (nint)scrollRect;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v584 @ rdx_v16 (Il2CppClass<UnityEngine.UI.ScrollRect>)+3E0] (should have been resolved before IL gen)");
		ScrollRect scrollRect2 = this.scrollRect;
		Vector2 anchoredPosition = default;
		scrollRect2.m_Content.anchoredPosition = anchoredPosition;
	}

	private void ShowNothingPicked()
	{
		//IL_001d: Expected I, but got Obj
		//IL_0025: Expected I, but got Obj
		//IL_0035: Expected Obj, but got I
		//IL_0056: Expected I, but got Obj
		//IL_0077: Expected I, but got Obj
		TMP_Text tMP_Text = title;
		nint num = (nint)typeof(string);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ rax_v3 (Il2CppClass<System.String>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v16 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = body;
		nint num3 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		ScrollRect scrollRect = this.scrollRect;
		nint num4 = (nint)scrollRect;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v100 @ rdx_v5 (Il2CppClass<UnityEngine.UI.ScrollRect>)+3E0] (should have been resolved before IL gen)");
		ScrollRect scrollRect2 = this.scrollRect;
		Vector2 anchoredPosition = default;
		scrollRect2.m_Content.anchoredPosition = anchoredPosition;
	}

	private void ScrollToTop()
	{
		//IL_0017: Expected I, but got Obj
		ScrollRect scrollRect = this.scrollRect;
		nint num = (nint)scrollRect;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ rdx_v2 (Il2CppClass<UnityEngine.UI.ScrollRect>)+3E0] (should have been resolved before IL gen)");
		ScrollRect scrollRect2 = this.scrollRect;
		Vector2 anchoredPosition = default;
		scrollRect2.m_Content.anchoredPosition = anchoredPosition;
	}

	public LogDetailsView()
	{
		//IL_006d: Expected VT, but got I
		//IL_007f: Expected VT, but got I
		//IL_0091: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839293BB]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		titleFormat = "{0}   {1}";
		repeatsFormat = "   ×{0}";
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537D0]");
		errorColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53830]");
		messageColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537C0]");
		warningColor = (Color)0;
		nothingPickedText = "Pick a line of the log to read it in full, with its stack trace.";
		maxCharacters = 8000;
		base._002Ector();
	}
}
