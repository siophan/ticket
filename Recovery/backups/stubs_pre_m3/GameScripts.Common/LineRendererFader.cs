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

		private readonly Gradient gradient;

		private float alpha;

		public LineRenderer LineRenderer => null;

		protected override void Initialize()
		{
		}

		public void Show(float targetAlpha, float duration)
		{
		}

		public override void Show(float duration)
		{
		}

		public override void ShowNow()
		{
		}

		public override void Hide(float duration)
		{
		}

		public override void HideNow()
		{
		}

		public virtual void SetInitialGradient(Gradient initialGradient)
		{
		}

		private Tween FadeAlpha(float targetAlpha, float duration)
		{
			return null;
		}

		private void ApplyAlpha(float value)
		{
		}
	}
}
