using System;
using GameScripts.UI.ProgressBars;
using UnityEngine;

namespace GameScripts.Common
{
	[DisallowMultipleComponent]
	public abstract class Health : MonoBehaviour
	{
		[SerializeField]
		private HealthBar healthBar;

		public abstract float MaxHealth { get; }

		public float CurrentHealth { get; private set; }

		public ReactiveBool IsAlive { get; } = new ReactiveBool(true);

		// [recovered]
		public float NormalizedHealth => MaxHealth > 0f ? CurrentHealth / MaxHealth : 0f;

		public HealthBar HealthBar => healthBar;

		public event Action<float> OnHealthChanged;

		public event Action<float> OnDamaged;

		public event Action OnDied;

		// [recovered]
		private void Start()
		{
			if (CurrentHealth > 0f)
			{
				return;
			}
			if (IsAlive)
			{
				ResetHealth();
			}
		}

		// [recovered]
		public void ResetHealth()
		{
			CurrentHealth = MaxHealth;
			UpdateHealthBar();
			IsAlive.Value = true;
			this.OnHealthChanged?.Invoke(CurrentHealth);
		}

		// [recovered]
		public void TakeDamage(float amount)
		{
			if (!IsAlive || !(amount > 0f))
			{
				return;
			}
			float damage = Mathf.Min(CurrentHealth, amount);
			CurrentHealth -= damage;
			UpdateHealthBar();
			this.OnHealthChanged?.Invoke(CurrentHealth);
			this.OnDamaged?.Invoke(damage);
			if (!(CurrentHealth > 0f))
			{
				Die();
			}
		}

		// [recovered]
		public void Heal(float amount)
		{
			if (IsAlive && amount > 0f)
			{
				CurrentHealth = Mathf.Min(amount + CurrentHealth, MaxHealth);
				UpdateHealthBar();
				this.OnHealthChanged?.Invoke(CurrentHealth);
			}
		}

		// [recovered]
		private void Die()
		{
			IsAlive.Value = false;
			if ((bool)healthBar)
			{
				healthBar.Hide();
			}
			this.OnDied?.Invoke();
		}

		// [recovered]
		private void UpdateHealthBar()
		{
			if ((bool)healthBar)
			{
				healthBar.Show();
				healthBar.UpdateFillAnimated(NormalizedHealth);
				healthBar.UpdateHealthText(CurrentHealth);
			}
		}
	}
}
