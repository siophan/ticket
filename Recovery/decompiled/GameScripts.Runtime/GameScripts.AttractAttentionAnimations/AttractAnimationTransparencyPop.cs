using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.AttractAttentionAnimations;

public class AttractAnimationTransparencyPop : AttractAnimation
{
	private MaskableGraphic image;

	protected override void OnInitialize()
	{
		//IL_003e: Expected I, but got Obj
		//IL_0060: Expected I, but got Obj
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		MaskableGraphic maskableGraphic = image;
		nint num = (nint)maskableGraphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v49 @ r8_v2 (Il2CppClass<UnityEngine.UI.MaskableGraphic>)+290] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
		nint num2 = (nint)maskableGraphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v132 @ r8_v4 (Il2CppClass<UnityEngine.UI.MaskableGraphic>)+2A0] (should have been resolved before IL gen)");
		GameObject gameObject = image.gameObject;
		gameObject.SetActive(value: false);
	}

	public override void StartAnimation()
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v12 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationTransparencyPop>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		GameObject gameObject = image.gameObject;
		gameObject.SetActive(value: true);
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		float num3 = duration * 0.2f;
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOFade(image, 1f, num3);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		float num4 = duration * 0.8f;
		TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleUI.DOFade(image, 0f, num4);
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
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rdx_v6 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationTransparencyPop>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = false;
		int num2 = DOTween.Kill(tweenId);
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOFade(image, 0f, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenCallback tweenCallback = HideNow;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	private void HideNow()
	{
		//IL_000d: Expected I, but got Obj
		//IL_002f: Expected I, but got Obj
		MaskableGraphic maskableGraphic = image;
		nint num = (nint)maskableGraphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v41 @ r8_v2 (Il2CppClass<UnityEngine.UI.MaskableGraphic>)+290] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058D3F0");
		nint num2 = (nint)maskableGraphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v124 @ r8_v4 (Il2CppClass<UnityEngine.UI.MaskableGraphic>)+2A0] (should have been resolved before IL gen)");
		GameObject gameObject = image.gameObject;
		gameObject.SetActive(value: false);
	}

	public AttractAnimationTransparencyPop()
	{
		duration = 1f;
		autoPlay = true;
		((MonoBehaviour)this)._002Ector();
	}
}
