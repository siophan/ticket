using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class VignetteView : UIPanel
	{
		private class VignetteSource
		{
			public Object Source { get; }

			public Color Color { get; }

			public VignetteSource(Object source, Color color) // [recovered]
			{
				Source = source;
				Color = color;
			}
		}

		[SerializeField]
		private CanvasGroup vignetteGroup;

		[SerializeField]
		private Image image;

		[SerializeField]
		private Color defaultColor = new Color(1f, 0.06f, 0.06f, 0.55f);

		[SerializeField]
		private float fadeInDuration = 0.2f;

		[SerializeField]
		private float fadeOutDuration = 0.35f;

		[SerializeField]
		private Color defaultFlashColor = new Color(1f, 0.2f, 0.15f, 0.95f);

		[SerializeField]
		[Range(0f, 1f)]
		private float minFlashAlpha = 0.45f;

		[SerializeField]
		[Range(0f, 1f)]
		private float maxFlashAlpha = 1f;

		[SerializeField]
		private float flashInDuration = 0.05f;

		[SerializeField]
		private float flashOutDuration = 0.3f;

		private readonly List<VignetteSource> sources = new List<VignetteSource>();

		private Tween flashTween;

		private bool isFlashing;

		private bool isFadingOut;

		private Color SustainedColor => sources.Count > 0 ? sources[sources.Count - 1].Color : defaultColor; // [recovered]

		private float SustainedAlpha => sources.Count > 0 ? 1f : 0f; // [recovered]

		protected override void Awake() // [recovered]
		{
			base.Awake();
			vignetteGroup.alpha = 0f;
		}

		private void OnDestroy() // [recovered]
		{
			KillFlash();
			DOTween.Kill(this);
		}

		public bool IsShownBy(Object source) // [recovered]
		{
			return IndexOf(source) >= 0;
		}

		public void Show(Object source) // [recovered]
		{
			if (source != null)
			{
				AddOrPromoteSource(source, defaultColor);
				RefreshSustained();
			}
		}

		public void Show(Object source, Color color) // [recovered]
		{
			if (source != null)
			{
				AddOrPromoteSource(source, color);
				RefreshSustained();
			}
		}

		public void Hide(Object source) // [recovered]
		{
			int index = IndexOf(source);
			if (index >= 0)
			{
				sources.RemoveAt(index);
			}
			DropDestroyedSources();
			RefreshSustained();
		}

		public void HideAll() // [recovered]
		{
			sources.Clear();
			KillFlash();
			image.color = SustainedColor;
			HideVignette();
		}

		public void Flash(float intensity) // [recovered]
		{
			Flash(defaultFlashColor, intensity);
		}

		public void Flash(Color color, float intensity) // [recovered]
		{
			KillFlash();
			DOTween.Kill(this);
			isFlashing = true;
			ShowRoot();
			image.color = color;
			float alpha = Mathf.Lerp(minFlashAlpha, maxFlashAlpha, Mathf.Clamp01(intensity));
			flashTween = vignetteGroup.DOFade(alpha, flashInDuration).SetUpdate(true).OnComplete(FadeBackToSustained);
		}

		private void FadeBackToSustained() // [recovered]
		{
			image.DOColor(SustainedColor, flashOutDuration).SetUpdate(true);
			flashTween = vignetteGroup.DOFade(SustainedAlpha, flashOutDuration).SetUpdate(true).OnComplete(CompleteFlash);
		}

		private void CompleteFlash() // [recovered]
		{
			isFlashing = false;
			flashTween = null;
			image.color = SustainedColor;
			if (sources.Count == 0)
			{
				HideRoot();
			}
		}

		private void KillFlash() // [recovered]
		{
			if (flashTween != null)
			{
				flashTween.Kill();
			}
			flashTween = null;
			image.DOKill();
			isFlashing = false;
		}

		private void RefreshSustained() // [recovered]
		{
			if (sources.Count > 0)
			{
				ShowVignette();
			}
			else
			{
				HideVignette();
			}
			ApplySustainedColor();
		}

		private void ApplySustainedColor() // [recovered]
		{
			if (!isFlashing)
			{
				image.color = SustainedColor;
			}
		}

		private void ShowVignette() // [recovered]
		{
			if (!isFlashing && (!IsVisible || isFadingOut))
			{
				isFadingOut = false;
				ShowRoot();
				FadeTo(1f, fadeInDuration);
			}
		}

		private void HideVignette() // [recovered]
		{
			if (!isFlashing && IsVisible && !isFadingOut)
			{
				isFadingOut = true;
				FadeTo(0f, fadeOutDuration).OnComplete(CompleteHiding);
			}
		}

		private void AddOrPromoteSource(Object source, Color color) // [recovered]
		{
			int index = IndexOf(source);
			if (index >= 0)
			{
				if (index == sources.Count - 1 && sources[index].Color == color)
				{
					return;
				}
				sources.RemoveAt(index);
			}
			sources.Add(new VignetteSource(source, color));
		}

		private int IndexOf(Object source) // [recovered]
		{
			for (int i = 0; i < sources.Count; i++)
			{
				if (sources[i].Source == source)
				{
					return i;
				}
			}
			return -1;
		}

		private void DropDestroyedSources() // [recovered]
		{
			for (int i = sources.Count - 1; i >= 0; i--)
			{
				if (sources[i].Source == null)
				{
					sources.RemoveAt(i);
				}
			}
		}

		private Tween FadeTo(float alpha, float duration) // [recovered]
		{
			DOTween.Kill(this);
			return vignetteGroup.DOFade(alpha, duration).SetTarget(this).SetUpdate(true);
		}

		private void CompleteHiding() // [recovered]
		{
			isFadingOut = false;
			HideRoot();
		}
	}
}
