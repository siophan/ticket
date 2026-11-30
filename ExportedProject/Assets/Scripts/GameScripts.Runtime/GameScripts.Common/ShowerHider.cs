using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameScripts.Common
{
	public abstract class ShowerHider : MonoBehaviour
	{
		[SerializeField]
		protected bool hideOnAwake;

		[FormerlySerializedAs("showAlwaysFromZero")]
		[SerializeField]
		protected bool showAlwaysFromInitialValue;

		[SerializeField]
		protected float defaultDuration = 0.2f;

		protected string tweenId;

		private bool isInitialized;

		public bool IsShown { get; private set; }

		public float Duration => defaultDuration;

		public event Action OnShown;

		public event Action OnHidden;

		// [recovered]
		protected virtual void Awake()
		{
			if (!isInitialized)
			{
				Initialize();
			}
		}

		// [recovered]
		protected virtual void OnDestroy()
		{
			DOTween.Kill(tweenId);
		}

		// [recovered]
		protected virtual void Initialize()
		{
			isInitialized = true;
			tweenId = GetEntityId().ToString();
			if (hideOnAwake)
			{
				HideNow();
			}
		}

		// [recovered]
		public void TryInitialize()
		{
			if (!isInitialized)
			{
				Initialize();
			}
		}

		// [recovered]
		public void Show()
		{
			Show(defaultDuration);
		}

		// [recovered]
		public void Hide()
		{
			Hide(defaultDuration);
		}

		// [recovered]
		public virtual void Show(float duration)
		{
			if (!isInitialized)
			{
				Initialize();
			}
			IsShown = true;
			this.OnShown?.Invoke();
		}

		// [recovered]
		public virtual void Hide(float duration)
		{
			if (!isInitialized)
			{
				Initialize();
			}
			IsShown = false;
			this.OnHidden?.Invoke();
		}

		// [recovered]
		public virtual void ShowNow()
		{
			if (!isInitialized)
			{
				Initialize();
			}
			IsShown = true;
			this.OnShown?.Invoke();
		}

		// [recovered]
		public virtual void HideNow()
		{
			if (!isInitialized)
			{
				Initialize();
			}
			IsShown = false;
			this.OnHidden?.Invoke();
		}
	}
}
