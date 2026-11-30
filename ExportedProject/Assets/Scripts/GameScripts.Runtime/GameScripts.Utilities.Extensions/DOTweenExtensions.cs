using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Utilities.Extensions
{
	public static class DOTweenExtensions
	{
		// [recovered] eases read from the original disassembly (3 = OutSine, 2 = InSine)
		public static Sequence DOPopup(this UnityEngine.Transform transform, float scaleMultiplier, float duration)
		{
			Vector3 localScale = transform.localScale;
			return DOTween.Sequence()
				.Append(transform.DOScale(localScale * scaleMultiplier, duration / 3f).SetEase(Ease.OutSine))
				.Append(transform.DOScale(localScale, duration * 2f / 3f).SetEase(Ease.InSine));
		}

		// [recovered]
		public static Sequence DOAppearAnimation(this UnityEngine.Transform transform, float duration, float scaleMax = 1.05f, float delay = 0f)
		{
			Sequence sequence = DOTween.Sequence();
			if (delay > 0f)
			{
				sequence.AppendInterval(delay);
			}
			sequence.Append(transform.DOScale(scaleMax, duration * 0.5f).SetEase(Ease.OutSine));
			sequence.Append(transform.DOScale(Vector3.one, duration * 0.5f).SetEase(Ease.OutSine));
			return sequence;
		}

		// [recovered]
		public static Sequence DOPopupAnimation(this UnityEngine.Transform transform, float duration, float scaleMax = 1.1f, float delay = 0f)
		{
			Sequence sequence = DOTween.Sequence();
			if (delay > 0f)
			{
				sequence.AppendInterval(delay);
			}
			sequence.Append(transform.DOScale(scaleMax, duration / 3f).SetEase(Ease.OutSine));
			sequence.Append(transform.DOScale(Vector3.one, duration * 2f / 3f).SetEase(Ease.OutSine));
			return sequence;
		}

		// [recovered]
		public static Sequence DOPopupGeneric(this UnityEngine.Transform transform, float duration, float scaleMax = 1.1f, float scaleMin = 1f, float delay = 0f, float extremum01 = 0.333f)
		{
			Sequence sequence = DOTween.Sequence();
			if (delay > 0f)
			{
				sequence.AppendInterval(delay);
			}
			sequence.Append(transform.DOScale(scaleMax, duration * extremum01).SetEase(Ease.OutSine));
			sequence.Append(transform.DOScale(Vector3.one * scaleMin, (1f - extremum01) * duration).SetEase(Ease.OutSine));
			return sequence;
		}

		// [recovered]
		public static Sequence DOBlinkColor(this Image image, Color blinkColor, float duration, Color? finalColor = null)
		{
			Color endColor = finalColor ?? image.color;
			return DOTween.Sequence()
				.Append(image.DOColor(blinkColor, duration / 3f).SetEase(Ease.OutSine))
				.Append(image.DOColor(endColor, duration * 2f / 3f).SetEase(Ease.InSine));
		}
	}
}
