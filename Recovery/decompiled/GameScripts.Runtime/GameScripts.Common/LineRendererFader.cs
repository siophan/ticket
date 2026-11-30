using System;
using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.Common;

public class LineRendererFader : ShowerHider
{
	protected LineRenderer lineRenderer;

	private GradientColorKey[] colorKeys;

	private GradientAlphaKey[] initialAlphaKeys;

	private GradientAlphaKey[] alphaKeys;

	private readonly Gradient gradient;

	private float alpha;

	public LineRenderer LineRenderer => lineRenderer;

	protected override void Initialize()
	{
		//IL_0014: Expected I, but got Obj
		//IL_0078: Expected I, but got Obj
		Gradient colorGradient = lineRenderer.colorGradient;
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v25 @ r8_v1 (Il2CppClass<GameScripts.Common.LineRendererFader>)+1E0] (should have been resolved before IL gen)");
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		if (hideOnAwake)
		{
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v73 @ rdx_v7 (Il2CppClass<GameScripts.Common.LineRendererFader>)+1D0] (should have been resolved before IL gen)");
		}
	}

	public void Show(float targetAlpha, float duration)
	{
		if (showAlwaysFromInitialValue)
		{
			ApplyAlpha(0f);
		}
		lineRenderer.enabled = true;
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Tween t = FadeAlpha(targetAlpha, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
	}

	public override void Show(float duration)
	{
		//IL_0027: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v19 @ rdx_v9 (Il2CppClass<GameScripts.Common.LineRendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v32.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		if (showAlwaysFromInitialValue)
		{
			ApplyAlpha(0f);
		}
		lineRenderer.enabled = true;
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Tween t = FadeAlpha(1f, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
	}

	public override void ShowNow()
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v7 (Il2CppClass<GameScripts.Common.LineRendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onShown = base.OnShown;
		base.IsShown__BackingField = true;
		if (base.OnShown != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		ApplyAlpha(1f);
		lineRenderer.enabled = true;
	}

	public override void Hide(float duration)
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v49 @ rdx_v9 (Il2CppClass<GameScripts.Common.LineRendererFader>)+190] (should have been resolved before IL gen)");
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
		Tween t = FadeAlpha(0f, duration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			lineRenderer.enabled = false;
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public override void HideNow()
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v7 (Il2CppClass<GameScripts.Common.LineRendererFader>)+190] (should have been resolved before IL gen)");
		}
		Action onHidden = base.OnHidden;
		base.IsShown__BackingField = false;
		if (base.OnHidden != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v48.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		int num2 = DOTween.Kill(tweenId);
		ApplyAlpha(0f);
		lineRenderer.enabled = false;
	}

	public virtual void SetInitialGradient(Gradient initialGradient)
	{
		GradientColorKey[] array = initialGradient.colorKeys;
		colorKeys = array;
		GradientAlphaKey[] array2 = initialGradient.alphaKeys;
		initialAlphaKeys = array2;
		GradientAlphaKey[] array3 = initialAlphaKeys;
		GradientAlphaKey[] array4 = new GradientAlphaKey[array3.Length];
		alphaKeys = array4;
	}

	private Tween FadeAlpha(float targetAlpha, float duration)
	{
		TweenCallback<float> onVirtualUpdate = ApplyAlpha;
		return DOVirtual.Float(alpha, targetAlpha, duration, onVirtualUpdate);
	}

	private void ApplyAlpha(float value)
	{
		//IL_0022: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00b7: Expected Obj, but got I4
		alpha = value;
		GradientAlphaKey[] array = initialAlphaKeys;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			GradientAlphaKey[] array2 = initialAlphaKeys;
			GradientAlphaKey[] array3 = alphaKeys;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v143 @ rax_v11 (UnityEngine.GradientAlphaKey[])+v67 @ rbp_v5]");
			float num = 0f * value;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1812E67B0");
			obj3++;
			_ = 0;
			obj += 8;
			array = initialAlphaKeys;
			object obj4 = 0;
			obj2 = obj3;
		}
		gradient.SetKeys(colorKeys, alphaKeys);
		lineRenderer.colorGradient = gradient;
	}

	public LineRendererFader()
	{
		Gradient gradient = new Gradient();
		this.gradient = gradient;
		alpha = 1f;
		defaultDuration = 0.2f;
		((MonoBehaviour)this)._002Ector();
	}

	private void _003CHide_003Eb__12_0()
	{
		lineRenderer.enabled = false;
	}
}
