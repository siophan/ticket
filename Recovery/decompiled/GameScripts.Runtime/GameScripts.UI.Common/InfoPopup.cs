using System;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common;

public class InfoPopup : CanvasGroupFader, IInjectable
{
	private TMP_Text text;

	private bool hideWithClick;

	private float autoHideDelay;

	private IInputService inputService;

	private Tween autoHideTween;

	private void Construct(IInputService inputService)
	{
		this.inputService = inputService;
	}

	private void Update()
	{
		if (hideWithClick)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ rax_v5+20]");
			if ((nint)0 != 0)
			{
				Hide();
			}
		}
	}

	public void SetText(string text)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		TMP_Text tMP_Text = this.text;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<TMPro.TMP_Text>)+538]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void Show(string text)
	{
		//IL_0017: Expected I, but got Obj
		TMP_Text tMP_Text = this.text;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ r8_v2 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		Show();
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 28 Invalid \"Jump target not found in method: 0x180639620\"");
		throw new NullReferenceException();
	}

	public override void Show(float duration)
	{
		base.Show(duration);
		StartAutoHide();
	}

	public unsafe override void ShowNow()
	{
		//IL_0052: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180602EB0");
		int num = DOTween.Kill(tweenId);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
		base.canvasGroup.alpha = 1f;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 105 Invalid \"Jump target not found in method: 0x180639620\"");
		throw new NullReferenceException();
	}

	private void StartAutoHide()
	{
		//IL_0081: Invalid comparison between I4 and F4
		if (0f < autoHideDelay)
		{
			if (autoHideTween != null)
			{
				TweenExtensions.Kill(autoHideTween);
			}
			TweenCallback callback = Hide;
			Tween tween = DOVirtual.DelayedCall(autoHideDelay, callback);
			autoHideTween = tween;
		}
	}
}
