using GameScripts.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.ProgressBars
{
	public class HealthBar : GameObjectShower
	{
		[SerializeField]
		private SpriteRenderer fill;

		[SerializeField]
		private SpriteRenderer fallback;

		[SerializeField]
		private SpriteRenderer incomingDamage;

		[SerializeField]
		private SpriteRenderer lethalMark;

		[SerializeField]
		private TMP_Text healthText;

		private float currentFill;

		private float initialFillSizeX;

		private float incomingDamageAmount;

		private float incomingDamageMaxHealth;

		private Coroutine animation;

		private const float FallbackDurationDown = 0.4f;

		private const float FallbackDurationUp = 0.15f;

		private const float IncomingDamagePulseDuration = 0.55f;

		private const float IncomingDamagePulseAlpha = 0.45f;

		private static readonly Color IncomingDamageColor;

		public bool IsIncomingDamageShown { get; private set; }

		protected override void Awake()
		{
		}

		protected override void Initialize()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void UpdateFillAnimated(float toNormalizedValue)
		{
		}

		public void UpdateFillNow(float toNormalizedValue)
		{
		}

		public void UpdateHealthText(float currentHealth)
		{
		}

		public void ShowIncomingDamage(float amount, float maxHealth)
		{
		}

		public void HideIncomingDamage()
		{
		}

		private void RefreshIncomingDamage()
		{
		}

		private void PulseIncomingDamage()
		{
		}

		private void UpdateFill(SpriteRenderer fill, float normalizedValue)
		{
		}

		private void UpdateSegment(SpriteRenderer segment, float normalizedStart, float normalizedEnd)
		{
		}

		private void SetFallbackColor(Color color)
		{
		}
	}
}
