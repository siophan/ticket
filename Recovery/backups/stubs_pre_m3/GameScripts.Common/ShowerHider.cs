using System;
using System.Runtime.CompilerServices;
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
		protected float defaultDuration;

		protected string tweenId;

		private bool isInitialized;

		[CompilerGenerated]
		private Action m_OnShown;

		[CompilerGenerated]
		private Action m_OnHidden;

		public bool IsShown { get; private set; }

		public float Duration => 0f;

		public event Action OnShown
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

		public event Action OnHidden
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

		protected virtual void Awake()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void Initialize()
		{
		}

		public void TryInitialize()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public virtual void Show(float duration)
		{
		}

		public virtual void Hide(float duration)
		{
		}

		public virtual void ShowNow()
		{
		}

		public virtual void HideNow()
		{
		}
	}
}
