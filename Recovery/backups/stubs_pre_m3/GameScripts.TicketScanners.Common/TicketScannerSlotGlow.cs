using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameScripts.TicketScanners.Common
{
	[RequireComponent(typeof(Renderer))]
	public class TicketScannerSlotGlow : MonoBehaviour
	{
		private static readonly int BaseColorId;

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
		private float flareDuration;

		[SerializeField]
		private float switchDuration;

		private Renderer glowRenderer;

		private MaterialPropertyBlock glowProperties;

		private Color currentColor;

		private Tween fade;

		public bool IsOpen { get; private set; }

		private Color SteadyColor => default;

		private Renderer GlowRenderer => null;

		private MaterialPropertyBlock GlowProperties => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Open()
		{
		}

		public void Close()
		{
		}

		public void Pulse()
		{
		}

		private void FadeTo(Color color, float duration)
		{
		}

		private void ApplyColor(Color color)
		{
		}
	}
}
