using System;
using Cpp2ILInjected;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows;

public class RunFinishedContinueButtonClickHandler : MonoBehaviour
{
	private BaseButton button;

	private RunFinishedWindow runFinishedWindow;

	private void OnEnable()
	{
		Action value = Continue;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = Continue;
		button.OnClickUp -= value;
	}

	private void Continue()
	{
		Action value = Continue;
		button.OnClickUp -= value;
		RunFinishedWindow runFinishedWindow = this.runFinishedWindow;
		Action onContinueClicked = runFinishedWindow.OnContinueClicked;
		if (runFinishedWindow.OnContinueClicked != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v82.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}
}
