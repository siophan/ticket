using System;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.TimeService;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Popups
{
	public class UIPopup : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private RectTransform content;

		[SerializeField]
		protected CubequadButton closeButton;

		[SerializeField]
		[Min(0f)]
		protected float animationDuration = 0.2f;

		[SerializeField]
		[Min(1f)]
		private float scaleAnimationMultiplier = 1.1f;

		private string tweenId;

		private ITimeService timeService;

		private Vector2 contentInitialPosition;

		private bool isTimePaused;

		public bool IsOpen { get; private set; }

		public Transform CloseButtonTransform => (object)closeButton == null ? null : closeButton.transform.GetChild(0); // [recovered]

		[field: SerializeField]
		public bool PauseTimeOnOpen { get; set; }

		public event Action OnOpened; // [recovered]

		public event Action OnClosed; // [recovered]

		[Inject]
		private void Construct(ITimeService timeService) // [recovered]
		{
			this.timeService = timeService;
		}

		protected virtual void Awake() // [recovered]
		{
			tweenId = GetEntityId().ToString();
			contentInitialPosition = content.anchoredPosition;
			HideUnlessOpen();
			if ((bool)closeButton)
			{
				closeButton.OnClickUp += Hide;
			}
		}

		private void HideUnlessOpen() // [recovered]
		{
			if (!IsOpen)
			{
				HideNow();
			}
		}

		protected virtual void OnDestroy() // [recovered]
		{
			if ((bool)closeButton)
			{
				closeButton.OnClickUp -= Hide;
			}
		}

		public void Show() // [recovered]
		{
			IsOpen = true;
			transform.SetAsLastSibling();
			gameObject.SetActive(true);
			canvasGroup.blocksRaycasts = true;
			canvasGroup.interactable = true;
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId).SetUpdate(true)
				.Append(canvasGroup.DOFade(1f, animationDuration * 0.5f))
				.Join(transform.DOScale(scaleAnimationMultiplier, animationDuration * 0.5f))
				.Append(transform.DOScale(1f, animationDuration * 0.5f));
			OnOpened?.Invoke();
			OnShow();
			TryPauseTime();
		}

		protected virtual void OnShow()
		{
		}

		public void Hide() // [recovered]
		{
			IsOpen = false;
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId).SetUpdate(true)
				.Append(canvasGroup.DOFade(0f, animationDuration))
				.OnComplete(() =>
				{
					canvasGroup.blocksRaycasts = false;
					canvasGroup.interactable = false;
					gameObject.SetActive(false);
				});
			OnClosed?.Invoke();
			OnHide();
			TryResumeTime();
		}

		protected virtual void OnHide()
		{
		}

		public void HideCloseButton() // [recovered]
		{
			if ((bool)closeButton)
			{
				closeButton.Deactivate();
				closeButton.BaseRect.gameObject.SetActive(false);
			}
		}

		public void ShowCloseButton() // [recovered]
		{
			if ((bool)closeButton)
			{
				closeButton.gameObject.SetActive(true);
				closeButton.BaseRect.gameObject.SetActive(true);
				closeButton.Activate();
			}
		}

		public void HideNow() // [recovered]
		{
			IsOpen = false;
			canvasGroup.blocksRaycasts = false;
			canvasGroup.interactable = false;
			DOTween.Kill(tweenId);
			canvasGroup.alpha = 0f;
			gameObject.SetActive(false);
			OnClosed?.Invoke();
			OnHide();
		}

		private void TryPauseTime() // [recovered] (ITimeService slot 4 = IsPaused)
		{
			if (PauseTimeOnOpen && !timeService.IsPaused)
			{
				timeService.PauseTime();
				isTimePaused = true;
			}
			else
			{
				isTimePaused = false;
			}
		}

		private void TryResumeTime() // [recovered]
		{
			if (isTimePaused)
			{
				timeService.PlayNormalTime();
				isTimePaused = false;
			}
		}

		public void ResetContentPosition() // [recovered]
		{
			content.anchoredPosition = contentInitialPosition;
		}

		public void SetContentPosition(Vector2 anchoredPosition) // [recovered]
		{
			content.anchoredPosition = anchoredPosition;
		}
	}
}
