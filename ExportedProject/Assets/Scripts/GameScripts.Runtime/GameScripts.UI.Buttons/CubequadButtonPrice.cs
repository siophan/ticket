using System;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Currency.AdaptivePriceView;
using GameScripts.Currency.Common;
using GameScripts.Services.CurrencyService;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class CubequadButtonPrice : CubequadButton, IInjectable
	{
		[Header("CubequadButtonPrice")]
		[SerializeField]
		protected AdaptivePriceView priceView;

		private ICurrencyService currencyService;

		[CompilerGenerated]
		private Action m_OnBecameActive;

		public Price CurrentPrice { get; private set; }

		public bool IsDeactivatedForced { get; set; }

		public bool CanBeBought => currencyService.GetBalance() >= CurrentPrice; // [recovered] (interface slot 4 = GetBalance)

		public bool IsPriceSet => CurrentPrice != null; // [recovered]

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

		[Inject]
		private void Construct(ICurrencyService currencyService)
		{
			// [recovered]
			this.currencyService = currencyService;
		}

		public void SetPrice(Price price)
		{
			// [recovered]
			CurrentPrice = price;
			priceView.FillNoIcon(price);
			UpdateInteractivity();
		}

		public void SetText(string text)
		{
			// [recovered]
			priceView.Fill(text);
		}

		public void SubtractCurrentPrice()
		{
			// [recovered] (interface slot 12 = ReduceBalance(Price))
			currencyService.ReduceBalance(CurrentPrice);
		}

		protected override void OnEnable()
		{
			// [recovered]
			base.OnEnable();
			SignEvents();
			UpdateInteractivity();
		}

		protected override void OnDisable()
		{
			// [recovered]
			base.OnDisable();
			RemoveEvents();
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
			GameScripts.Currency.Common.Currency.OnCurrencyChanged += CurrencyMediatorOnCurrencyChanged;
		}

		private void RemoveEvents()
		{
			// [recovered]
			GameScripts.Currency.Common.Currency.OnCurrencyChanged -= CurrencyMediatorOnCurrencyChanged;
		}

		private void CurrencyMediatorOnCurrencyChanged(GameScripts.Currency.Common.Currency currency)
		{
			// [recovered]
			UpdateInteractivity();
		}

		protected virtual void UpdateInteractivity()
		{
			// [recovered]
			if (CurrentPrice == null || IsDeactivatedForced)
			{
				return;
			}
			if (!CanBeBought)
			{
				priceView.SetTextColor(new Color(1f, 0.4f, 0.4f, 1f));
				Deactivate();
				return;
			}
			Activate();
			priceView.SetTextColor(new Color(1f, 1f, 1f, 1f));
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

		protected override void Down()
		{
			// [recovered]
			if (!IsDeactivatedForced && CanBeBought)
			{
				base.Down();
			}
		}

		protected override void Up()
		{
			// [recovered]
			if (!IsDeactivatedForced && CanBeBought)
			{
				base.Up();
			}
		}

		protected override void FailedUp()
		{
			// [recovered]
			if (!IsDeactivatedForced && CanBeBought)
			{
				base.FailedUp();
			}
		}
	}
}
