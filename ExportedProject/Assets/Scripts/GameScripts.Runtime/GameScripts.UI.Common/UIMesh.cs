using DG.Tweening;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class UIMesh : MonoBehaviour
	{
		private string tweenId;

		private bool isInitialized;

		private Vector3 initialScale;

		private UIPopup popup;

		private UIWindow window;

		private void Awake() // [recovered]
		{
			TryInitialize();
		}

		private void OnDestroy() // [recovered]
		{
			DOTween.Kill(tweenId);
			if ((bool)window)
			{
				window.OnOpened -= Show;
				window.OnClosed -= Hide;
			}
			if ((bool)popup)
			{
				popup.OnClosed -= Hide;
				popup.OnOpened -= Show;
			}
		}

		private void TryInitialize() // [recovered]
		{
			if (!isInitialized)
			{
				OnInitialize();
			}
		}

		private void OnInitialize() // [recovered]
		{
			isInitialized = true;
			tweenId = GetEntityId().ToString();
			initialScale = transform.localScale;
			window = GetComponentInParent<UIWindow>();
			popup = GetComponentInParent<UIPopup>();
			if ((bool)window)
			{
				window.OnOpened += Show;
				window.OnClosed += Hide;
			}
			if ((bool)popup)
			{
				popup.OnClosed += Hide;
				popup.OnOpened += Show;
			}
		}

		private void Show() // [recovered]
		{
			TryInitialize();
			transform.localScale = Vector3.zero;
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId).Append(transform.DOScale(initialScale, 0.2f));
		}

		private void Hide() // [recovered]
		{
			TryInitialize();
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId).Append(transform.DOScale(Vector3.zero, 0.2f));
		}
	}
}
