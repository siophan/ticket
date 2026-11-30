using System;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Popups;

public class ConfirmPopup : UIPopup
{
	private TMP_Text title;

	private TMP_Text message;

	private Action onConfirmed;

	public void Ask(string title, string message, Action onConfirmed)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0038: Expected I, but got Obj
		TMP_Text tMP_Text = this.title;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v23 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		TMP_Text tMP_Text2 = this.message;
		nint num2 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v58 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		this.onConfirmed = onConfirmed;
		Show();
	}

	public void Confirm()
	{
		Action action = onConfirmed;
		Hide();
		if (onConfirmed != null)
		{
			IntPtr invoke_impl = ((Delegate)action).invoke_impl;
			IntPtr method = ((Delegate)action).method;
			IntPtr method_code = ((Delegate)action).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v15 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	protected override void OnHide()
	{
		onConfirmed = null;
	}

	public ConfirmPopup()
	{
		animationDuration = 0.2f;
		base.scaleAnimationMultiplier = 1.1f;
		((MonoBehaviour)this)._002Ector();
	}
}
