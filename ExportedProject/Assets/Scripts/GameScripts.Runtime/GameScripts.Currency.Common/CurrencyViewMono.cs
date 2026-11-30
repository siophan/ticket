using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.CurrencyService;
using UnityEngine;

namespace GameScripts.Currency.Common
{
	public class CurrencyViewMono : CurrencyView, IInjectable
	{
		[SerializeField]
		private CurrencyId currencyId;

		private IConfigsProvider configsProvider;

		private ICurrencyService currencyService;

		// [recovered]
		public bool IsInitialized => Currency != null;

		public Currency Currency { get; protected set; }

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, ICurrencyService currencyService)
		{
			this.currencyService = currencyService;
			this.configsProvider = configsProvider;
		}

		// [recovered]
		protected void Awake()
		{
			Currency = currencyService.GetCurrency(currencyId);
			icon.sprite = configsProvider.GetConfig<CurrenciesConfig>().GetConfig(currencyId).Icon;
		}

		// [recovered]
		private void Initialize()
		{
			Currency = currencyService.GetCurrency(currencyId);
			icon.sprite = configsProvider.GetConfig<CurrenciesConfig>().GetConfig(currencyId).Icon;
		}

		// [recovered]
		protected virtual void OnEnable()
		{
			Currency.OnChanged += UpdateText;
			Currency.OnDecrease += PlaySpendAnimation;
			SetText(Currency.Data.Amount);
		}

		// [recovered]
		protected virtual void OnDisable()
		{
			if (Currency != null)
			{
				Currency.OnChanged -= UpdateText;
				Currency.OnDecrease -= PlaySpendAnimation;
			}
		}

		// [recovered]
		private void UpdateText(ulong amount)
		{
			if (!textField.isActiveAndEnabled)
			{
				SetText(Currency.Data.Amount);
				return;
			}
			SetTextAnimated(Currency.Data.Amount);
		}

		// [recovered]
		private void PlaySpendAnimation(ulong amount)
		{
			PlayPopupAnimation();
		}
	}
}
