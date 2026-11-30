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
			public float TierBrightness { get; private set; }
		}

		[SerializeField]
		private GlassLayer[] layers;

		[SerializeField]
		private float fadeDuration;

		private Color[] idleColors;

		private Sequence fade;

		private void OnDestroy()
		{
		}

		public void ShowTier(Color tierColor)
		{
		}

		public void ShowIdle()
		{
		}

		private void StartFade()
		{
		}

		private void CaptureIdleColors()
		{
		}
	}
}
