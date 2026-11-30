using System;
using Cpp2ILInjected;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class ReportStatusView : UIPanel
{
	private TMP_Text label;

	private Color workingColor;

	private Color doneColor;

	private Color failedColor;

	private LocalizedString savingText;

	private LocalizedString savedFormat;

	private LocalizedString sendingText;

	private LocalizedString sentText;

	private string copiedText;

	private LocalizedString saveFailedFormat;

	private LocalizedString sendFailedFormat;

	private LocalizedString cannotSendText;

	public void ShowSaving()
	{
		//IL_0026: Expected I, but got Obj
		//IL_0047: Expected I, but got Obj
		string localizedString = savingText.GetLocalizedString();
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v71 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void ShowSaved(string fileName)
	{
		//IL_0197: Expected Obj, but got I4
		//IL_01a5: Expected I, but got Obj
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected I, but got Unknown
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_005b: Expected I, but got Obj
		//IL_00cd: Expected I, but got Obj
		//IL_00e3: Expected I, but got Obj
		//IL_0101: Expected Obj, but got I
		//IL_0125: Expected I, but got Obj
		//IL_0154: Expected Obj, but got I
		object[] array = new object[1];
		bool flag = array == null;
		object[] array2 = (object[])1;
		nint num = (nint)typeof(object[]);
		if (!flag)
		{
			if (fileName != null)
			{
				nint num2 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rdx_v12 (Il2CppClass<System.Object[]>)+40]");
				array2 = (object[])0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj = default;
				bool flag2 = obj == null;
				num = (nint)fileName;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj2 = default;
					throw obj2;
				}
			}
			num = (nint)(array + 32);
			array[0] = fileName;
			bool flag3 = savedFormat == null;
			array2 = (object[])(object)fileName;
			if (!flag3)
			{
				string localizedString = savedFormat.GetLocalizedString(array);
				num = (nint)label;
				bool flag4 = (object)label == null;
				nint num3 = unchecked((nint)null);
				array2 = array;
				if (!flag4)
				{
					object obj3 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r8_v5+538]");
					num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v235 @ r8_v5+530] (should have been resolved before IL gen)");
					num = (nint)label;
					bool flag5 = (object)label == null;
					array2 = (object[])(object)localizedString;
					if (!flag5)
					{
						object obj4 = num;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v236 @ r8_v7+2A0] (should have been resolved before IL gen)");
						ShowRoot();
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	public void ShowSaveFailed(string reason)
	{
		//IL_0197: Expected Obj, but got I4
		//IL_01a5: Expected I, but got Obj
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected I, but got Unknown
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_005b: Expected I, but got Obj
		//IL_00cd: Expected I, but got Obj
		//IL_00e3: Expected I, but got Obj
		//IL_0101: Expected Obj, but got I
		//IL_0125: Expected I, but got Obj
		//IL_0154: Expected Obj, but got I
		object[] array = new object[1];
		bool flag = array == null;
		object[] array2 = (object[])1;
		nint num = (nint)typeof(object[]);
		if (!flag)
		{
			if (reason != null)
			{
				nint num2 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rdx_v12 (Il2CppClass<System.Object[]>)+40]");
				array2 = (object[])0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj = default;
				bool flag2 = obj == null;
				num = (nint)reason;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj2 = default;
					throw obj2;
				}
			}
			num = (nint)(array + 32);
			array[0] = reason;
			bool flag3 = saveFailedFormat == null;
			array2 = (object[])(object)reason;
			if (!flag3)
			{
				string localizedString = saveFailedFormat.GetLocalizedString(array);
				num = (nint)label;
				bool flag4 = (object)label == null;
				nint num3 = unchecked((nint)null);
				array2 = array;
				if (!flag4)
				{
					object obj3 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r8_v5+538]");
					num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v235 @ r8_v5+530] (should have been resolved before IL gen)");
					num = (nint)label;
					bool flag5 = (object)label == null;
					array2 = (object[])(object)localizedString;
					if (!flag5)
					{
						object obj4 = num;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v236 @ r8_v7+2A0] (should have been resolved before IL gen)");
						ShowRoot();
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	public void ShowSending()
	{
		//IL_0026: Expected I, but got Obj
		//IL_0047: Expected I, but got Obj
		string localizedString = sendingText.GetLocalizedString();
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v71 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void ShowSent()
	{
		//IL_0026: Expected I, but got Obj
		//IL_0047: Expected I, but got Obj
		string localizedString = sentText.GetLocalizedString();
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v71 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void ShowSendFailed(string reason)
	{
		//IL_0197: Expected Obj, but got I4
		//IL_01a5: Expected I, but got Obj
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected I, but got Unknown
		//IL_002a: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_005b: Expected I, but got Obj
		//IL_00cd: Expected I, but got Obj
		//IL_00e3: Expected I, but got Obj
		//IL_0101: Expected Obj, but got I
		//IL_0125: Expected I, but got Obj
		//IL_0154: Expected Obj, but got I
		object[] array = new object[1];
		bool flag = array == null;
		object[] array2 = (object[])1;
		nint num = (nint)typeof(object[]);
		if (!flag)
		{
			if (reason != null)
			{
				nint num2 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rdx_v12 (Il2CppClass<System.Object[]>)+40]");
				array2 = (object[])0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
				object obj = default;
				bool flag2 = obj == null;
				num = (nint)reason;
				if (flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
					object obj2 = default;
					throw obj2;
				}
			}
			num = (nint)(array + 32);
			array[0] = reason;
			bool flag3 = sendFailedFormat == null;
			array2 = (object[])(object)reason;
			if (!flag3)
			{
				string localizedString = sendFailedFormat.GetLocalizedString(array);
				num = (nint)label;
				bool flag4 = (object)label == null;
				nint num3 = unchecked((nint)null);
				array2 = array;
				if (!flag4)
				{
					object obj3 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v235 @ r8_v5+538]");
					num3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v235 @ r8_v5+530] (should have been resolved before IL gen)");
					num = (nint)label;
					bool flag5 = (object)label == null;
					array2 = (object[])(object)localizedString;
					if (!flag5)
					{
						object obj4 = num;
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v236 @ r8_v7+2A0] (should have been resolved before IL gen)");
						ShowRoot();
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	public void ShowCannotSend()
	{
		//IL_0026: Expected I, but got Obj
		//IL_0047: Expected I, but got Obj
		string localizedString = cannotSendText.GetLocalizedString();
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v71 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v98 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void ShowCopied()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0038: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v18 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v57 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public void Hide()
	{
		HideRoot();
	}

	private void Show(string text, Color color)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0038: Expected I, but got Obj
		TMP_Text tMP_Text = label;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = label;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v55 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)");
		ShowRoot();
	}

	public ReportStatusView()
	{
		//IL_00d3: Expected VT, but got I
		//IL_00e5: Expected VT, but got I
		//IL_00f7: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53840]");
		workingColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F537D0]");
		failedColor = (Color)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53800]");
		doneColor = (Color)0;
		LocalizedString localizedString = new LocalizedString();
		savingText = localizedString;
		savedFormat = new LocalizedString();
		sendingText = new LocalizedString();
		sentText = new LocalizedString();
		copiedText = "The summary is on the clipboard.";
		saveFailedFormat = new LocalizedString();
		sendFailedFormat = new LocalizedString();
		cannotSendText = new LocalizedString();
		base._002Ector();
	}
}
