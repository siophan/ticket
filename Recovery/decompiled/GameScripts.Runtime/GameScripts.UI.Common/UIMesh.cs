using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows;
using UnityEngine;

namespace GameScripts.UI.Common;

public class UIMesh : MonoBehaviour
{
	private string tweenId;

	private bool isInitialized;

	private Vector3 initialScale;

	private UIPopup popup;

	private UIWindow window;

	private void Awake()
	{
		if (!isInitialized)
		{
			OnInitialize();
		}
	}

	private void OnDestroy()
	{
		int num = DOTween.Kill(tweenId);
		if ((bool)window)
		{
			Action value = Show;
			window.OnOpened -= value;
			Action value2 = Hide;
			window.OnClosed -= value2;
		}
		if ((bool)popup)
		{
			Action value3 = Hide;
			popup.OnClosed -= value3;
			Action value4 = Show;
			popup.OnOpened -= value4;
		}
	}

	private void TryInitialize()
	{
		if (!isInitialized)
		{
			OnInitialize();
		}
	}

	private void OnInitialize()
	{
		//IL_0030: Expected VT, but got F4
		isInitialized = true;
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		tweenId = text;
		Transform transform = base.transform;
		Vector3 localScale = transform.localScale;
		initialScale = (Vector3)localScale.x;
		_ = localScale.z;
		UIWindow componentInParent = GetComponentInParent<UIWindow>();
		window = componentInParent;
		UIPopup componentInParent2 = GetComponentInParent<UIPopup>();
		popup = componentInParent2;
		if ((bool)window)
		{
			Action value = Show;
			window.OnOpened += value;
			Action value2 = Hide;
			window.OnClosed += value2;
		}
		if ((bool)popup)
		{
			Action value3 = Hide;
			popup.OnClosed += value3;
			Action value4 = Show;
			popup.OnOpened += value4;
		}
	}

	private unsafe void Show()
	{
		//IL_002f: Expected VT, but got Ref
		//IL_0081: Expected VT, but got Ref
		if (!isInitialized)
		{
			OnInitialize();
		}
		Transform transform = base.transform;
		object obj = default;
		transform.localScale = (Vector3)(&obj);
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, (Vector3)(&obj), 0.2f);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
	}

	private unsafe void Hide()
	{
		//IL_0062: Expected VT, but got Ref
		if (!isInitialized)
		{
			OnInitialize();
		}
		int num = DOTween.Kill(tweenId);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		Transform target = transform;
		object obj = default;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, (Vector3)(&obj), 0.2f);
		Sequence s = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t);
	}
}
