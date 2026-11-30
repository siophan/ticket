using DG.Tweening;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory
{
	public class FlyingItemWorld : FlyingItem
	{
		[Header("World Settings")]
		[SerializeField]
		private SpriteRenderer[] images;

		[SerializeField]
		private SpriteRenderer icon;

		// [recovered] (ease/update args of the generic DOTween setters were lost: inferred)
		public override void Play(Vector3 position)
		{
			transform.position = position;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
			}
			Vector3 localPosition = transform.localPosition;
			float fadeDuration = (1f - fadingStartOffset) * duration;
			DOTween.Kill(transform);
			transform.DOLocalMove(localPosition + Vector3.up * moveUpDistance, duration)
				.SetTarget(transform)
				.SetEase(Ease.OutQuad)
				.SetUpdate(true);
			PlayFade(fadeDuration);
		}

		// [recovered] (ease/update args of the generic DOTween setters were lost: inferred)
		public override void Play(Vector3 fromPosition, Vector3 toPosition)
		{
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
			}
			transform.position = fromPosition;
			// Cpp2IL: InverseTransformPoint is called on this item's own transform
			Vector3 targetLocalPosition = transform.InverseTransformPoint(toPosition);
			float fadeDuration = (1f - fadingStartOffset) * duration;
			DOTween.Kill(transform);
			transform.DOLocalMove(targetLocalPosition, duration)
				.SetTarget(transform)
				.SetEase(Ease.OutQuad)
				.SetUpdate(true);
			PlayFade(fadeDuration);
		}

		// [recovered] shared tail of both Play overloads (inlined twice in the original)
		private void PlayFade(float fadeDuration)
		{
			Sequence sequence = DOTween.Sequence()
				.SetTarget(transform)
				.SetUpdate(true);
			sequence.AppendInterval(fadingStartOffset * duration);
			Sequence s = sequence.Append(transform.DOScale(finalScale, fadeDuration).SetEase(Ease.InQuad));
			if ((bool)textField)
			{
				s.Join(textField.DOFade(0f, fadeDuration).SetEase(Ease.InQuad));
			}
			for (int i = 0; i < images.Length; i++)
			{
				s.Join(images[i].DOFade(0f, fadeDuration).SetEase(Ease.InQuad));
			}
			s.OnComplete(() => Object.Destroy(gameObject));
		}

		// [recovered]
		public override void SetIcon(Sprite icon)
		{
			if ((bool)this.icon)
			{
				this.icon.sprite = icon;
			}
		}
	}
}
