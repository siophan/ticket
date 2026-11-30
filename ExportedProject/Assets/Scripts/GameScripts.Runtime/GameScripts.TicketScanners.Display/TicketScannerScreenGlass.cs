using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerScreenGlass : MonoBehaviour
	{
		[Serializable]
		private class GlassLayer
		{
			[field: SerializeField]
			public Image Image { get; private set; }

			[field: SerializeField]
			public float TierBrightness { get; private set; } = 1f; // [recovered]
		}

		[SerializeField]
		private GlassLayer[] layers = Array.Empty<GlassLayer>(); // [recovered]

		[SerializeField]
		private float fadeDuration = 0.25f; // [recovered]

		private Color[] idleColors;

		private Sequence fade;

		// [recovered]
		private void OnDestroy()
		{
			fade?.Kill();
		}

		// [recovered] each layer fades to the tier color scaled by its brightness, keeping its idle alpha.
		public void ShowTier(Color tierColor)
		{
			CaptureIdleColors();
			StartFade();
			for (int i = 0; i < layers.Length; i++)
			{
				GlassLayer layer = layers[i];
				float brightness = layer.TierBrightness;
				Color target = new Color(tierColor.r * brightness, tierColor.g * brightness, tierColor.b * brightness, idleColors[i].a);
				fade.Join(layer.Image.DOColor(target, fadeDuration));
			}
		}

		// [recovered]
		public void ShowIdle()
		{
			CaptureIdleColors();
			StartFade();
			for (int i = 0; i < layers.Length; i++)
			{
				fade.Join(layers[i].Image.DOColor(idleColors[i], fadeDuration));
			}
		}

		// [recovered]
		private void StartFade()
		{
			fade?.Kill();
			fade = DOTween.Sequence().SetLink(gameObject);
		}

		// [recovered]
		private void CaptureIdleColors()
		{
			if (idleColors != null)
			{
				return;
			}
			idleColors = new Color[layers.Length];
			for (int i = 0; i < layers.Length; i++)
			{
				idleColors[i] = layers[i].Image.color;
			}
		}
	}
}
