using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.UI.Common;

public abstract class UIPanel : MonoBehaviour
{
	private GameObject root;

	private CanvasGroup canvasGroup;

	private float fadeDuration = 0.15f;

	private Tween fade;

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

	protected CanvasGroup CanvasGroup => canvasGroup;

	protected float FadeDuration
	{
		get
		{
			//IL_0030: Expected F4, but got I4
			if (CanFade)
			{
				return fadeDuration;
			}
			return 0f;
		}
	}

	private GameObject Root
	{
		get
		{
			if ((bool)root)
			{
				return root;
			}
			return gameObject;
		}
	}

	private bool CanFade
	{
		get
		{
			//IL_0032: Invalid comparison between F4 and I4
			//IL_0043: Invalid comparison between F4 and I4
			bool flag = canvasGroup;
			if (!flag)
			{
				return flag;
			}
			bool flag2 = fadeDuration < 0f;
			bool flag3 = fadeDuration == 0f;
			bool flag4 = !flag2;
			bool flag5 = !flag3;
			return flag5 & flag4;
		}
	}

	protected virtual void Awake()
	{
		if (!IsVisible__BackingField)
		{
			HideRootNow();
		}
	}

	protected void ShowRoot()
	{
		IsVisible__BackingField = true;
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		fade = null;
		if (CanFade)
		{
			GameObject gameObject = Root;
			if (!gameObject.activeSelf)
			{
				canvasGroup.alpha = 0f;
			}
			GameObject gameObject2 = Root;
			gameObject2.SetActive(value: true);
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(canvasGroup, 1f, fadeDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Tween tween = default;
			fade = tween;
		}
		else
		{
			GameObject gameObject3 = Root;
			gameObject3.SetActive(value: true);
		}
	}

	protected void HideRoot()
	{
		if (!IsVisible__BackingField && fade != null)
		{
			return;
		}
		IsVisible__BackingField = false;
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		fade = null;
		if (CanFade)
		{
			GameObject gameObject = Root;
			if (gameObject.activeSelf)
			{
				TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(canvasGroup, 0f, fadeDuration);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
				TweenCallback tweenCallback = DeactivateRoot;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
				Tween tween = default;
				fade = tween;
				return;
			}
		}
		fade = null;
		GameObject gameObject2 = Root;
		gameObject2.SetActive(value: false);
	}

	protected void HideRootNow()
	{
		IsVisible__BackingField = false;
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		fade = null;
		if ((bool)canvasGroup)
		{
			canvasGroup.alpha = 0f;
		}
		fade = null;
		GameObject gameObject = Root;
		gameObject.SetActive(value: false);
	}

	private void DeactivateRoot()
	{
		fade = null;
		GameObject gameObject = Root;
		gameObject.SetActive(value: false);
	}

	private void KillFade()
	{
		if (fade != null)
		{
			TweenExtensions.Kill(fade);
		}
		fade = null;
	}

	private void HideUnlessVisible()
	{
		if (!IsVisible__BackingField)
		{
			HideRootNow();
		}
	}
}
