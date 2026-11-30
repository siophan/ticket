using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Cameras;

public class CameraDepthOfField : MonoBehaviour
{
	private float fadeInDuration = 0.35f;

	private float fadeOutDuration = 0.3f;

	private readonly HashSet<object> sources;

	private DepthOfField settings;

	private DepthOfField blur;

	private Tween fade;

	private float blurShare;

	public bool IsVisible
	{
		get
		{
			//IL_00c2: Expected I4, but got Obj
			HashSet<object> hashSet = sources;
			if (sources != null)
			{
				int num = hashSet._count ^ hashSet._count;
				int num2 = hashSet._count & num;
				bool flag = num2 < 0;
				bool flag2 = hashSet._count < 0;
				bool flag3 = hashSet._count == 0;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private unsafe void Awake()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Ref, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Ref, but got Unknown
		Volume component = GetComponent<Volume>();
		bool flag = component.sharedProfile.TryGet<DepthOfField>(out *(DepthOfField*)(this + 48));
		VolumeProfile profile = component.profile;
		bool flag2 = profile.TryGet<DepthOfField>(out *(DepthOfField*)(this + 56));
		DepthOfField depthOfField = blur;
		depthOfField.active = false;
	}

	private void LateUpdate()
	{
		DepthOfField depthOfField = blur;
		if (depthOfField.active)
		{
			ApplyBlur();
		}
	}

	private void OnDestroy()
	{
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
	}

	public void Show(object source)
	{
		if (sources.Add(source))
		{
			HashSet<object> hashSet = sources;
			if (hashSet._count <= 1)
			{
				FadeTo(1f, fadeInDuration);
			}
		}
	}

	public void Hide(object source)
	{
		if (((HashSet<System.__Canon>)(object)sources).Remove((System.__Canon)source))
		{
			HashSet<object> hashSet = sources;
			if (hashSet._count <= 0)
			{
				FadeTo(0f, fadeOutDuration);
			}
		}
	}

	public void HideNow(object source)
	{
		if (!((HashSet<System.__Canon>)(object)sources).Remove((System.__Canon)source))
		{
			return;
		}
		HashSet<object> hashSet = sources;
		if (hashSet._count <= 0)
		{
			if (fade != null)
			{
				TweenExtensions.Kill(fade);
			}
			DepthOfField depthOfField = blur;
			blurShare = 0f;
			depthOfField.active = false;
		}
	}

	private void FadeTo(float targetShare, float duration)
	{
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		DepthOfField depthOfField = blur;
		depthOfField.active = true;
		ApplyBlur();
		TweenCallback<float> onVirtualUpdate = (float share) =>
		{
			blurShare = share;
		};
		Tweener tweener = DOVirtual.Float(blurShare, targetShare, duration, onVirtualUpdate);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		TweenCallback tweenCallback = SwitchOffIfHidden;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		Tween tween = default;
		fade = tween;
	}

	private void SwitchOffIfHidden()
	{
		HashSet<object> hashSet = sources;
		if (hashSet._count <= 0)
		{
			DepthOfField depthOfField = blur;
			blurShare = 0f;
			depthOfField.active = false;
		}
	}

	private void SwitchOff()
	{
		DepthOfField depthOfField = blur;
		blurShare = 0f;
		depthOfField.active = false;
	}

	private void ApplyBlur()
	{
		//IL_006e: Expected I, but got Obj
		//IL_0085: Expected I, but got Obj
		//IL_012d: Expected I, but got Obj
		//IL_0142: Invalid comparison between I4 and F4
		//IL_0151: Expected F4, but got I4
		//IL_00be: Expected I, but got Obj
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected Obj, but got Unknown
		ReadOnlyCollection<VolumeParameter> parameters = settings.parameters;
		ReadOnlyCollection<VolumeParameter> parameters2 = blur.parameters;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int count = parameters.Count;
			if (num >= count)
			{
				break;
			}
			VolumeParameter volumeParameter = parameters2.get_Item(num2);
			VolumeParameter volumeParameter2 = parameters.get_Item(num2);
			nint num3 = (nint)volumeParameter2;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v299 @ rdx_v10 (Il2CppClass<UnityEngine.Rendering.VolumeParameter>)+180] (should have been resolved before IL gen)");
			nint num4 = (nint)volumeParameter;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v317 @ r8_v7 (Il2CppClass<UnityEngine.Rendering.VolumeParameter>)+190] (should have been resolved before IL gen)");
			VolumeParameter volumeParameter3 = parameters2.get_Item(num2);
			VolumeParameter volumeParameter4 = parameters.get_Item(num2);
			nint num5 = (nint)volumeParameter3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v344 @ r8_v11 (Il2CppClass<UnityEngine.Rendering.VolumeParameter>)+1B0] (should have been resolved before IL gen)");
			num2++;
			num = num2;
		}
		DepthOfField depthOfField = blur;
		VolumeParameter<float> focalLength = depthOfField.focalLength;
		DepthOfField depthOfField2 = settings;
		ClampedFloatParameter focalLength2 = depthOfField2.focalLength;
		nint num6 = (nint)focalLength2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v300 @ rdx_v6 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
		bool flag = 0f > blurShare;
		float num7 = 0f;
		if (!flag)
		{
			bool flag2 = blurShare > 1f;
			num7 = 1f;
			if (!flag2)
			{
				num7 = blurShare;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rbx_v4 (UnityEngine.Rendering.VolumeParameter`1<System.Single>)+20]");
		object obj2 = default;
		object obj = obj2 - 0;
		float num8 = (float)obj * num7;
		float num9 = num8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rbx_v4 (UnityEngine.Rendering.VolumeParameter`1<System.Single>)+20]");
		float x = num9 + 0f;
		focalLength.Override(x);
	}

	private void CopySettings()
	{
		//IL_009a: Expected I, but got Obj
		//IL_00b1: Expected I, but got Obj
		//IL_00ea: Expected I, but got Obj
		ReadOnlyCollection<VolumeParameter> parameters = settings.parameters;
		ReadOnlyCollection<VolumeParameter> parameters2 = blur.parameters;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int count = parameters.Count;
			if (num < count)
			{
				VolumeParameter volumeParameter = parameters2.get_Item(num2);
				VolumeParameter volumeParameter2 = parameters.get_Item(num2);
				nint num3 = (nint)volumeParameter2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v224 @ rdx_v8 (Il2CppClass<UnityEngine.Rendering.VolumeParameter>)+180] (should have been resolved before IL gen)");
				nint num4 = (nint)volumeParameter;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v225 @ r8_v6 (Il2CppClass<UnityEngine.Rendering.VolumeParameter>)+190] (should have been resolved before IL gen)");
				VolumeParameter volumeParameter3 = parameters2.get_Item(num2);
				VolumeParameter volumeParameter4 = parameters.get_Item(num2);
				nint num5 = (nint)volumeParameter3;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v234 @ r8_v10 (Il2CppClass<UnityEngine.Rendering.VolumeParameter>)+1B0] (should have been resolved before IL gen)");
				num2++;
				num = num2;
				continue;
			}
			break;
		}
	}

	public CameraDepthOfField()
	{
		HashSet<object> hashSet = (HashSet<object>)(object)new HashSet<System.__Canon>();
		sources = hashSet;
		base._002Ector();
	}

	private void _003CFadeTo_003Eb__15_0(float share)
	{
		blurShare = share;
	}
}
