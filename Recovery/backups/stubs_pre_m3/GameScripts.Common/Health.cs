using System;
using System.Runtime.CompilerServices;
using GameScripts.UI.ProgressBars;
using UnityEngine;

namespace GameScripts.Common
{
	[DisallowMultipleComponent]
	public abstract class Health : MonoBehaviour
	{
		[SerializeField]
		private HealthBar healthBar;

		[CompilerGenerated]
		private Action<float> m_OnHealthChanged;

		[CompilerGenerated]
		private Action<float> m_OnDamaged;

		[CompilerGenerated]
		private Action m_OnDied;

		public abstract float MaxHealth { get; }

		public float CurrentHealth { get; private set; }

		public ReactiveBool IsAlive { get; }

		public float NormalizedHealth => 0f;

		public HealthBar HealthBar => null;

		public event Action<float> OnHealthChanged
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

		public event Action<float> OnDamaged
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

		public event Action OnDied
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

		private void Start()
		{
		}

		public void ResetHealth()
		{
		}

		public void TakeDamage(float amount)
		{
		}

		public void Heal(float amount)
		{
		}

		private void Die()
		{
		}

		private void UpdateHealthBar()
		{
		}
	}
}
