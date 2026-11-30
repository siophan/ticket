using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations;

public class AttractAnimationPunchRotation : AttractAnimation
{
	private Vector3 rotationAmount;

	private Quaternion initialLocalRotation;

	private void TrySaveInitialRotation()
	{
		//IL_004d: Expected VT, but got F4
		if (!base.IsPlaying__BackingField)
		{
			Transform transform = base.transform;
			initialLocalRotation = (Quaternion)transform.localRotation.x;
		}
	}

	public unsafe override void StartAnimation()
	{
		//IL_0057: Expected VT, but got Ref
		//IL_003a: Expected I, but got Obj
		//IL_0030: Expected VT, but got F4
		//IL_00d5: Expected VT, but got Ref
		if (!base.IsPlaying__BackingField)
		{
			Transform transform = base.transform;
			initialLocalRotation = (Quaternion)transform.localRotation.x;
		}
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v86 @ rdx_v13 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPunchRotation>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		Transform transform2 = base.transform;
		Quaternion quaternion = default;
		transform2.localRotation = (Quaternion)(&quaternion);
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, delay);
		Transform target = base.transform;
		float elasticity = default;
		Tweener t = ShortcutExtensions.DOPunchRotation(target, (Vector3)(&quaternion), duration, 10, elasticity);
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback tweenCallback = CompleteAnimation;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe override void StopAnimation()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0049: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v6 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPunchRotation>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = false;
		int num2 = DOTween.Kill(tweenId);
		Transform transform = base.transform;
		object obj = default;
		transform.localRotation = (Quaternion)(&obj);
	}

	private unsafe void CompleteAnimation()
	{
		//IL_001c: Expected VT, but got Ref
		//IL_0043: Expected I, but got Obj
		Transform transform = base.transform;
		object obj = default;
		transform.localRotation = (Quaternion)(&obj);
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v4 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPunchRotation>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = false;
	}

	private unsafe void RestoreInitialRotation()
	{
		//IL_001c: Expected VT, but got Ref
		Transform transform = base.transform;
		object obj = default;
		transform.localRotation = (Quaternion)(&obj);
	}

	public AttractAnimationPunchRotation()
	{
		duration = 1f;
		Vector3 vector = default;
		rotationAmount = vector;
		_ = 30f;
		autoPlay = true;
		((MonoBehaviour)this)._002Ector();
	}
}
