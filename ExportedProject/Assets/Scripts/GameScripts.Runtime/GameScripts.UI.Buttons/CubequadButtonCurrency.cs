using System;
using System.Runtime.CompilerServices;
using GameScripts.Currency.Common;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class CubequadButtonCurrency : CubequadButton
	{
		[Header("CubequadButtonCurrency")]
		[SerializeField]
		protected TMP_Text priceTextField;

		protected GameScripts.Currency.Common.Currency currency;

		[CompilerGenerated]
		private Action m_OnBecameActive;

		public ulong CurrentPrice { get; private set; }

		public bool IsDeactivatedForced { get; protected set; }

		public bool CanBeBought => currency.Amount >= CurrentPrice; // [recovered]

		public event Action OnBecameActive
		{
			[CompilerGenerated]
			add
			{
				// [recovered]
				m_OnBecameActive = (Action)Delegate.Combine(m_OnBecameActive, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnBecameActive = (Action)Delegate.Remove(m_OnBecameActive, value);
			}
		}

		public void Initialize(GameScripts.Currency.Common.Currency currency, ulong price)
		{
			// [recovered]
			this.currency = currency;
			CurrentPrice = price;
			priceTextField.text = TextExtensions.GetNumberWithAbbreviation(price);
			UpdateInteractivity();
			RemoveEvents();
			SignEvents();
		}

		public void SetCurrency(GameScripts.Currency.Common.Currency currency)
		{
			// [recovered]
			this.currency = currency;
		}

		public void SetPrice(ulong price)
		{
			// [recovered]
			CurrentPrice = price;
			priceTextField.text = TextExtensions.GetNumberWithAbbreviation(price);
			UpdateInteractivity();
			RemoveEvents();
			SignEvents();
		}

		public void ApplyCurrentPrice()
		{
			// [recovered]
			currency.Reduce(CurrentPrice);
		}

		protected override void OnDestroy()
		{
			// [recovered]
			base.OnDestroy();
			RemoveEvents();
		}

		private void SignEvents()
		{
			// [recovered]
			currency.OnChanged += OnCurrencyChanged;
		}

		private void RemoveEvents()
		{
			// [recovered]
			if (currency != null)
			{
				currency.OnChanged -= OnCurrencyChanged;
			}
		}

		private void OnCurrencyChanged(ulong changeAmount)
		{
			// [recovered]
			UpdateInteractivity();
		}

		protected virtual void UpdateInteractivity()
		{
			// [recovered]
			if (CurrentPrice == 0 || IsDeactivatedForced)
			{
				return;
			}
			if (currency.Amount < CurrentPrice)
			{
				priceTextField.color = new Color(1f, 0.2f, 0.2f, 1f);
				Deactivate();
				return;
			}
			Activate();
			if ((bool)priceTextField)
			{
				priceTextField.color = new Color(1f, 1f, 1f, 1f);
			}
			m_OnBecameActive?.Invoke();
		}

		public virtual void RemoveForcedDeactivation()
		{
			// [recovered]
			IsDeactivatedForced = false;
			UpdateInteractivity();
		}

		public virtual void DeactivateForced()
		{
			// [recovered]
			IsDeactivatedForced = true;
			Deactivate();
		}
	}
}
