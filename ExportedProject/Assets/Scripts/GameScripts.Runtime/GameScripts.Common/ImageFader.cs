using System;
using DG.Tweening;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common
{
	public class ImageFader : ShowerHider
	{
		[SerializeField]
		protected Image image;

		private Color initialColor;

		// [recovered]
		protected override void Initialize()
		{
			initialColor = image.color;
			base.Initialize();
		}

		// [recovered]
		public override void Show(float duration)
		{
			base.Show(duration);
			if (showAlwaysFromInitialValue)
			{
				image.color = initialColor.SetA(0f);
			}
			image.gameObject.SetActive(true);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(image.DOFade(initialColor.a, duration))
				.AppendCallback(ResetColor);
		}

		// [recovered]
		public void Show(Action onComplete = null)
		{
			base.Show(defaultDuration);
			if (showAlwaysFromInitialValue)
			{
				image.color = initialColor.SetA(0f);
			}
			image.gameObject.SetActive(true);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(image.DOFade(initialColor.a, defaultDuration))
				.AppendCallback(() =>
				{
					image.color = initialColor;
					onComplete?.Invoke();
				});
		}

		// [recovered:inferred] start colour when showAlwaysFromInitialValue lost; uses target colour with alpha 0
		public void Show(Color color, float duration)
		{
			base.Show(duration);
			if (showAlwaysFromInitialValue)
			{
				image.color = color.SetA(0f);
			}
			image.gameObject.SetActive(true);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(image.DOColor(color, duration))
				.AppendCallback(ResetColor);
		}

		// [recovered:inferred] same as Show(Color, float) with defaultDuration
		public void Show(Color color)
		{
			base.Show(defaultDuration);
			if (showAlwaysFromInitialValue)
			{
				image.color = color.SetA(0f);
			}
			image.gameObject.SetActive(true);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(image.DOColor(color, defaultDuration))
				.AppendCallback(ResetColor);
		}

		// [recovered]
		public override void ShowNow()
		{
			base.ShowNow();
			DOTween.Kill(tweenId);
			image.color = initialColor;
			image.gameObject.SetActive(true);
		}

		// [recovered]
		public override void Hide(float duration)
		{
			base.Hide(duration);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(image.DOFade(0f, duration))
				.AppendCallback(() => image.gameObject.SetActive(false));
		}

		// [recovered]
		public override void HideNow()
		{
			base.HideNow();
			DOTween.Kill(tweenId);
			image.gameObject.SetActive(false);
			image.color = image.color.SetA(0f);
		}

		// [recovered]
		private void ResetColor()
		{
			image.color = initialColor;
		}
	}
}
