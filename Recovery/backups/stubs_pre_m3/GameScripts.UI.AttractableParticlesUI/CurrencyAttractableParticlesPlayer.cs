using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.UI.AttractableParticlesUI
{
	public class CurrencyAttractableParticlesPlayer : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private AttractableParticlesSystemUI attractableParticlesSystemPrefab;

		private IUIService uiFactory;

		private CurrenciesConfig currenciesConfig;

		private readonly Dictionary<CurrencyId, AttractableParticlesSystemUI> attractableParticlesSystems;

		public AttractableParticlesSystemUI GetAttractableParticlesSystem(CurrencyId currencyId)
		{
			return null;
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUIService uiFactory)
		{
		}

		private void Start()
		{
		}

		private void PrewarmParticlesSystems()
		{
		}

		private AttractableParticlesSystemUI SpawnParticlesSystem(CurrencyId currencyId)
		{
			return null;
		}

		private void AttractToCurrencyView(AttractableParticlesSystemUI particlesSystem, CurrencyId currencyId)
		{
		}
	}
}
