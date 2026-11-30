using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations;

public class AttractAnimationPopup : AttractAnimation
{
	private float scaleMultiplier = 1.1f;

	private int loopsCount = -1;

	private Vector3 initialScale;

	protected override void OnInitialize()
	{
		//IL_005c: Expected VT, but got F4
		base.isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		Transform transform = base.transform;
		Vector3 localScale = transform.localScale;
		initialScale = (Vector3)localScale.x;
		_ = localScale.z;
	}

	public unsafe override void StartAnimation()
	{
		//IL_0027: Expected VT, but got Ref
		//IL_000a: Expected I, but got Obj
		//IL_00ac: Expected VT, but got Ref
		//IL_00e1: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v41 @ rdx_v14 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPopup>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		Transform transform = base.transform;
		Vector3 vector = default;
		transform.localScale = (Vector3)(&vector);
		float num2 = duration * 0.5f;
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, delay);
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, (Vector3)(&vector), num2);
		Sequence s3 = TweenSettingsExtensions.Append(s, t);
		Transform target2 = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOScale(target2, (Vector3)(&vector), num2);
		Sequence sequence2 = TweenSettingsExtensions.Append(s3, t2);
	}

	public unsafe void StartAnimation(float scaleMultiplier)
	{
		//IL_0027: Expected VT, but got Ref
		//IL_000a: Expected I, but got Obj
		//IL_00ac: Expected VT, but got Ref
		//IL_00e1: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v41 @ rdx_v14 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPopup>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		Transform transform = base.transform;
		Vector3 vector = default;
		transform.localScale = (Vector3)(&vector);
		float num2 = duration * 0.5f;
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, delay);
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, (Vector3)(&vector), num2);
		Sequence s3 = TweenSettingsExtensions.Append(s, t);
		Transform target2 = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOScale(target2, (Vector3)(&vector), num2);
		Sequence sequence2 = TweenSettingsExtensions.Append(s3, t2);
	}

	public unsafe override void StopAnimation()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0065: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v7 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPopup>)+170] (should have been resolved before IL gen)");
		}
		float num2 = duration * 0.5f;
		base.IsPlaying__BackingField = false;
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Transform target = transform;
		object obj = default;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, (Vector3)(&obj), num2);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
	}

	public AttractAnimationPopup()
	{
		//IL_001a: Expected I4, but got I8
		duration = 1f;
		autoPlay = true;
		((MonoBehaviour)this)._002Ector();
	}
}
