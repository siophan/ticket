using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class Dimmer : MonoBehaviour
{
	private Image bg;

	private float initialDimmerAlpha;

	public bool IsShown
	{
		get
		{
			//IL_009f: Expected I4, but got Obj
			//IL_0031: Expected I, but got Obj
			Image image = bg;
			if ((object)bg != null)
			{
				nint num = (nint)image;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v12 @ r8_v1 (Il2CppClass<UnityEngine.UI.Image>)+290] (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rax_v3+C]");
				bool flag = (nint)0 < (nint)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ rax_v3+C]");
				bool flag2 = (nint)0 == 0;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Start()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0033: Expected F4, but got I
		Image image = bg;
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ r8_v2 (Il2CppClass<UnityEngine.UI.Image>)+290] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rax_v4+C]");
		initialDimmerAlpha = 0f;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	private void Initialize()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0033: Expected F4, but got I
		Image image = bg;
		nint num = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v15 @ r8_v2 (Il2CppClass<UnityEngine.UI.Image>)+290] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rax_v4+C]");
		initialDimmerAlpha = 0f;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	public void Show()
	{
		//IL_004d: Expected I, but got Obj
		//IL_006e: Expected I, but got Obj
		int num = DOTween.Kill(bg);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		Image image = bg;
		nint num2 = (nint)image;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v109 @ r8_v4 (Il2CppClass<UnityEngine.UI.Image>)+290] (should have been resolved before IL gen)");
		Image image2 = bg;
		nint num3 = (nint)image2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v160 @ r8_v6 (Il2CppClass<UnityEngine.UI.Image>)+2A0] (should have been resolved before IL gen)");
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOFade(bg, initialDimmerAlpha, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A530");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A510");
	}

	public void Hide()
	{
		int num = DOTween.Kill(bg);
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOFade(bg, 0f, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A530");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A510");
		TweenCallback tweenCallback = () =>
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	private void _003CHide_003Eb__7_0()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}
}
