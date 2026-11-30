using DG.Tweening;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Common
{
	public class SpriteRendererFader : ShowerHider
	{
		[SerializeField]
		protected SpriteRenderer spriteRenderer;

		private Color initialColor;

		public SpriteRenderer SpriteRenderer => spriteRenderer;

		// [recovered]
		protected override void Initialize()
		{
			SetInitialColor(spriteRenderer.color);
			base.Initialize();
		}

		// [recovered]
		public void Show(Color color, float duration)
		{
			if (showAlwaysFromInitialValue)
			{
				spriteRenderer.color = color.SetA(0f);
			}
			spriteRenderer.enabled = true;
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(spriteRenderer.DOColor(color, duration));
		}

		// [recovered]
		public void Show(Color color)
		{
			Show(color, defaultDuration);
		}

		// [recovered]
		public override void Show(float duration)
		{
			base.Show(duration);
			Show(initialColor, duration);
		}

		// [recovered]
		public override void ShowNow()
		{
			base.ShowNow();
			DOTween.Kill(tweenId);
			spriteRenderer.color = initialColor;
			spriteRenderer.enabled = true;
		}

		// [recovered]
		public override void Hide(float duration)
		{
			base.Hide(duration);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(spriteRenderer.DOFade(0f, duration))
				.AppendCallback(() => spriteRenderer.enabled = false);
		}

		// [recovered]
		public override void HideNow()
		{
			base.HideNow();
			DOTween.Kill(tweenId);
			spriteRenderer.color = initialColor.SetA(0f);
			spriteRenderer.enabled = false;
		}

		// [recovered]
		public virtual void SetInitialColor(Color color)
		{
			initialColor = color;
		}

		// [recovered]
		public void SetSprite(Sprite sprite)
		{
			spriteRenderer.sprite = sprite;
		}
	}
}
