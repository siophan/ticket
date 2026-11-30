using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.AttractAttentionAnimations;

public class AttractAnimationRotation : AttractAnimation
{
	private float initialDelay;

	private Vector3 rotationAmount;

	private int loopsCount = -1;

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
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected VT, but got Unknown
		//IL_003a: Expected I, but got Obj
		//IL_0030: Expected VT, but got F4
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Ref, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected VT, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected VT, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected Ref, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected VT, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected VT, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected Ref, but got Unknown
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Expected VT, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected VT, but got Unknown
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected Obj, but got Unknown
		if (!base.IsPlaying__BackingField)
		{
			Transform transform = base.transform;
			initialLocalRotation = (Quaternion)transform.localRotation.x;
		}
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v86 @ rdx_v27 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationRotation>)+170] (should have been resolved before IL gen)");
		}
		base.IsPlaying__BackingField = true;
		Transform transform2 = base.transform;
		object obj = default;
		Quaternion localRotation = (Quaternion)(obj - 48);
		_ = initialLocalRotation;
		transform2.localRotation = localRotation;
		float num2 = duration * 0.5f;
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendInterval(s2, initialDelay);
		Transform target = base.transform;
		Vector3 vector = Quaternion.Internal_ToEulerRad(ref *(Quaternion*)(this + 84));
		Vector3 euler = (Vector3)(obj - 64);
		float num4 = vector.z * 57.29578f;
		_ = vector.x;
		Vector3 vector2 = Quaternion.Internal_MakePositive(euler);
		Vector3 endValue = (Vector3)(obj - 64);
		_ = rotationAmount;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.AttractAttentionAnimations.AttractAnimationRotation)+4C]");
		object obj2 = 0 + vector2.z;
		_ = vector2.x;
		TweenerCore<Quaternion, Vector3, QuaternionOptions> t = ShortcutExtensions.DOLocalRotate(target, endValue, num2);
		Sequence s3 = TweenSettingsExtensions.Append(s, t);
		Sequence sequence2 = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s5 = default;
		Sequence s4 = TweenSettingsExtensions.AppendInterval(s5, delay);
		Transform target2 = base.transform;
		Vector3 vector3 = Quaternion.Internal_ToEulerRad(ref *(Quaternion*)(this + 84));
		Vector3 euler2 = (Vector3)(obj - 64);
		float num5 = vector3.z * 57.29578f;
		_ = vector3.x;
		Vector3 vector4 = Quaternion.Internal_MakePositive(euler2);
		Vector3 endValue2 = (Vector3)(obj - 64);
		float num6 = vector4.z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.AttractAttentionAnimations.AttractAnimationRotation)+4C]");
		float num7 = num6 - 0f;
		_ = vector4.x;
		_ = rotationAmount;
		TweenerCore<Quaternion, Vector3, QuaternionOptions> t2 = ShortcutExtensions.DOLocalRotate(target2, endValue2, num2);
		Sequence s6 = TweenSettingsExtensions.Append(s4, t2);
		Transform target3 = base.transform;
		Vector3 vector5 = Quaternion.Internal_ToEulerRad(ref *(Quaternion*)(this + 84));
		float num8 = vector5.z * 57.29578f;
		_ = vector5.x;
		Vector3 euler3 = (Vector3)(obj - 64);
		Vector3 vector6 = Quaternion.Internal_MakePositive(euler3);
		Vector3 endValue3 = (Vector3)(obj - 64);
		_ = rotationAmount;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.AttractAttentionAnimations.AttractAnimationRotation)+4C]");
		object obj3 = 0 + vector6.z;
		_ = vector6.x;
		TweenerCore<Quaternion, Vector3, QuaternionOptions> t3 = ShortcutExtensions.DOLocalRotate(target3, endValue3, num2);
		Sequence t4 = TweenSettingsExtensions.Append(s6, t3);
		Sequence sequence3 = TweenSettingsExtensions.Append(s3, t4);
	}

	public unsafe override void StopAnimation()
	{
		//IL_000a: Expected I, but got Obj
		//IL_0065: Expected VT, but got Ref
		if (!base.isInitialized)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v7 (Il2CppClass<GameScripts.AttractAttentionAnimations.AttractAnimationRotation>)+170] (should have been resolved before IL gen)");
		}
		float num2 = duration * 0.5f;
		base.IsPlaying__BackingField = false;
		int num3 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Transform target = transform;
		object obj = default;
		TweenerCore<Quaternion, Quaternion, NoOptions> t = ShortcutExtensions.DOLocalRotateQuaternion(target, (Quaternion)(&obj), num2);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
	}

	public AttractAnimationRotation()
	{
		//IL_000f: Expected I4, but got I8
		Vector3 vector = default;
		rotationAmount = vector;
		_ = 30f;
		duration = 1f;
		autoPlay = true;
		((MonoBehaviour)this)._002Ector();
	}
}
