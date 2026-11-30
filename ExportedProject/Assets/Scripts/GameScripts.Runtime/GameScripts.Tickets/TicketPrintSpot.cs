using DG.Tweening;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(MeshRenderer))]
	public class TicketPrintSpot : MonoBehaviour
	{
		private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

		[SerializeField]
		private MeshRenderer glowRenderer;

		[SerializeField]
		private Color fadedTint = new Color(0.5f, 0.5f, 0.5f, 1f); // [recovered:inferred] static colour at 182F53970 unknown

		[SerializeField]
		private float fadeDuration = 0.35f;

		[SerializeField]
		private float highlightPunch = 0.3f;

		[SerializeField]
		private float highlightPunchDuration = 0.45f;

		[SerializeField]
		private float streakGlowRiseDuration = 0.12f;

		[SerializeField]
		private float streakGlowHoldDuration = 0.3f;

		[SerializeField]
		private float streakGlowFadeDuration = 0.9f;

		private MeshRenderer symbolRenderer;

		private MaterialPropertyBlock symbolProperties;

		private MaterialPropertyBlock glowProperties;

		private Color glowColor;

		private float glowOpacity;

		private Tween fade;

		private Tween glow;

		private Tween punch;

		public TicketTierId Symbol { get; private set; }

		// [recovered]
		private MeshRenderer SymbolRenderer
		{
			get
			{
				if ((bool)symbolRenderer)
				{
					return symbolRenderer;
				}
				return symbolRenderer = GetComponent<MeshRenderer>();
			}
		}

		// [recovered]
		private MaterialPropertyBlock SymbolProperties => symbolProperties ?? (symbolProperties = new MaterialPropertyBlock());

		// [recovered]
		private MaterialPropertyBlock GlowProperties => glowProperties ?? (glowProperties = new MaterialPropertyBlock());

		// [recovered]
		private void OnDestroy()
		{
			if (fade != null)
			{
				fade.Kill();
			}
			if (glow != null)
			{
				glow.Kill();
			}
			if (punch != null)
			{
				punch.Kill();
			}
		}

		// [recovered] base colour constant read as white [recovered:inferred]
		public void Print(TicketTierId symbol, Texture2D texture)
		{
			Symbol = symbol;
			if (glow != null)
			{
				glow.Kill();
			}
			ApplyGlowOpacity(0f);
			glowRenderer.enabled = false;
			SymbolRenderer.GetPropertyBlock(SymbolProperties);
			SymbolProperties.SetTexture(BaseMapId, texture);
			SymbolProperties.SetColor(BaseColorId, Color.white);
			SymbolRenderer.SetPropertyBlock(SymbolProperties);
		}

		// [recovered] spot quad corners mapped into foil space
		public Rect GetFoilRect(ScratchSurface surface)
		{
			Vector2 a = surface.ToFoilPoint(base.transform.TransformPoint(-0.5f, -0.5f, 0f));
			Vector2 b = surface.ToFoilPoint(base.transform.TransformPoint(0.5f, 0.5f, 0f));
			return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
		}

		// [recovered] punch vector = localScale * highlightPunch [recovered:inferred]
		public void Highlight(Color color)
		{
			ShowGlow(color);
			glow = TweenGlow(1f, fadeDuration);
			if (punch != null)
			{
				punch.Kill(complete: true);
			}
			punch = base.transform.DOPunchScale(base.transform.localScale * highlightPunch, highlightPunchDuration, 1).SetLink(base.gameObject);
		}

		// [recovered] rise/fade eases unresolved (default) [recovered:inferred]
		public void PulseGlow(Color color, float peak)
		{
			ShowGlow(color);
			glow = DOTween.Sequence().Append(TweenGlow(peak, streakGlowRiseDuration)).AppendInterval(streakGlowHoldDuration).Append(TweenGlow(0f, streakGlowFadeDuration))
				.OnComplete(HideGlowNow)
				.SetLink(base.gameObject);
		}

		// [recovered]
		public void Fade()
		{
			if (fade != null)
			{
				fade.Kill();
			}
			fade = DOVirtual.Float(0f, 1f, fadeDuration, ApplyFade).SetLink(base.gameObject);
			if (0f < glowOpacity)
			{
				if (glow != null)
				{
					glow.Kill();
				}
				glow = TweenGlow(0f, fadeDuration).OnComplete(HideGlowNow);
			}
		}

		// [recovered]
		private void ShowGlow(Color color)
		{
			if (glow != null)
			{
				glow.Kill();
			}
			glowColor = color;
			ApplyGlowOpacity(glowOpacity);
			glowRenderer.enabled = true;
		}

		// [recovered]
		private void HideGlowNow()
		{
			if (glow != null)
			{
				glow.Kill();
			}
			ApplyGlowOpacity(0f);
			glowRenderer.enabled = false;
		}

		// [recovered]
		private Tween TweenGlow(float opacity, float duration)
		{
			return DOTween.To(() => glowOpacity, ApplyGlowOpacity, opacity, duration).SetLink(base.gameObject);
		}

		// [recovered] glow colour with alpha = opacity [recovered:inferred]
		private void ApplyGlowOpacity(float opacity)
		{
			glowOpacity = opacity;
			glowRenderer.GetPropertyBlock(GlowProperties);
			GlowProperties.SetColor(BaseColorId, new Color(glowColor.r, glowColor.g, glowColor.b, opacity));
			glowRenderer.SetPropertyBlock(GlowProperties);
		}

		// [recovered] white -> fadedTint [recovered:inferred]
		private void ApplyFade(float progress)
		{
			SymbolRenderer.GetPropertyBlock(SymbolProperties);
			SymbolProperties.SetColor(BaseColorId, Color.Lerp(Color.white, fadedTint, progress));
			SymbolRenderer.SetPropertyBlock(SymbolProperties);
		}
	}
}
