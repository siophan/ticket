using System;
using System.Runtime.CompilerServices;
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

		[CompilerGenerated]
		private Action m_OnOpened;

		[CompilerGenerated]
		private Action m_OnClosed;

		[CompilerGenerated]
		private static Action<MonoBehaviour> m_OnOpenGlobal;

		public bool IsOpen { get; private set; }

		public bool PauseTimeOnOpen { get; set; }

		protected virtual bool ClosesOtherWindows => false;

		private RectTransform RectTransform => null;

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

		public static event Action<MonoBehaviour> OnOpenGlobal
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

		private void OnDestroy()
		{
		}

		private void OnWindowOpenGlobal(MonoBehaviour otherWindow)
		{
		}

		public virtual void OpenNow()
		{
		}

		public virtual void OpenAnimated()
		{
		}

		protected virtual void OnOpen()
		{
		}

		public virtual void CloseNow()
		{
		}

		public virtual void CloseAnimated()
		{
		}

		protected virtual void OnClose()
		{
		}

		private void CloseUnlessOpen()
		{
		}

		private void StartAnimation(float endAlpha, Vector3 endScale)
		{
		}

		private void StopAnimation()
		{
		}

		private void TryCloseOtherWindows()
		{
		}

		private void TryPauseTime()
		{
		}

		private void TryResumeTime()
		{
		}
	}
}
