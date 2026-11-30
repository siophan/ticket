using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.UI.Common;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GameScripts.UI.ControlHints;

public class ControlHintView : UIPanel, IInjectable
{
	private LayoutElement layoutElement;

	private Image glyph;

	private InputActionReference action;

	private float rowHeight = 28f;

	private float resizeDuration = 0.15f;

	private Tween resize;

	private IInputService inputService;

	private InputGlyphsConfig glyphs;

	private Sprite authoredGlyph;

	private float glyphHeight;

	public ControlHintId Id
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	private void Construct(IInputService inputService, IConfigsProvider configsProvider)
	{
		this.inputService = inputService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		InputGlyphsConfig inputGlyphsConfig = default;
		glyphs = inputGlyphsConfig;
	}

	private void OnDestroy()
	{
		StopFollowingBindings();
	}

	public void Show()
	{
		//IL_00e1: Expected I, but got Obj
		if (!base.IsVisible__BackingField)
		{
			ShowBoundGlyph();
			Action action = ShowBoundGlyph;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action action2 = ShowBoundGlyph;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action<ControlScheme> action3 = ShowBoundGlyph;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action<ControlScheme> action4 = ShowBoundGlyph;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			GameObject gameObject = base.gameObject;
			if (!gameObject.activeSelf)
			{
				LayoutElement layoutElement = this.layoutElement;
				nint num = (nint)layoutElement;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v276 @ r8_v13 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3F0] (should have been resolved before IL gen)");
			}
			ShowRoot();
			ResizeTo(rowHeight);
		}
	}

	public void Hide()
	{
		if (base.IsVisible__BackingField)
		{
			StopFollowingBindings();
			HideRoot();
			ResizeTo(0f);
		}
	}

	public void HideNow()
	{
		//IL_006e: Expected I, but got Obj
		//IL_007e: Expected Obj, but got I
		//IL_008e: Expected Obj, but got I
		StopFollowingBindings();
		HideRootNow();
		bool flag = resize == null;
		bool flag2 = false;
		if (!flag)
		{
			TweenExtensions.Kill(resize);
			flag2 = false;
		}
		LayoutElement layoutElement = this.layoutElement;
		nint num = (nint)layoutElement;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ r8_v2 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3F0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ r8_v2 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3F8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v39 @ rax_v5 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void FollowBindings()
	{
		ShowBoundGlyph();
		Action action = ShowBoundGlyph;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action action2 = ShowBoundGlyph;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<ControlScheme> action3 = ShowBoundGlyph;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<ControlScheme> action4 = ShowBoundGlyph;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void StopFollowingBindings()
	{
		if (inputService != null)
		{
			Action action = ShowBoundGlyph;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
			Action<ControlScheme> action2 = ShowBoundGlyph;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void ShowBoundGlyph(ControlScheme scheme)
	{
		ShowBoundGlyph();
	}

	private void ShowBoundGlyph()
	{
		throw new Exception("Decompilation failed: Stack state not settling! (500001 blocks already visited)");
	}

	private void ShowGlyph(Sprite sprite)
	{
		bool flag = sprite;
		glyph.enabled = flag;
		glyph.sprite = sprite;
		if ((bool)sprite)
		{
			RectTransform rectTransform = glyph.rectTransform;
			Rect rect = sprite.rect;
			Rect rect2 = sprite.rect;
			Vector2 sizeDelta = default;
			rectTransform.sizeDelta = sizeDelta;
		}
	}

	private void RememberAuthoredGlyph()
	{
		if (!authoredGlyph)
		{
			Image image = glyph;
			authoredGlyph = image.m_Sprite;
			RectTransform rectTransform = glyph.rectTransform;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			float num = default;
			glyphHeight = num;
		}
	}

	private void ResizeTo(float height)
	{
		if (resize != null)
		{
			TweenExtensions.Kill(resize);
		}
		DOGetter<float> getter = () =>
		{
			//IL_0017: Expected I, but got Obj
			//IL_0027: Expected Obj, but got I
			//IL_0037: Expected Obj, but got I
			LayoutElement layoutElement = this.layoutElement;
			nint num = (nint)layoutElement;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3E0]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3E8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
			/*Error: End of method reached without returning.*/;
		};
		DOSetter<float> setter = (float value) =>
		{
			//IL_0017: Expected I, but got Obj
			//IL_0027: Expected Obj, but got I
			//IL_0037: Expected Obj, but got I
			LayoutElement layoutElement = this.layoutElement;
			nint num = (nint)layoutElement;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3F0]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3F8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
			/*Error: End of method reached without returning.*/;
		};
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, height, resizeDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		resize = tween;
	}

	private float _003CResizeTo_003Eb__25_0()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		LayoutElement layoutElement = this.layoutElement;
		nint num = (nint)layoutElement;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3E0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rdx_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3E8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void _003CResizeTo_003Eb__25_1(float value)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		LayoutElement layoutElement = this.layoutElement;
		nint num = (nint)layoutElement;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3F0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<UnityEngine.UI.LayoutElement>)+3F8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}
