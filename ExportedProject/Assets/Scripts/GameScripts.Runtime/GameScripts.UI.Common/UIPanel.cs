using DG.Tweening;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public abstract class UIPanel : MonoBehaviour
	{
		[SerializeField]
		private GameObject root;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private float fadeDuration = 0.15f;

		private Tween fade;

		public bool IsVisible { get; private set; }

		protected CanvasGroup CanvasGroup => canvasGroup; // [recovered]

		protected float FadeDuration => CanFade ? fadeDuration : 0f; // [recovered]

		private GameObject Root => (bool)root ? root : gameObject; // [recovered]

		private bool CanFade => (bool)canvasGroup && fadeDuration > 0f; // [recovered] (!(d<0) && d!=0)

		protected virtual void Awake() // [recovered]
		{
			HideUnlessVisible();
		}

		protected void ShowRoot() // [recovered]
		{
			IsVisible = true;
			KillFade();
			if (CanFade)
			{
				if (!Root.activeSelf)
				{
					canvasGroup.alpha = 0f;
				}
				Root.SetActive(true);
				fade = canvasGroup.DOFade(1f, fadeDuration).SetUpdate(true);
			}
			else
			{
				Root.SetActive(true);
			}
		}

		protected void HideRoot() // [recovered]
		{
			if (!IsVisible && fade != null)
			{
				return;
			}
			IsVisible = false;
			KillFade();
			if (CanFade && Root.activeSelf)
			{
				fade = canvasGroup.DOFade(0f, fadeDuration).SetUpdate(true).OnComplete(DeactivateRoot);
				return;
			}
			DeactivateRoot();
		}

		protected void HideRootNow() // [recovered]
		{
			IsVisible = false;
			KillFade();
			if ((bool)canvasGroup)
			{
				canvasGroup.alpha = 0f;
			}
			DeactivateRoot();
		}

		private void DeactivateRoot() // [recovered]
		{
			fade = null;
			Root.SetActive(false);
		}

		private void KillFade() // [recovered]
		{
			if (fade != null)
			{
				fade.Kill();
			}
			fade = null;
		}

		private void HideUnlessVisible() // [recovered]
		{
			if (!IsVisible)
			{
				HideRootNow();
			}
		}
	}
}
