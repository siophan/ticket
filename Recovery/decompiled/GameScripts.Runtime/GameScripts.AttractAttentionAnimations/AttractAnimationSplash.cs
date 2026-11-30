using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.AttractAttentionAnimations;

public class AttractAnimationSplash : AttractAnimation
{
	private MaskableGraphic image;

	private float finalScale = 2.5f;

	private float stopDuration = 0.1f;

	private Vector3 initialScale;

	private Color initialColor;

	protected override void OnInitialize()
	{
		//IL_0066: Expected VT, but got F4
		//IL_007d: Expected I, but got Obj
		//IL_0091: Expected VT, but got Obj
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		Transform transform = base.transform;
		Vector3 localScale = transform.localScale;
		MaskableGraphic maskableGraphic = image;
		initialScale = (Vector3)localScale.x;
		_ = localScale.z;
		nint num = (nint)maskableGraphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v66 @ r8_v3 (Il2CppClass<UnityEngine.UI.MaskableGraphic>)+290] (should have been resolved before IL gen)");
		object obj = default;
		initialColor = (Color)obj;
	}

	public unsafe override void StartAnimation()
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v13 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationSplash>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		TweenCallback callback = () =>
		{
			//IL_001d: Expected VT, but got Ref
			//IL_0034: Expected I, but got Obj
			Transform transform = base.transform;
			Vector3 vector = default;
			transform.localScale = (Vector3)(&vector);
			MaskableGraphic maskableGraphic = image;
			nint num3 = (nint)maskableGraphic;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v61 @ r8_v3 (Il2CppClass<UnityEngine.UI.MaskableGraphic>)+2A0] (should have been resolved before IL gen)");
		};
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendCallback(s2, callback);
		Sequence s3 = TweenSettingsExtensions.AppendInterval(s, delay);
		Transform target = transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, finalScale, duration);
		Sequence s4 = TweenSettingsExtensions.Append(s3, t);
		TweenerCore<Color, Color, ColorOptions> t2 = DOTweenModuleUI.DOFade(image, 0f, duration);
		Sequence sequence2 = TweenSettingsExtensions.Join(s4, t2);
	}

	public override void StopAnimation()
	{
		//IL_000a: Expected I, but got Obj
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v46 @ rdx_v7 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationSplash>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = false;
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		TweenerCore<Color, Color, ColorOptions> t = DOTweenModuleUI.DOFade(image, 0f, stopDuration);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = () =>
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public AttractAnimationSplash()
	{
		duration = 1f;
		autoPlay = true;
		((MonoBehaviour)this)._002Ector();
	}

	private unsafe void _003CStartAnimation_003Eb__6_0()
	{
		//IL_001d: Expected VT, but got Ref
		//IL_0034: Expected I, but got Obj
		Transform transform = base.transform;
		Vector3 vector = default;
		transform.localScale = (Vector3)(&vector);
		MaskableGraphic maskableGraphic = image;
		nint num = (nint)maskableGraphic;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v61 @ r8_v3 (Il2CppClass<UnityEngine.UI.MaskableGraphic>)+2A0] (should have been resolved before IL gen)");
	}

	private void _003CStopAnimation_003Eb__7_0()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}
}
