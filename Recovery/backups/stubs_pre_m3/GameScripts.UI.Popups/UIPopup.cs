using System;
using System.Runtime.CompilerServices;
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
		protected float animationDuration;

		[SerializeField]
		[Min(1f)]
		private float scaleAnimationMultiplier;

		private string tweenId;

		private ITimeService timeService;

		private Vector2 contentInitialPosition;

		private bool isTimePaused;

		[CompilerGenerated]
		private Action m_OnOpened;

		[CompilerGenerated]
		private Action m_OnClosed;

		public bool IsOpen { get; private set; }

		public Transform CloseButtonTransform => null;

		[field: SerializeField]
		public bool PauseTimeOnOpen { get; set; }

		public event Action OnOpened
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnClosed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(ITimeService timeService)
		{
		}

		protected virtual void Awake()
		{
		}

		private void HideUnlessOpen()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		public void Show()
		{
		}

		protected virtual void OnShow()
		{
		}

		public void Hide()
		{
		}

		protected virtual void OnHide()
		{
		}

		public void HideCloseButton()
		{
		}

		public void ShowCloseButton()
		{
		}

		public void HideNow()
		{
		}

		private void TryPauseTime()
		{
		}

		private void TryResumeTime()
		{
		}

		public void ResetContentPosition()
		{
		}

		public void SetContentPosition(Vector2 anchoredPosition)
		{
		}
	}
}
