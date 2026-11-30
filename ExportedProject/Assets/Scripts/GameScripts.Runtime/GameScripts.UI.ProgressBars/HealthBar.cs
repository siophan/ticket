using System;
using System.Collections;
using DG.Tweening;
using GameScripts.Utilities.Extensions;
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

		private float currentFill = 1f;

		private float initialFillSizeX;

		private float incomingDamageAmount;

		private float incomingDamageMaxHealth;

		private Coroutine animation;

		private const float FallbackDurationDown = 0.4f;

		private const float FallbackDurationUp = 0.15f;

		private const float IncomingDamagePulseDuration = 0.55f;

		private const float IncomingDamagePulseAlpha = 0.45f;

		private static readonly Color IncomingDamageColor = new Color(1f, 1f, 1f, 0.86f); // [recovered]

		public bool IsIncomingDamageShown { get; private set; }

		protected override void Awake() // [recovered] (base.Awake then Initialize again, as in original)
		{
			base.Awake();
			Initialize();
		}

		protected override void Initialize() // [recovered]
		{
			base.Initialize();
			initialFillSizeX = fill.size.x;
			UpdateSegment(fill, 0f, currentFill);
			UpdateSegment(fallback, 0f, currentFill);
			HideIncomingDamage();
		}

		protected override void OnDestroy() // [recovered]
		{
			base.OnDestroy();
			DOTween.Kill(incomingDamage);
		}

		public void UpdateFillAnimated(float toNormalizedValue) // [recovered]
		{
			HideIncomingDamage();
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(true);
			}
			if (animation != null)
			{
				StopCoroutine(animation);
			}
			animation = StartCoroutine(Animation());

			IEnumerator Animation()
			{
				bool isDecreasing = currentFill > toNormalizedValue;
				if (isDecreasing)
				{
					fallback.color = Color.white;
					UpdateSegment(fill, 0f, toNormalizedValue);
				}
				else
				{
					fallback.color = Color.green;
				}
				float from = currentFill;
				float currentTime = 0f;
				float duration = isDecreasing ? 0.4f : 0.15f;
				while (!(duration < currentTime))
				{
					currentTime += Time.deltaTime;
					float t = currentTime / duration;
					currentFill = MathExtensions.Denormalize(t, toNormalizedValue, currentFill);
					UpdateSegment(fallback, 0f, MathExtensions.Denormalize(t, toNormalizedValue, from));
					yield return null;
				}
				UpdateSegment(fill, 0f, toNormalizedValue);
				UpdateSegment(fallback, 0f, toNormalizedValue);
				currentFill = toNormalizedValue;
				animation = null;
				if (IsIncomingDamageShown)
				{
					RefreshIncomingDamage();
				}
			}
		}

		public void UpdateFillNow(float toNormalizedValue) // [recovered]
		{
			currentFill = toNormalizedValue;
			UpdateSegment(fill, 0f, toNormalizedValue);
			UpdateSegment(fallback, 0f, toNormalizedValue);
		}

		public void UpdateHealthText(float currentHealth) // [recovered]
		{
			healthText.text = ((int)Math.Ceiling(currentHealth)).ToString();
		}

		public void ShowIncomingDamage(float amount, float maxHealth) // [recovered]
		{
			if (0f < amount && 0f < maxHealth && gameObject.activeSelf)
			{
				incomingDamageAmount = amount;
				incomingDamageMaxHealth = maxHealth;
				IsIncomingDamageShown = true;
				RefreshIncomingDamage();
				return;
			}
			HideIncomingDamage();
		}

		public void HideIncomingDamage() // [recovered]
		{
			IsIncomingDamageShown = false;
			incomingDamageAmount = 0f;
			DOTween.Kill(incomingDamage);
			incomingDamage.gameObject.SetActive(false);
			lethalMark.gameObject.SetActive(false);
		}

		private void RefreshIncomingDamage() // [recovered]
		{
			float damage = incomingDamageAmount / incomingDamageMaxHealth;
			incomingDamage.gameObject.SetActive(true);
			float clamped = damage > currentFill ? currentFill : damage;
			UpdateSegment(incomingDamage, currentFill - clamped, currentFill);
			lethalMark.gameObject.SetActive(!(damage < currentFill));
			PulseIncomingDamage();
		}

		private void PulseIncomingDamage() // [recovered]
		{
			if (!DOTween.IsTweening(incomingDamage))
			{
				incomingDamage.color = IncomingDamageColor;
				incomingDamage.DOFade(0.45f, 0.55f).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
			}
		}

		private void UpdateFill(SpriteRenderer fill, float normalizedValue) // [recovered]
		{
			UpdateSegment(fill, 0f, normalizedValue);
		}

		private void UpdateSegment(SpriteRenderer segment, float normalizedStart, float normalizedEnd) // [recovered]
		{
			if (gameObject.activeSelf)
			{
				segment.size = new Vector2((normalizedEnd - normalizedStart) * initialFillSizeX, segment.size.y);
				Vector3 localPosition = segment.transform.localPosition;
				float width = initialFillSizeX * segment.transform.localScale.x;
				localPosition.x = ((normalizedStart + normalizedEnd) * 0.5f - 0.5f) * width;
				segment.transform.localPosition = localPosition;
			}
		}

		private void SetFallbackColor(Color color) // [recovered]
		{
			fallback.color = color;
		}
	}
}
