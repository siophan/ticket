using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations;

public class AttractAnimationCanvasGroupFadePop : AttractAnimation
{
	private CanvasGroup canvasGroup;

	protected override void OnInitialize()
	{
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		int num = DOTween.Kill(tweenId);
		canvasGroup.alpha = 0f;
		GameObject gameObject = canvasGroup.gameObject;
		gameObject.SetActive(value: false);
	}

	public override void StartAnimation()
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v12 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationCanvasGroupFadePop>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		GameObject gameObject = canvasGroup.gameObject;
		gameObject.SetActive(value: true);
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		float num3 = duration * 0.2f;
		TweenerCore<float, float, FloatOptions> t = DOTweenModuleUI.DOFade(canvasGroup, 1f, num3);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		float num4 = duration * 0.8f;
		TweenerCore<float, float, FloatOptions> t2 = DOTweenModuleUI.DOFade(canvasGroup, 0f, num4);
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t2);
		TweenCallback tweenCallback = HideNow;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public override void StopAnimation()
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rdx_v6 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationCanvasGroupFadePop>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = false;
		int num2 = DOTween.Kill(tweenId);
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(canvasGroup, 0f, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenCallback tweenCallback = HideNow;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public void HideNow()
	{
		int num = DOTween.Kill(tweenId);
		canvasGroup.alpha = 0f;
		GameObject gameObject = canvasGroup.gameObject;
		gameObject.SetActive(value: false);
	}

	public AttractAnimationCanvasGroupFadePop()
	{
		duration = 1f;
		autoPlay = true;
		((MonoBehaviour)this)._002Ector();
	}
}
