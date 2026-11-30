using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations;

public class AttractAnimationMove : AttractAnimation
{
	private Vector3 moveAmount;

	private Vector3 initialLocalPosition;

	private void TrySaveInitialRotation()
	{
		//IL_004d: Expected VT, but got F4
		if (!base.IsPlaying__BackingField)
		{
			Transform transform = base.transform;
			Vector3 localPosition = transform.localPosition;
			initialLocalPosition = (Vector3)localPosition.x;
			_ = localPosition.z;
		}
	}

	public unsafe override void StartAnimation()
	{
		//IL_0061: Expected VT, but got Ref
		//IL_0044: Expected I, but got Obj
		//IL_0030: Expected VT, but got F4
		//IL_0107: Expected VT, but got Ref
		//IL_0193: Expected VT, but got Ref
		//IL_01ee: Expected VT, but got Ref
		if (!base.IsPlaying__BackingField)
		{
			Transform transform = base.transform;
			Vector3 localPosition = transform.localPosition;
			initialLocalPosition = (Vector3)localPosition.x;
			_ = localPosition.z;
		}
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v90 @ rdx_v27 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationMove>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		Transform transform2 = base.transform;
		Vector3 vector = default;
		transform2.localPosition = (Vector3)(&vector);
		float num2 = duration * 0.5f;
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, delay);
		Transform target = base.transform;
		Transform transform3 = base.transform;
		Vector3 localPosition2 = transform3.localPosition;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOLocalMove(target, (Vector3)(&vector), num2);
		Sequence s3 = TweenSettingsExtensions.Append(s, t);
		Sequence sequence2 = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Transform target2 = base.transform;
		Transform transform4 = base.transform;
		Vector3 localPosition3 = transform4.localPosition;
		TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOLocalMove(target2, (Vector3)(&vector), num2);
		Sequence s5 = default;
		Sequence s4 = TweenSettingsExtensions.Append(s5, t2);
		Transform target3 = base.transform;
		Transform transform5 = base.transform;
		Vector3 localPosition4 = transform5.localPosition;
		TweenerCore<Vector3, Vector3, VectorOptions> t3 = ShortcutExtensions.DOLocalMove(target3, (Vector3)(&vector), num2);
		Sequence t4 = TweenSettingsExtensions.Append(s4, t3);
		Sequence sequence3 = TweenSettingsExtensions.Append(s3, t4);
	}

	public unsafe override void StopAnimation()
	{
		//IL_000a: Expected I, but got Obj
		//IL_006a: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v7 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationMove>)+170] (should have been resolved before IL gen)");
		}
		float num2 = duration * 0.5f;
		base.IsPlaying__BackingField = false;
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Transform target = transform;
		object obj = default;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOLocalMove(target, (Vector3)(&obj), num2);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
	}

	public AttractAnimationMove()
	{
		duration = 1f;
		Vector3 vector = default;
		moveAmount = vector;
		_ = 30f;
		autoPlay = true;
		((MonoBehaviour)this)._002Ector();
	}
}
