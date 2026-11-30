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

		public bool CanBeBought => false;

		public bool IsPriceSet => false;

		public event Action OnBecameActive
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

		[Inject]
		private void Construct(ICurrencyService currencyService)
		{
		}

		public void SetPrice(Price price)
		{
		}

		public void SetText(string text)
		{
		}

		public void SubtractCurrentPrice()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void SignEvents()
		{
		}

		private void RemoveEvents()
		{
		}

		private void CurrencyMediatorOnCurrencyChanged(GameScripts.Currency.Common.Currency currency)
		{
		}

		protected virtual void UpdateInteractivity()
		{
		}

		public virtual void RemoveForcedDeactivation()
		{
		}

		public virtual void DeactivateForced()
		{
		}

		protected override void Down()
		{
		}

		protected override void Up()
		{
		}

		protected override void FailedUp()
		{
		}
	}
}
