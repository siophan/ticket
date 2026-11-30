using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class CopyAnalyticsIdButtonClickHandler : MonoBehaviour, IInjectable
{
	private BaseButton button;

	private IAnalyticsService analyticsService;

	private void Construct(IAnalyticsService analyticsService)
	{
		this.analyticsService = analyticsService;
	}

	private void OnEnable()
	{
		Action value = CopyId;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = CopyId;
		button.OnClickUp -= value;
	}

	private void CopyId()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		string systemCopyBuffer = default;
		GUIUtility.systemCopyBuffer = systemCopyBuffer;
	}
}
