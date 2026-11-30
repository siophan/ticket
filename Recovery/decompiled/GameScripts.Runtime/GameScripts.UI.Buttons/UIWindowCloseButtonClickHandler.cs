using System;
using Cpp2ILInjected;
using GameScripts.UI.Windows;
using UnityEngine;

namespace GameScripts.UI.Buttons;

public class UIWindowCloseButtonClickHandler : MonoBehaviour
{
	private BaseButton button;

	private UIWindow window;

	private void OnEnable()
	{
		Action value = Close;
		button.OnClickUp += value;
	}

	private void OnDisable()
	{
		Action value = Close;
		button.OnClickUp -= value;
	}

	private void Close()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		UIWindow uIWindow = window;
		nint num = (nint)uIWindow;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1D0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<GameScripts.UI.Windows.UIWindow>)+1D8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
