using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Utilities.Extensions;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Currency.Common
{
	public class CurrencyView : MonoBehaviour
	{
		[SerializeField]
		protected TextMeshProUGUI textField;

		[SerializeField]
		protected Image icon;

		[SerializeField]
		protected ParticleSystem effect;

		[SerializeField]
		private float iconCatchScale = 1.25f;

		[SerializeField]
		[Unit(Units.Second)]
		private float iconCatchDuration = 0.5f;

		private Coroutine textAnimation;

		private ulong currentAmount;

		private Tween popupAnimation;

		[field: SerializeField]
		public float AnimationTime { get; private set; } = 0.5f;

		// [recovered]
		public Image Icon => icon;

		// [recovered]
		public void SetIcon(Sprite icon)
		{
			this.icon.sprite = icon;
		}

		// [recovered]
		public void ShowIcon()
		{
			icon.enabled = true;
		}

		// [recovered]
		public void HideIcon()
		{
			icon.enabled = false;
		}

		// [recovered]
		public void SetText(string text)
		{
			textField.text = text;
		}

		// [recovered]
		public void SetText(ulong amount)
		{
			currentAmount = amount;
			textField.text = TextExtensions.GetNumberWithAbbreviation(amount);
		}

		// [recovered]
		public void SetTextAnimated(ulong amount)
		{
			StopTextAnimation();
			textAnimation = StartCoroutine(TextAnimation(amount, AnimationTime));
			currentAmount = amount;
		}

		// [recovered]
		public void SetText(ulong value, float duration, Action onComplete = null)
		{
			StopTextAnimation();
			textAnimation = StartCoroutine(TextAnimation(value, duration, onComplete));
			currentAmount = value;
		}

		// [recovered]
		public void PlayPopupAnimation()
		{
			if (base.gameObject.activeInHierarchy)
			{
				if (popupAnimation != null)
				{
					popupAnimation.Kill();
				}
				popupAnimation = icon.transform.DOPopupAnimation(0.2f, 1.35f);
				if ((object)effect != null)
				{
					effect.Play();
				}
			}
		}

		// [recovered:inferred] unresolved generic DOTween calls read as SetUpdate(true)/SetLink/SetEase; ease values unknown, left at default
		public void PlayIconCatchAnimation()
		{
			if (base.gameObject.activeInHierarchy)
			{
				if (popupAnimation != null)
				{
					popupAnimation.Kill();
				}
				Sequence sequence = DOTween.Sequence().SetUpdate(true).SetLink(icon.gameObject);
				sequence.Append(icon.transform.DOScale(iconCatchScale, iconCatchDuration * 0.15f));
				sequence.Append(icon.transform.DOScale(1f, iconCatchDuration * 0.85f));
				popupAnimation = sequence;
				if ((bool)effect)
				{
					effect.Play();
				}
			}
		}

		// [recovered]
		private void StopTextAnimation()
		{
			if (textAnimation != null)
			{
				StopCoroutine(textAnimation);
				textAnimation = null;
			}
		}

		// [recovered] (lerp/round helper calls unresolved: double lerp + Math.Round [recovered:inferred])
		private IEnumerator TextAnimation(ulong value, float duration, Action onComplete = null)
		{
			ulong startingValue = currentAmount;
			float currentTime = 0f;
			if (0f > duration)
			{
				duration = AnimationTime;
			}
			while (!(duration < currentTime))
			{
				if (!textField.isActiveAndEnabled)
				{
					SetText(value);
					break;
				}
				currentTime += Time.unscaledDeltaTime;
				float t = Mathf.Clamp01(currentTime / duration);
				double shown = Math.Round((double)startingValue + ((double)value - (double)startingValue) * (double)t);
				textField.text = TextExtensions.GetNumberWithAbbreviation((ulong)(float)shown);
				yield return null;
			}
			onComplete?.Invoke();
			textAnimation = null;
		}
	}
}
