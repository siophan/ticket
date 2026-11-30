using DG.Tweening;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(MeshRenderer))]
	public class TicketPrintSpot : MonoBehaviour
	{
		private static readonly int BaseMapId;

		private static readonly int BaseColorId;

		[SerializeField]
		private MeshRenderer glowRenderer;

		[SerializeField]
		private Color fadedTint;

		[SerializeField]
		private float fadeDuration;

		[SerializeField]
		private float highlightPunch;

		[SerializeField]
		private float highlightPunchDuration;

		[SerializeField]
		private float streakGlowRiseDuration;

		[SerializeField]
		private float streakGlowHoldDuration;

		[SerializeField]
		private float streakGlowFadeDuration;

		private MeshRenderer symbolRenderer;

		private MaterialPropertyBlock symbolProperties;

		private MaterialPropertyBlock glowProperties;

		private Color glowColor;

		private float glowOpacity;

		private Tween fade;

		private Tween glow;

		private Tween punch;

		public TicketTierId Symbol { get; private set; }

		private MeshRenderer SymbolRenderer => null;

		private MaterialPropertyBlock SymbolProperties => null;

		private MaterialPropertyBlock GlowProperties => null;

		private void OnDestroy()
		{
		}

		public void Print(TicketTierId symbol, Texture2D texture)
		{
		}

		public Rect GetFoilRect(ScratchSurface surface)
		{
			return default;
		}

		public void Highlight(Color color)
		{
		}

		public void PulseGlow(Color color, float peak)
		{
		}

		public void Fade()
		{
		}

		private void ShowGlow(Color color)
		{
		}

		private void HideGlowNow()
		{
		}

		private Tween TweenGlow(float opacity, float duration)
		{
			return null;
		}

		private void ApplyGlowOpacity(float opacity)
		{
		}

		private void ApplyFade(float progress)
		{
		}
	}
}
