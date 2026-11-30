using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class EyeHolesView : UIPanel
{
	private Image holes;

	private RectTransform frame;

	private RectTransform topLid;

	private RectTransform bottomLid;

	private float closeInStartScale = 2.4f;

	private Ease closeInEase = Ease.OutCubic;

	private Ease lidEase = Ease.InOutSine;

	private Tween closeIn;

	private Sequence blink;

	public unsafe void Show(Sprite holesShape, float closeInDuration)
	{
		//IL_0099: Expected VT, but got Ref
		//IL_00ad: Expected VT, but got Ref
		//IL_00c4: Expected VT, but got Ref
		holes.sprite = holesShape;
		if (closeIn != null)
		{
			TweenExtensions.Kill(closeIn);
		}
		closeIn = null;
		if (blink != null)
		{
			TweenExtensions.Kill(blink);
		}
		blink = null;
		object obj = default;
		topLid.localScale = (Vector3)(&obj);
		bottomLid.localScale = (Vector3)(&obj);
		frame.localScale = (Vector3)(&obj);
		ShowRoot();
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(frame, 1f, closeInDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		closeIn = tween;
	}

	public void ShutHoles(float duration)
	{
		MoveLids(1f, duration);
	}

	public void OpenHoles(float duration)
	{
		MoveLids(0f, duration);
	}

	public void Hide()
	{
		if (closeIn != null)
		{
			TweenExtensions.Kill(closeIn);
		}
		closeIn = null;
		if (blink != null)
		{
			TweenExtensions.Kill(blink);
		}
		blink = null;
		HideRoot();
	}

	public void HideNow()
	{
		if (closeIn != null)
		{
			TweenExtensions.Kill(closeIn);
		}
		closeIn = null;
		if (blink != null)
		{
			TweenExtensions.Kill(blink);
		}
		blink = null;
		HideRootNow();
	}

	private void MoveLids(float closedShare, float duration)
	{
		if (closeIn != null && TweenExtensions.IsActive(closeIn))
		{
			TweenExtensions.Complete(closeIn);
		}
		if (closeIn != null)
		{
			TweenExtensions.Kill(closeIn);
		}
		closeIn = null;
		if (blink != null)
		{
			TweenExtensions.Kill(blink);
		}
		blink = null;
		Sequence s = DOTween.Sequence();
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScaleY(topLid, closedShare, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Join(s, t);
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScaleY(bottomLid, closedShare, duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence = TweenSettingsExtensions.Join(s2, t2);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		blink = sequence2;
	}

	private unsafe void SetLidsClosedShare(float closedShare)
	{
		//IL_000f: Expected VT, but got Ref
		//IL_0023: Expected VT, but got Ref
		object obj = default;
		topLid.localScale = (Vector3)(&obj);
		bottomLid.localScale = (Vector3)(&obj);
	}

	private void KillTweens()
	{
		if (closeIn != null)
		{
			TweenExtensions.Kill(closeIn);
		}
		closeIn = null;
		if (blink != null)
		{
			TweenExtensions.Kill(blink);
		}
		blink = null;
	}

	public EyeHolesView()
	{
		base.fadeDuration = 0.15f;
		((MonoBehaviour)this)._002Ector();
	}
}
