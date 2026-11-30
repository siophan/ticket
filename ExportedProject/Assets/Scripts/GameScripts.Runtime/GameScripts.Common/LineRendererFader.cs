using DG.Tweening;
using UnityEngine;

namespace GameScripts.Common
{
	public class LineRendererFader : ShowerHider
	{
		[SerializeField]
		protected LineRenderer lineRenderer;

		private GradientColorKey[] colorKeys;

		private GradientAlphaKey[] initialAlphaKeys;

		private GradientAlphaKey[] alphaKeys;

		private readonly Gradient gradient = new Gradient();

		private float alpha = 1f;

		public LineRenderer LineRenderer => lineRenderer;

		// [recovered]
		protected override void Initialize()
		{
			SetInitialGradient(lineRenderer.colorGradient);
			base.Initialize();
		}

		// [recovered]
		public void Show(float targetAlpha, float duration)
		{
			if (showAlwaysFromInitialValue)
			{
				ApplyAlpha(0f);
			}
			lineRenderer.enabled = true;
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(FadeAlpha(targetAlpha, duration));
		}

		// [recovered]
		public override void Show(float duration)
		{
			base.Show(duration);
			if (showAlwaysFromInitialValue)
			{
				ApplyAlpha(0f);
			}
			lineRenderer.enabled = true;
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(FadeAlpha(1f, duration));
		}

		// [recovered]
		public override void ShowNow()
		{
			base.ShowNow();
			DOTween.Kill(tweenId);
			ApplyAlpha(1f);
			lineRenderer.enabled = true;
		}

		// [recovered]
		public override void Hide(float duration)
		{
			base.Hide(duration);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(FadeAlpha(0f, duration))
				.AppendCallback(() => lineRenderer.enabled = false);
		}

		// [recovered]
		public override void HideNow()
		{
			base.HideNow();
			DOTween.Kill(tweenId);
			ApplyAlpha(0f);
			lineRenderer.enabled = false;
		}

		// [recovered]
		public virtual void SetInitialGradient(Gradient initialGradient)
		{
			colorKeys = initialGradient.colorKeys;
			initialAlphaKeys = initialGradient.alphaKeys;
			alphaKeys = new GradientAlphaKey[initialAlphaKeys.Length];
		}

		// [recovered]
		private Tween FadeAlpha(float targetAlpha, float duration)
		{
			return DOVirtual.Float(alpha, targetAlpha, duration, ApplyAlpha);
		}

		// [recovered]
		private void ApplyAlpha(float value)
		{
			alpha = value;
			for (int i = 0; i < initialAlphaKeys.Length; i++)
			{
				GradientAlphaKey key = initialAlphaKeys[i];
				alphaKeys[i] = new GradientAlphaKey(key.alpha * value, key.time);
			}
			gradient.SetKeys(colorKeys, alphaKeys);
			lineRenderer.colorGradient = gradient;
		}
	}
}
