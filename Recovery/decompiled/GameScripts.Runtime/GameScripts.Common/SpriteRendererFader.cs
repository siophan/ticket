using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.Common;

public class SpriteRendererFader : ShowerHider
{
	protected SpriteRenderer spriteRenderer;

	private Color initialColor;

	public SpriteRenderer SpriteRenderer => spriteRenderer;

	protected override void Initialize()
	{
		//IL_0014: Expected I, but got Obj
		//IL_0078: Expected I, but got Obj
		Color color = spriteRenderer.color;
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v26 @ r8_v2 (Il2CppClass<GameScripts.Common.SpriteRendererFader>)+1E0] (should have been resolved before IL gen)");
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		if (hideOnAwake)
		{
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v77 @ rdx_v7 (Il2CppClass<GameScripts.Common.SpriteRendererFader>)+1D0] (should have been resolved before IL gen)");
		}
	}

	public unsafe void Show(Color color, float duration)
	{
		//IL_008a: Expected VT, but got Ref
		//IL_0029: Expected VT, but got Ref
		//IL_0031: Expected VT, but got Obj
		Color color2 = default;
		if (showAlwaysFromInitialValue)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
			spriteRenderer.color = (Color)(&color2);
			object obj = default;
			color2 = (Color)obj;
		}
		spriteRenderer.enabled = true;
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleSprite.DOColor(spriteRenderer, (Color)(&color2), duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
	}

	public unsafe void Show(Color color)
	{
		//IL_0010: Expected VT, but got Ref
		object obj = default;
		Show((Color)(&obj), defaultDuration);
	}

	public unsafe override void Show(float duration)
	{
		//IL_0087: Expected VT, but got Ref
		//IL_0027: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ rdx_v5 (Il2CppClass<GameScripts.Common.SpriteRendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v32.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		object obj = default;
		Show((Color)(&obj), duration);
	}

	public unsafe override void ShowNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0050: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v9 (Il2CppClass<GameScripts.Common.SpriteRendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		object obj = default;
		spriteRenderer.color = (Color)(&obj);
		spriteRenderer.enabled = true;
	}

	public override void Hide(float duration)
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v49 @ rdx_v9 (Il2CppClass<GameScripts.Common.SpriteRendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v57.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleSprite.DOFade(spriteRenderer, 0f, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			spriteRenderer.enabled = false;
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe override void HideNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0060: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v44 @ rdx_v10 (Il2CppClass<GameScripts.Common.SpriteRendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v52.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
		Color color = default;
		spriteRenderer.color = (Color)(&color);
		spriteRenderer.enabled = false;
	}

	public virtual void SetInitialColor(Color color)
	{
		//IL_000f: Expected VT, but got F4
		initialColor = (Color)color.r;
	}

	public void SetSprite(Sprite sprite)
	{
		spriteRenderer.sprite = sprite;
	}

	public SpriteRendererFader()
	{
		defaultDuration = 0.2f;
		((MonoBehaviour)this)._002Ector();
	}

	private void _003CHide_003Eb__9_0()
	{
		spriteRenderer.enabled = false;
	}
}
