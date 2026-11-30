using System;
using Cpp2ILInjected;
using GameScripts.Services.SettingsService;
using GameScripts.UI.Popups;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class SettingsPopup : UIPopup
{
	private ISettingsService settingsService;

	private bool hasUnsavedChanges;

	private void Construct(ISettingsService settingsService)
	{
		this.settingsService = settingsService;
	}

	protected override void OnShow()
	{
		Action<SettingId> action = NoteUnsavedChange;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action action2 = NoteUnsavedChange;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	protected override void OnHide()
	{
		StopNotingChanges();
		if (hasUnsavedChanges)
		{
			hasUnsavedChanges = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	protected override void OnDestroy()
	{
		if ((bool)closeButton)
		{
			Action value = Hide;
			closeButton.OnClickUp -= value;
		}
		if (settingsService != null)
		{
			StopNotingChanges();
		}
	}

	private void StopNotingChanges()
	{
		Action<SettingId> action = NoteUnsavedChange;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action action2 = NoteUnsavedChange;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void NoteUnsavedChange(SettingId id)
	{
		hasUnsavedChanges = true;
	}

	private void NoteUnsavedChange()
	{
		hasUnsavedChanges = true;
	}

	private void SaveUnsavedChanges()
	{
		if (hasUnsavedChanges)
		{
			hasUnsavedChanges = false;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	public SettingsPopup()
	{
		animationDuration = 0.2f;
		base.scaleAnimationMultiplier = 1.1f;
		((MonoBehaviour)this)._002Ector();
	}
}
