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

			public VignetteSource(Object source, Color color)
			{
			}
		}

		[SerializeField]
		private CanvasGroup vignetteGroup;

		[SerializeField]
		private Image image;

		[SerializeField]
		private Color defaultColor;

		[SerializeField]
		private float fadeInDuration;

		[SerializeField]
		private float fadeOutDuration;

		[SerializeField]
		private Color defaultFlashColor;

		[SerializeField]
		[Range(0f, 1f)]
		private float minFlashAlpha;

		[SerializeField]
		[Range(0f, 1f)]
		private float maxFlashAlpha;

		[SerializeField]
		private float flashInDuration;

		[SerializeField]
		private float flashOutDuration;

		private readonly List<VignetteSource> sources;

		private Tween flashTween;

		private bool isFlashing;

		private bool isFadingOut;

		private Color SustainedColor => default;

		private float SustainedAlpha => 0f;

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public bool IsShownBy(Object source)
		{
			return false;
		}

		public void Show(Object source)
		{
		}

		public void Show(Object source, Color color)
		{
		}

		public void Hide(Object source)
		{
		}

		public void HideAll()
		{
		}

		public void Flash(float intensity)
		{
		}

		public void Flash(Color color, float intensity)
		{
		}

		private void FadeBackToSustained()
		{
		}

		private void CompleteFlash()
		{
		}

		private void KillFlash()
		{
		}

		private void RefreshSustained()
		{
		}

		private void ApplySustainedColor()
		{
		}

		private void ShowVignette()
		{
		}

		private void HideVignette()
		{
		}

		private void AddOrPromoteSource(Object source, Color color)
		{
		}

		private int IndexOf(Object source)
		{
			return 0;
		}

		private void DropDestroyedSources()
		{
		}

		private Tween FadeTo(float alpha, float duration)
		{
			return null;
		}

		private void CompleteHiding()
		{
		}
	}
}
