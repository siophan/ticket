using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Common;
using UnityEngine;

namespace GameScripts.UI.Common;

public class CanvasGroupFader : ShowerHider
{
	private CanvasGroup canvasGroup;

	private Vector3 initialScale;

	protected override void Initialize()
	{
		//IL_002b: Expected VT, but got F4
		Transform transform = base.transform;
		Vector3 localScale = transform.localScale;
		initialScale = (Vector3)localScale.x;
		_ = localScale.z;
		base.Initialize();
	}

	public unsafe override void Show(float duration)
	{
		//IL_001d: Expected I, but got Obj
		//IL_002d: Expected Obj, but got I
		//IL_003f: Expected VT, but got Ref
		//IL_00c4: Expected VT, but got Ref
		//IL_013c: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180602EB0");
		object obj2 = default;
		if (showAlwaysFromInitialValue)
		{
			Transform transform = base.transform;
			nint num = (nint)typeof(Vector3);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rcx_v22 (Il2CppClass<UnityEngine.Vector3>)+98]");
			object obj = 0;
			transform.localScale = (Vector3)(&obj2);
			obj2 = obj;
		}
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		int num2 = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, (Vector3)(&obj2), duration);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		float duration2 = duration * 0.8f;
		TweenerCore<float, float, FloatOptions> t2 = DOTweenModuleUI.DOFade(canvasGroup, 1f, duration2);
		Sequence s3 = TweenSettingsExtensions.Join(s, t2);
		Transform target2 = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t3 = ShortcutExtensions.DOScale(target2, (Vector3)(&obj2), duration);
		Sequence sequence2 = TweenSettingsExtensions.Append(s3, t3);
	}

	public unsafe override void ShowNow()
	{
		//IL_0052: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180602EB0");
		int num = DOTween.Kill(tweenId);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
		canvasGroup.alpha = 1f;
	}

	public override void Hide(float duration)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180602D90");
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		Transform target = transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, 0f, duration);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		float duration2 = duration * 0.8f;
		TweenerCore<float, float, FloatOptions> t2 = DOTweenModuleUI.DOFade(canvasGroup, 0f, duration2);
		Sequence sequence2 = TweenSettingsExtensions.Join(s, t2);
		TweenCallback tweenCallback = () =>
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	public unsafe override void HideNow()
	{
		//IL_0052: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180602D90");
		int num = DOTween.Kill(tweenId);
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
		canvasGroup.alpha = 0f;
	}

	private void _003CHide_003Eb__5_0()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}
}
