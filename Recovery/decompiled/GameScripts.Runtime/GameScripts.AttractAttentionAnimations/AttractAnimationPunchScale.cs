using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations;

public class AttractAnimationPunchScale : AttractAnimation
{
	private float strength = 0.15f;

	private int vibrato = 10;

	private float elasticity = 0.6f;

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

	private void TrySaveInitialScale()
	{
		//IL_004d: Expected VT, but got F4
		if (!base.IsPlaying__BackingField)
		{
			Transform transform = base.transform;
			Vector3 localScale = transform.localScale;
			initialScale = (Vector3)localScale.x;
			_ = localScale.z;
		}
	}

	public unsafe override void StartAnimation()
	{
		//IL_0061: Expected VT, but got Ref
		//IL_0044: Expected I, but got Obj
		//IL_0030: Expected VT, but got F4
		//IL_00e0: Expected VT, but got Ref
		if (!base.IsPlaying__BackingField)
		{
			Transform transform = base.transform;
			Vector3 localScale = transform.localScale;
			initialScale = (Vector3)localScale.x;
			_ = localScale.z;
		}
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v86 @ rdx_v13 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPunchScale>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		Transform transform2 = base.transform;
		Vector3 vector = default;
		transform2.localScale = (Vector3)(&vector);
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, delay);
		Transform target = base.transform;
		float num3 = default;
		Tweener t = ShortcutExtensions.DOPunchScale(target, (Vector3)(&vector), duration, vibrato, num3);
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
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v6 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPunchScale>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = false;
		int num2 = DOTween.Kill(tweenId);
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
	}

	private unsafe void CompleteAnimation()
	{
		//IL_001c: Expected VT, but got Ref
		//IL_0043: Expected I, but got Obj
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v5 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationPunchScale>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = false;
	}

	private unsafe void RestoreInitialScale()
	{
		//IL_001c: Expected VT, but got Ref
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
	}

	public AttractAnimationPunchScale()
	{
		duration = 1f;
		autoPlay = true;
		((MonoBehaviour)this)._002Ector();
	}
}
