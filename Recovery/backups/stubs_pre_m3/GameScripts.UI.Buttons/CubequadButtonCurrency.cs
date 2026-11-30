using System;
using System.Runtime.CompilerServices;
using GameScripts.Currency.Common;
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

		public bool CanBeBought => false;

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

		public void Initialize(GameScripts.Currency.Common.Currency currency, ulong price)
		{
		}

		public void SetCurrency(GameScripts.Currency.Common.Currency currency)
		{
		}

		public void SetPrice(ulong price)
		{
		}

		public void ApplyCurrentPrice()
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

		private void OnCurrencyChanged(ulong changeAmount)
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
	}
}
