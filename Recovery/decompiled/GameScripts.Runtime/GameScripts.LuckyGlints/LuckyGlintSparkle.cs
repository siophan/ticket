using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.LuckyGlints;

public class LuckyGlintSparkle : MonoBehaviour, IInjectable
{
	private ParticleSystem twinkles;

	private AnimationCurve fillBlink;

	private float highlightFadeInDuration;

	private Transform card;

	private GameObject highlightedCard;

	private Tween highlightFade;

	private IAudioService audioService;

	private ICameraService cameraService;

	private bool IsVisible__BackingField;

	public bool IsVisible
	{
		get
		{
			return IsVisible__BackingField;
		}
		private set
		{
			IsVisible__BackingField = value;
		}
	}

	private CameraOutline Highlight
	{
		get
		{
			//IL_0039: Expected Obj, but got I
			if (cameraService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+40]");
					return (CameraOutline)0;
				}
			}
			return (CameraOutline)(object)new NullReferenceException();
		}
	}

	private float Beat
	{
		get
		{
			if ((object)twinkles != null)
			{
				float time = twinkles.time;
				if ((object)twinkles != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
					ParticleSystem.MainModule mainModule = default;
					float duration = mainModule.duration;
					return time / duration;
				}
			}
			throw new NullReferenceException();
		}
	}

	private void Construct(IAudioService audioService, ICameraService cameraService)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
	}

	private void LateUpdate()
	{
		if (IsVisible__BackingField && (bool)card)
		{
			FollowCard();
			BlinkFill();
		}
	}

	private void OnDisable()
	{
		HideHighlight();
	}

	public void Show(Transform cardToFollow)
	{
		//IL_0088: Expected I, but got Obj
		//IL_00c0: Expected Obj, but got I
		//IL_00c9: Expected Obj, but got I4
		//IL_0144: Expected I, but got Obj
		//IL_01fd: Expected Obj, but got I
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected Obj, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_017c: Expected Obj, but got I
		//IL_0185: Expected Obj, but got I4
		//IL_024e: Expected Obj, but got I
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected Obj, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		if (IsVisible__BackingField && !(card != cardToFollow))
		{
			return;
		}
		HideHighlight();
		card = cardToFollow;
		IsVisible__BackingField = true;
		FollowCard();
		twinkles.Play(withChildren: true);
		ShowHighlight();
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0100;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ r8_v15+v299 @ rax_v32*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v281 @ r10_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0100;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ r8_v15+8+v357 @ rcx_v24*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_010f;
		IL_01bc:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_01cb;
		IL_01cb:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v448 @ rax_v15] (should have been resolved before IL gen)");
		return;
		IL_0100:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_010f;
		IL_010f:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v354 @ rax_v11] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Vector3 position = card.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01bc;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v392 @ r8_v12+v395 @ rax_v21*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ r9_v5 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_01bc;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v392 @ r8_v12+8+v451 @ rcx_v19*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_01cb;
	}

	public void Hide()
	{
		HideHighlight();
		card = null;
		IsVisible__BackingField = false;
		twinkles.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
	}

	private unsafe void FollowCard()
	{
		//IL_0048: Expected VT, but got Ref
		//IL_0048: Expected VT, but got Ref
		Transform transform = base.transform;
		Vector3 position = card.position;
		Quaternion rotation = card.rotation;
		object obj = default;
		object obj2 = default;
		transform.SetPositionAndRotation((Vector3)(&obj), (Quaternion)(&obj2));
	}

	private void BlinkFill()
	{
		//IL_0024: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v6+40]");
		object obj = 0;
		float time = twinkles.time;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1806A94B0");
		ParticleSystem.MainModule mainModule = default;
		float duration = mainModule.duration;
		float time2 = time / duration;
		float num = fillBlink.Evaluate(time2);
	}

	private void ShowHighlight()
	{
		//IL_004f: Expected Obj, but got I
		//IL_0073: Expected Obj, but got I
		GameObject gameObject = card.gameObject;
		highlightedCard = gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v7+40]");
		((CameraOutline)0).Show(highlightedCard, this);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v10+40]");
		object obj = 0;
		_ = 0;
		BlinkFill();
		DOGetter<float> getter = () =>
		{
			//IL_0024: Expected Obj, but got I
			//IL_0036: Expected F4, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+40]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5+58]");
			return 0f;
		};
		DOSetter<float> setter = (float opacity) =>
		{
			//IL_0024: Expected Obj, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+40]");
			object obj2 = 0;
		};
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, 1f, highlightFadeInDuration);
		highlightFade = tweenerCore;
	}

	private void HideHighlight()
	{
		//IL_0086: Expected Obj, but got I
		if (highlightFade != null)
		{
			TweenExtensions.Kill(highlightFade);
		}
		highlightFade = null;
		if ((object)highlightedCard != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ rax_v6+40]");
			((CameraOutline)0).Hide(highlightedCard, this);
			highlightedCard = null;
		}
	}

	public LuckyGlintSparkle()
	{
		Keyframe[] keys = new Keyframe[3];
		Keyframe keyframe = new Keyframe(0f, 1f);
		_ = 0;
		_ = 0;
		_ = 0;
		Keyframe keyframe2 = new Keyframe(0.5f, 0f);
		_ = 0;
		_ = 0;
		_ = 0;
		Keyframe keyframe3 = new Keyframe(1f, 1f);
		_ = 0;
		_ = 0;
		_ = 0;
		fillBlink = new AnimationCurve(keys);
		highlightFadeInDuration = 0.35f;
		base._002Ector();
	}

	private float _003CShowHighlight_003Eb__23_0()
	{
		//IL_0024: Expected Obj, but got I
		//IL_0036: Expected F4, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+40]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5+58]");
		return 0f;
	}

	private void _003CShowHighlight_003Eb__23_1(float opacity)
	{
		//IL_0024: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+40]");
		object obj = 0;
	}
}
