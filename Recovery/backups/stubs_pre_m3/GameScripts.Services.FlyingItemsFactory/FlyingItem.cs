using System;
using System.Runtime.CompilerServices;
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
		protected float moveUpDistance;

		[SerializeField]
		protected float duration;

		[SerializeField]
		protected float finalScale;

		[SerializeField]
		[Range(0f, 1f)]
		[Tooltip("Example: 0 - immediate start, 0.5 - starts in the middle of animation.")]
		protected float fadingStartOffset;

		[CompilerGenerated]
		private Action m_OnDestroyed;

		[CompilerGenerated]
		private static Action<FlyingItem> m_OnDestroyedGlobal;

		public event Action OnDestroyed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<FlyingItem> OnDestroyedGlobal
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public abstract void Play(Vector3 position);

		public abstract void Play(Vector3 fromPosition, Vector3 toPosition);

		public virtual void Play(Vector3 position, Price price)
		{
		}

		public virtual void Play(Vector3 fromPosition, Vector3 toPosition, Price price)
		{
		}

		public void Play(Vector3 position, string text)
		{
		}

		public void Play(Vector3 position, string text, Color color)
		{
		}

		public void Play(Vector3 position, string text, Color color, float duration)
		{
		}

		protected virtual void SetText(string text)
		{
		}

		protected virtual void SetTextColor(Color color)
		{
		}

		protected virtual void SetDuration(float duration)
		{
		}

		protected virtual void SetPrice(Price price)
		{
		}

		private void OnDestroy()
		{
		}

		public void SetTextSize(float size)
		{
		}

		public abstract void SetIcon(Sprite icon);
	}
}
