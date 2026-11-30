using System;
using Cpp2ILInjected;
using GameScripts.BugReports;
using GameScripts.Core.Common;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class OpenReportsFolderButtonClickHandler : MonoBehaviour, IInjectable
{
	private BaseButton button;

	private IBugReportService bugReportService;

	private void Construct(IBugReportService bugReportService)
	{
		this.bugReportService = bugReportService;
	}

	private void OnEnable()
	{
		Action value = OpenReportsFolder;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = OpenReportsFolder;
		button.OnClickUp -= value;
	}

	private void OpenReportsFolder()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}
}
