using System;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.TimeService;
using UnityEngine;

namespace GameScripts.UI.Windows
{
	[RequireComponent(typeof(RectTransform))]
	public abstract class UIWindow : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CanvasGroup canvasGroup;

		private const float AnimationTime = 0.3f;

		private ITimeService timeService;

		private RectTransform rectTransform;

		private Tween animationsTween;

		public bool IsOpen { get; private set; }

		public bool PauseTimeOnOpen { get; set; }

		protected virtual bool ClosesOtherWindows => true; // [recovered]

		private RectTransform RectTransform // [recovered]
		{
			get
			{
				if ((bool)rectTransform)
				{
					return rectTransform;
				}
				return rectTransform = GetComponent<RectTransform>();
			}
		}

		public event Action OnOpened; // [recovered]

		public event Action OnClosed; // [recovered]

		public static event Action<MonoBehaviour> OnOpenGlobal; // [recovered]

		[Inject]
		private void Construct(ITimeService timeService) // [recovered]
		{
			this.timeService = timeService;
		}

		protected virtual void Awake() // [recovered]
		{
			OnOpenGlobal -= OnWindowOpenGlobal;
			OnOpenGlobal += OnWindowOpenGlobal;
			CloseUnlessOpen();
		}

		private void OnDestroy() // [recovered]
		{
			OnOpenGlobal -= OnWindowOpenGlobal;
		}

		private void OnWindowOpenGlobal(MonoBehaviour otherWindow) // [recovered]
		{
			if (otherWindow != this)
			{
				if (!IsOpen)
				{
					CloseNow();
				}
				else
				{
					CloseAnimated();
				}
			}
		}

		public virtual void OpenNow() // [recovered]
		{
			IsOpen = true;
			gameObject.SetActive(true);
			StopAnimation();
			canvasGroup.alpha = 1f;
			RectTransform.localScale = Vector3.one;
			canvasGroup.interactable = true;
			canvasGroup.blocksRaycasts = true;
			OnOpened?.Invoke();
			TryCloseOtherWindows();
			OnOpen();
		}

		public virtual void OpenAnimated() // [recovered]
		{
			IsOpen = true;
			gameObject.SetActive(true);
			StartAnimation(1f, Vector3.one);
			canvasGroup.interactable = true;
			canvasGroup.blocksRaycasts = true;
			OnOpened?.Invoke();
			TryCloseOtherWindows();
			OnOpen();
			TryPauseTime();
		}

		protected virtual void OnOpen()
		{
		}

		public virtual void CloseNow() // [recovered]
		{
			StopAnimation();
			canvasGroup.alpha = 0f;
			RectTransform.localScale = Vector3.one * 0.9f;
			gameObject.SetActive(false);
			canvasGroup.interactable = false;
			IsOpen = false;
			OnClosed?.Invoke();
			OnClose();
		}

		public virtual void CloseAnimated() // [recovered]
		{
			StartAnimation(0f, new Vector3(0.9f, 0.9f, 0.9f));
			canvasGroup.interactable = false;
			IsOpen = false;
			OnClosed?.Invoke();
			OnClose();
			TryResumeTime();
		}

		protected virtual void OnClose()
		{
		}

		private void CloseUnlessOpen() // [recovered]
		{
			if (!IsOpen)
			{
				CloseNow();
			}
		}

		private void StartAnimation(float endAlpha, Vector3 endScale) // [recovered]
		{
			StopAnimation();
			Sequence sequence = DOTween.Sequence().SetUpdate(true);
			Sequence s = sequence.Append(canvasGroup.DOFade(endAlpha, 0.15f));
			Tween scale = RectTransform.DOScale(endScale, 0.15f).SetEase(Ease.OutBack);
			animationsTween = s.Join(scale).OnComplete(() =>
			{
				if (!(0f < canvasGroup.alpha))
				{
					gameObject.SetActive(false);
				}
			});
		}

		private void StopAnimation() // [recovered]
		{
			if (animationsTween != null)
			{
				animationsTween.Kill();
			}
		}

		private void TryCloseOtherWindows() // [recovered]
		{
			if (ClosesOtherWindows)
			{
				OnOpenGlobal?.Invoke(this);
			}
		}

		private void TryPauseTime() // [recovered]
		{
			if (PauseTimeOnOpen)
			{
				timeService.PauseTime();
			}
		}

		private void TryResumeTime() // [recovered]
		{
			if (PauseTimeOnOpen)
			{
				timeService.PlayNormalTime();
			}
		}
	}
}
