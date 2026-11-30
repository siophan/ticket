using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.Common;

public class RendererFader : ShowerHider
{
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public RendererFader _003C_003E4__this;

		public Action onComplete;

		internal void _003CHide_003Eb__0()
		{
			RendererFader rendererFader = _003C_003E4__this;
			rendererFader.renderer.enabled = false;
			Action action = onComplete;
			if (onComplete != null)
			{
				IntPtr invoke_impl = ((Delegate)action).invoke_impl;
				IntPtr method = ((Delegate)action).method;
				IntPtr method_code = ((Delegate)action).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v77 @ rax_v4 (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public RendererFader _003C_003E4__this;

		public Action onComplete;

		internal void _003CShow_003Eb__0()
		{
			RendererFader rendererFader = _003C_003E4__this;
			rendererFader.renderer.SetMaterial(rendererFader.initialMaterial);
			Action action = onComplete;
			if (onComplete != null)
			{
				IntPtr invoke_impl = ((Delegate)action).invoke_impl;
				IntPtr method = ((Delegate)action).method;
				IntPtr method_code = ((Delegate)action).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v58 @ rax_v3 (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	protected Renderer renderer;

	private Material initialMaterial;

	public Renderer Renderer => renderer;

	protected override void Initialize()
	{
		//IL_00ae: Expected I, but got Obj
		if (!renderer)
		{
			Renderer component = GetComponent<Renderer>();
			renderer = component;
		}
		Material sharedMaterial = renderer.GetSharedMaterial();
		initialMaterial = sharedMaterial;
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		if (hideOnAwake)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v127 @ rdx_v9 (Il2CppClass<GameScripts.Common.RendererFader>)+1D0] (should have been resolved before IL gen)");
		}
	}

	public override void Show(float duration)
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v45 @ rdx_v16 (Il2CppClass<GameScripts.Common.RendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v53.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		if (showAlwaysFromInitialValue)
		{
			renderer.SetMaterial(initialMaterial);
		}
		renderer.enabled = true;
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Material material = renderer.GetMaterial();
		TweenerCore<Color, Color, ColorOptions> t = ShortcutExtensions.DOFade(material, initialMaterial.color.a, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = ResetMaterial;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe void Show(Color color, float duration, Action onComplete = null)
	{
		//IL_0048: Expected I, but got Obj
		//IL_00e2: Expected VT, but got Ref
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = onComplete;
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v174 @ rdx_v18 (Il2CppClass<GameScripts.Common.RendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v183.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		if (showAlwaysFromInitialValue)
		{
			renderer.SetMaterial(initialMaterial);
		}
		renderer.enabled = true;
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Material material = renderer.GetMaterial();
		object obj = default;
		TweenerCore<Color, Color, ColorOptions> t = ShortcutExtensions.DOColor(material, (Color)(&obj), duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			RendererFader rendererFader = CS_0024_003C_003E8__locals5._003C_003E4__this;
			rendererFader.renderer.SetMaterial(rendererFader.initialMaterial);
			Action onComplete2 = CS_0024_003C_003E8__locals5.onComplete;
			if (CS_0024_003C_003E8__locals5.onComplete != null)
			{
				IntPtr invoke_impl = ((Delegate)onComplete2).invoke_impl;
				IntPtr method = ((Delegate)onComplete2).method;
				IntPtr method_code = ((Delegate)onComplete2).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v58 @ rax_v3 (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe void Show(Color color)
	{
		//IL_0011: Expected VT, but got Ref
		object obj = default;
		Show((Color)(&obj), defaultDuration);
	}

	public unsafe void Show(Color color, Action onComplete)
	{
		//IL_0014: Expected VT, but got Ref
		object obj = default;
		Show((Color)(&obj), defaultDuration, onComplete);
	}

	public unsafe void Show(Action onComplete)
	{
		//IL_0023: Expected VT, but got Ref
		Color color = initialMaterial.color;
		object obj = default;
		Show((Color)(&obj), defaultDuration, onComplete);
	}

	public unsafe override void ShowNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0076: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v11 (Il2CppClass<GameScripts.Common.RendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Material material = renderer.GetMaterial();
		Color color = initialMaterial.color;
		object obj = default;
		material.color = (Color)(&obj);
		renderer.enabled = true;
	}

	public override void Hide(float duration)
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v47 @ rdx_v11 (Il2CppClass<GameScripts.Common.RendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v55.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Material material = renderer.GetMaterial();
		TweenerCore<Color, Color, ColorOptions> t = ShortcutExtensions.DOFade(material, 0f, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			renderer.enabled = false;
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public void Hide(float duration, Action onComplete = null)
	{
		//IL_0048: Expected I, but got Obj
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = onComplete;
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rdx_v14 (Il2CppClass<GameScripts.Common.RendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v148.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Material material = renderer.GetMaterial();
		TweenerCore<Color, Color, ColorOptions> t = ShortcutExtensions.DOFade(material, 0f, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			RendererFader rendererFader = CS_0024_003C_003E8__locals5._003C_003E4__this;
			rendererFader.renderer.enabled = false;
			Action onComplete2 = CS_0024_003C_003E8__locals5.onComplete;
			if (CS_0024_003C_003E8__locals5.onComplete != null)
			{
				IntPtr invoke_impl = ((Delegate)onComplete2).invoke_impl;
				IntPtr method = ((Delegate)onComplete2).method;
				IntPtr method_code = ((Delegate)onComplete2).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v77 @ rax_v4 (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public void Hide(Action onComplete)
	{
		//IL_0048: Expected I, but got Obj
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = onComplete;
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rdx_v14 (Il2CppClass<GameScripts.Common.RendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v148.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Material material = renderer.GetMaterial();
		TweenerCore<Color, Color, ColorOptions> t = ShortcutExtensions.DOFade(material, 0f, defaultDuration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			RendererFader rendererFader = CS_0024_003C_003E8__locals5._003C_003E4__this;
			rendererFader.renderer.enabled = false;
			Action onComplete2 = CS_0024_003C_003E8__locals5.onComplete;
			if (CS_0024_003C_003E8__locals5.onComplete != null)
			{
				IntPtr invoke_impl = ((Delegate)onComplete2).invoke_impl;
				IntPtr method = ((Delegate)onComplete2).method;
				IntPtr method_code = ((Delegate)onComplete2).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v77 @ rax_v4 (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe override void HideNow()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0086: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v12 (Il2CppClass<GameScripts.Common.RendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v50.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		Material material = renderer.GetMaterial();
		Color color = initialMaterial.color;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
		float num3 = default;
		material.color = (Color)(&num3);
		renderer.enabled = false;
	}

	private void ResetMaterial()
	{
		renderer.SetMaterial(initialMaterial);
	}

	public unsafe void SetColor(Color color)
	{
		//IL_000f: Expected VT, but got Ref
		object obj = default;
		initialMaterial.color = (Color)(&obj);
	}

	public unsafe void SetColor(string id, Color color)
	{
		//IL_0013: Expected VT, but got Ref
		object obj = default;
		initialMaterial.SetColor(id, (Color)(&obj));
	}

	public unsafe void SetColor(int id, Color color)
	{
		//IL_0013: Expected VT, but got Ref
		object obj = default;
		initialMaterial.SetColor(id, (Color)(&obj));
	}

	public void SetInitialMaterial(Material material)
	{
		initialMaterial = material;
	}

	public RendererFader()
	{
		defaultDuration = 0.2f;
		((MonoBehaviour)this)._002Ector();
	}

	private void _003CHide_003Eb__11_0()
	{
		renderer.enabled = false;
	}
}
