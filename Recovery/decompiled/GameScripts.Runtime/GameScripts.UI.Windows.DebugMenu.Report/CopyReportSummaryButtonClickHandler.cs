using System;
using Cpp2ILInjected;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class CopyReportSummaryButtonClickHandler : MonoBehaviour, IInjectable
{
	private BaseButton button;

	private TMP_InputField note;

	private ReportStatusView status;

	private IBugReportService bugReportService;

	private void Construct(IBugReportService bugReportService)
	{
		this.bugReportService = bugReportService;
	}

	private void OnEnable()
	{
		Action value = CopySummary;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = CopySummary;
		button.OnClickUp -= value;
	}

	private void CopySummary()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00c6: Expected Obj, but got I
		//IL_00ed: Expected Obj, but got I
		//IL_0131: Expected Obj, but got I
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		TMP_InputField tMP_InputField = note;
		IBugReportService bugReportService = this.bugReportService;
		nint num = (nint)bugReportService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.BugReports.IBugReportService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.BugReports.IBugReportService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ r8_v10+v139 @ rax_v17*8]");
			if (0 == (nint)typeof(IBugReportService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r10_v2 (Il2CppClass<GameScripts.BugReports.IBugReportService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ r8_v10+8+v229 @ rcx_v14*8]");
		object obj6 = (nint)0 + (nint)5;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v226 @ rax_v5] (should have been resolved before IL gen)");
		string systemCopyBuffer = default;
		GUIUtility.systemCopyBuffer = systemCopyBuffer;
		UIPanel uIPanel = status;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rbx_v3 (GameScripts.UI.Common.UIPanel)+48]");
		object obj10 = 0;
		object obj11 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v250 @ r8_v4+530] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rbx_v3 (GameScripts.UI.Common.UIPanel)+48]");
		object obj12 = 0;
		object obj13 = obj12;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v252 @ r8_v6+2A0] (should have been resolved before IL gen)");
		uIPanel.ShowRoot();
	}
}
