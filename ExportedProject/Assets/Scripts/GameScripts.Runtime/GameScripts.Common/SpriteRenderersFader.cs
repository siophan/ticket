using DG.Tweening;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Common
{
	public class SpriteRenderersFader : ShowerHider
	{
		[SerializeField]
		protected SpriteRenderer[] spriteRenderers;

		private Color[] initialColors;

		// [recovered]
		protected override void Initialize()
		{
			initialColors = new Color[spriteRenderers.Length];
			for (int i = 0; i < spriteRenderers.Length; i++)
			{
				initialColors[i] = spriteRenderers[i].color;
			}
			base.Initialize();
		}

		// [recovered]
		public void Show(Color color)
		{
			Show(color, defaultDuration);
		}

		// [recovered] (does not raise OnShown, like the original)
		public void Show(Color color, float duration)
		{
			TryInitialize();
			if (showAlwaysFromInitialValue)
			{
				foreach (SpriteRenderer spriteRenderer in spriteRenderers)
				{
					spriteRenderer.color = spriteRenderer.color.SetA(0f);
				}
			}
			DOTween.Kill(tweenId);
			Sequence sequence = DOTween.Sequence().SetId(tweenId);
			foreach (SpriteRenderer spriteRenderer in spriteRenderers)
			{
				spriteRenderer.enabled = true;
				sequence.Append(spriteRenderer.DOColor(color, duration));
			}
		}

		// [recovered]
		public override void Show(float duration)
		{
			base.Show(duration);
			if (showAlwaysFromInitialValue)
			{
				foreach (SpriteRenderer spriteRenderer in spriteRenderers)
				{
					spriteRenderer.color = spriteRenderer.color.SetA(0f);
				}
			}
			DOTween.Kill(tweenId);
			Sequence sequence = DOTween.Sequence().SetId(tweenId);
			for (int i = 0; i < spriteRenderers.Length; i++)
			{
				spriteRenderers[i].enabled = true;
				sequence.Append(spriteRenderers[i].DOColor(initialColors[i], duration));
			}
		}

		// [recovered]
		public override void ShowNow()
		{
			base.ShowNow();
			DOTween.Kill(tweenId);
			for (int i = 0; i < spriteRenderers.Length; i++)
			{
				spriteRenderers[i].color = initialColors[i];
				spriteRenderers[i].enabled = true;
			}
		}

		// [recovered:inferred] final callback is a virtual slot (+1D8 = HideNow method info): calls HideNow when the fade ends
		public override void Hide(float duration)
		{
			base.Hide(duration);
			DOTween.Kill(tweenId);
			Sequence sequence = DOTween.Sequence().SetId(tweenId);
			foreach (SpriteRenderer spriteRenderer in spriteRenderers)
			{
				sequence.Append(spriteRenderer.DOFade(0f, duration));
			}
			sequence.AppendCallback(HideNow);
		}

		// [recovered]
		public override void HideNow()
		{
			base.HideNow();
			DOTween.Kill(tweenId);
			foreach (SpriteRenderer spriteRenderer in spriteRenderers)
			{
				spriteRenderer.color = spriteRenderer.color.SetA(0f);
				spriteRenderer.enabled = false;
			}
		}
	}
}
