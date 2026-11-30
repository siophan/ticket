using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.UI.Common;

public class Loader : MonoBehaviour
{
	private RectTransform rectTransform;

	private float cycleDuration = 0.8f;

	public unsafe void Play()
	{
		//IL_0030: Expected VT, but got Ref
		//IL_004a: Expected VT, but got Ref
		int num = DOTween.Kill(rectTransform);
		object obj = default;
		rectTransform.localRotation = (Quaternion)(&obj);
		TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = ShortcutExtensions.DOLocalRotate(rectTransform, (Vector3)(&obj), cycleDuration, RotateMode.FastBeyond360);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
	}

	public void Stop()
	{
		int num = DOTween.Kill(rectTransform);
	}

	public unsafe void ShowAndPlay()
	{
		//IL_004d: Expected VT, but got Ref
		//IL_0067: Expected VT, but got Ref
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		int num = DOTween.Kill(rectTransform);
		object obj = default;
		rectTransform.localRotation = (Quaternion)(&obj);
		TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = ShortcutExtensions.DOLocalRotate(rectTransform, (Vector3)(&obj), cycleDuration, RotateMode.FastBeyond360);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A430");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
	}

	public void HideAndStop()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
		int num = DOTween.Kill(rectTransform);
	}
}
