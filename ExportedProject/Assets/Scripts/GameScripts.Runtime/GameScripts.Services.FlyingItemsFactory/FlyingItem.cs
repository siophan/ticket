using System;
using GameScripts.Currency.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory
{
	public abstract class FlyingItem : MonoBehaviour
	{
		[Header("ScoreText Settings")]
		[SerializeField]
		protected TMP_Text textField;

		[SerializeField]
		protected float moveUpDistance = 2f;

		[SerializeField]
		protected float duration = 0.5f;

		[SerializeField]
		protected float finalScale = 0.5f;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("Example: 0 - immediate start, 0.5 - starts in the middle of animation.")]
		protected float fadingStartOffset = 0.5f;

		// [recovered]
		public event Action OnDestroyed;

		// [recovered]
		public static event Action<FlyingItem> OnDestroyedGlobal;

		public abstract void Play(Vector3 position);

		public abstract void Play(Vector3 fromPosition, Vector3 toPosition);

		public virtual void Play(Vector3 position, Price price)
		{
			// [recovered]
			SetPrice(price);
			Play(position);
		}

		public virtual void Play(Vector3 fromPosition, Vector3 toPosition, Price price)
		{
			// [recovered]
			SetPrice(price);
			Play(fromPosition, toPosition);
		}

		public void Play(Vector3 position, string text)
		{
			// [recovered]
			SetText(text);
			Play(position);
		}

		public void Play(Vector3 position, string text, Color color)
		{
			// [recovered]
			SetText(text);
			SetTextColor(color);
			Play(position);
		}

		public void Play(Vector3 position, string text, Color color, float duration)
		{
			// [recovered]
			SetText(text);
			SetTextColor(color);
			SetDuration(duration);
			Play(position);
		}

		protected virtual void SetText(string text)
		{
			// [recovered]
			if ((bool)textField)
			{
				textField.text = text;
			}
		}

		protected virtual void SetTextColor(Color color)
		{
			// [recovered]
			if ((bool)textField)
			{
				textField.color = color;
			}
		}

		protected virtual void SetDuration(float duration)
		{
			// [recovered]
			this.duration = duration;
		}

		protected virtual void SetPrice(Price price)
		{
			// [recovered:inferred] Cpp2IL body unreadable; base shows the price as plain text
			SetText(price.ToString());
		}

		private void OnDestroy()
		{
			// [recovered]
			OnDestroyed?.Invoke();
			OnDestroyedGlobal?.Invoke(this);
		}

		public void SetTextSize(float size)
		{
			// [recovered]
			if ((bool)textField)
			{
				textField.fontSize = size;
			}
		}

		public abstract void SetIcon(Sprite icon);
	}
}
