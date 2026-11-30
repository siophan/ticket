using System;
using Cpp2ILInjected;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings;

public class VideoSettingsApplyButtonClickHandler : MonoBehaviour
{
	private BaseButton button;

	private VideoSettingsChanges changes;

	private void OnEnable()
	{
		Action value = Apply;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = Apply;
		button.OnClickUp -= value;
	}

	private void Apply()
	{
		//IL_006e: Expected I, but got Obj
		//IL_005c: Expected I, but got Obj
		VideoSettingsChanges videoSettingsChanges = changes;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		videoSettingsChanges.RememberAppliedValues();
		bool flag = videoSettingsChanges.HasUnappliedChanges();
		CubequadButton applyButton = videoSettingsChanges.applyButton;
		if (!flag)
		{
			nint num = (nint)applyButton;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v127 @ rdx_v7 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+480] (should have been resolved before IL gen)");
		}
		nint num2 = (nint)applyButton;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: [v128 @ rdx_v5 (Il2CppClass<GameScripts.UI.Buttons.CubequadButton>)+470] (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
