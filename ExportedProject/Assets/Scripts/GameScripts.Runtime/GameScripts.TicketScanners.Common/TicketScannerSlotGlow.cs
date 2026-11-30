using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameScripts.TicketScanners.Common
{
	[RequireComponent(typeof(Renderer))]
	public class TicketScannerSlotGlow : MonoBehaviour
	{
		private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // [recovered]

		// Default colors were constants loaded from data (values not visible in Cpp2IL); serialized values override them.
		[SerializeField]
		[ColorUsage(true, true)]
		[FormerlySerializedAs("idleColor")]
		private Color openColor;

		[SerializeField]
		[ColorUsage(true, true)]
		private Color closedColor;

		[SerializeField]
		[ColorUsage(true, true)]
		private Color flareColor;

		[SerializeField]
		private float flareDuration = 0.35f; // [recovered]

		[SerializeField]
		private float switchDuration = 0.25f; // [recovered]

		private Renderer glowRenderer;

		private MaterialPropertyBlock glowProperties;

		private Color currentColor;

		private Tween fade;

		public bool IsOpen { get; private set; } = true; // [recovered]

		private Color SteadyColor => IsOpen ? openColor : closedColor; // [recovered]

		// [recovered]
		private Renderer GlowRenderer
		{
			get
			{
				if ((bool)glowRenderer)
				{
					return glowRenderer;
				}
				return glowRenderer = GetComponent<Renderer>();
			}
		}

		private MaterialPropertyBlock GlowProperties => glowProperties ??= new MaterialPropertyBlock(); // [recovered]

		// [recovered]
		private void Awake()
		{
			ApplyColor(SteadyColor);
		}

		// [recovered]
		private void OnDestroy()
		{
			fade?.Kill();
		}

		// [recovered]
		public void Open()
		{
			if (!IsOpen)
			{
				IsOpen = true;
				FadeTo(SteadyColor, switchDuration);
			}
		}

		// [recovered]
		public void Close()
		{
			if (IsOpen)
			{
				IsOpen = false;
				FadeTo(SteadyColor, switchDuration);
			}
		}

		// [recovered]
		public void Pulse()
		{
			ApplyColor(flareColor);
			FadeTo(SteadyColor, flareDuration);
		}

		// [recovered] ease argument was lost in Cpp2IL; OutQuad (DOTween default) used.
		private void FadeTo(Color color, float duration)
		{
			fade?.Kill();
			fade = DOTween.To(() => currentColor, ApplyColor, color, duration)
				.SetEase(Ease.OutQuad)
				.SetLink(gameObject);
		}

		// [recovered]
		private void ApplyColor(Color color)
		{
			currentColor = color;
			GlowRenderer.GetPropertyBlock(GlowProperties);
			GlowProperties.SetColor(BaseColorId, color);
			GlowRenderer.SetPropertyBlock(GlowProperties);
		}
	}
}
