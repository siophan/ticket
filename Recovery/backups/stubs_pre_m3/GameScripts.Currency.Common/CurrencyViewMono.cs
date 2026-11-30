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

		public bool IsInitialized => false;

		public Currency Currency { get; protected set; }

		[Inject]
		private void Construct(IConfigsProvider configsProvider, ICurrencyService currencyService)
		{
		}

		protected void Awake()
		{
		}

		private void Initialize()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		private void UpdateText(ulong amount)
		{
		}

		private void PlaySpendAnimation(ulong amount)
		{
		}
	}
}
