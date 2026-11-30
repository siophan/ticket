using DG.Tweening;
using GameScripts.Common;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class CanvasGroupFader : ShowerHider
	{
		[SerializeField]
		private CanvasGroup canvasGroup;

		private Vector3 initialScale;

		protected override void Initialize() // [recovered]
		{
			initialScale = transform.localScale;
			base.Initialize();
		}

		public override void Show(float duration) // [recovered]
		{
			base.Show(duration);
			if (showAlwaysFromInitialValue)
			{
				transform.localScale = Vector3.zero;
			}
			gameObject.SetActive(true);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId).SetUpdate(true)
				.Append(transform.DOScale(initialScale * 1.2f, duration))
				.Join(canvasGroup.DOFade(1f, duration * 0.8f))
				.Append(transform.DOScale(initialScale, duration));
		}

		public override void ShowNow() // [recovered]
		{
			base.ShowNow();
			DOTween.Kill(tweenId);
			gameObject.SetActive(true);
			transform.localScale = Vector3.one;
			canvasGroup.alpha = 1f;
		}

		public override void Hide(float duration) // [recovered]
		{
			base.Hide(duration);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId).SetUpdate(true)
				.Append(transform.DOScale(0f, duration))
				.Join(canvasGroup.DOFade(0f, duration * 0.8f))
				.OnComplete(() => gameObject.SetActive(false));
		}

		public override void HideNow() // [recovered]
		{
			base.HideNow();
			DOTween.Kill(tweenId);
			gameObject.SetActive(false);
			transform.localScale = Vector3.zero;
			canvasGroup.alpha = 0f;
		}
	}
}
