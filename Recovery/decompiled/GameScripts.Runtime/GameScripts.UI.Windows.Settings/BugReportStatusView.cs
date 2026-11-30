using Cpp2ILInjected;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings;

public class BugReportStatusView : UIPanel
{
	private TMP_Text label;

	private Color workingColor;

	private Color doneColor;

	private Color failedColor;

	private LocalizedString savingText;

	private LocalizedString savedText;

	private LocalizedString saveFailedText;

	private LocalizedString sendingText;

	private LocalizedString sentText;

	private LocalizedString sendFailedText;

	private LocalizedString cannotSendText;

	private bool isShowing;

	private void OnEnable()
	{
		if (base.IsVisible__BackingField && !isShowing)
		{
			HideRootNow();
		}
	}

	public void ShowSaving()
	{
		//IL_002b: Expected I, but got Obj
		//IL_004c: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = savingText.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v102 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		isShowing = true;
		ShowRoot();
		isShowing = false;
	}

	public void ShowSaved()
	{
		//IL_002b: Expected I, but got Obj
		//IL_004c: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = savedText.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v102 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		isShowing = true;
		ShowRoot();
		isShowing = false;
	}

	public void ShowSaveFailed()
	{
		//IL_002b: Expected I, but got Obj
		//IL_004c: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = saveFailedText.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v102 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		isShowing = true;
		ShowRoot();
		isShowing = false;
	}

	public void ShowSending()
	{
		//IL_002b: Expected I, but got Obj
		//IL_004c: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = sendingText.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v102 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		isShowing = true;
		ShowRoot();
		isShowing = false;
	}

	public void ShowSent()
	{
		//IL_002b: Expected I, but got Obj
		//IL_004c: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = sentText.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v102 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		isShowing = true;
		ShowRoot();
		isShowing = false;
	}

	public void ShowSendFailed()
	{
		//IL_002b: Expected I, but got Obj
		//IL_004c: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = sendFailedText.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v102 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		isShowing = true;
		ShowRoot();
		isShowing = false;
	}

	public void ShowCannotSend()
	{
		//IL_002b: Expected I, but got Obj
		//IL_004c: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = cannotSendText.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v102 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		isShowing = true;
		ShowRoot();
		isShowing = false;
	}

	private void Show(LocalizedString text, Color color)
	{
		//IL_0029: Expected I, but got Obj
		//IL_004a: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		string localizedString = text.GetLocalizedString();
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v104 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		isShowing = true;
		ShowRoot();
		isShowing = false;
	}

	public BugReportStatusView()
	{
		//IL_00c3: Expected VT, but got I
		//IL_00d5: Expected VT, but got I
		//IL_00e7: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53820]");
		workingColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537F0]");
		failedColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53760]");
		doneColor = (Color)0;
		LocalizedString localizedString = new LocalizedString();
		savingText = localizedString;
		savedText = new LocalizedString();
		saveFailedText = new LocalizedString();
		sendingText = new LocalizedString();
		sentText = new LocalizedString();
		sendFailedText = new LocalizedString();
		cannotSendText = new LocalizedString();
		base._002Ector();
	}
}
