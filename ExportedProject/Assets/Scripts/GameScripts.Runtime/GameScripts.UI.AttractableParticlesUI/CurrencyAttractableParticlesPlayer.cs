using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.AssetsProvider;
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

		private readonly Dictionary<CurrencyId, AttractableParticlesSystemUI> attractableParticlesSystems = new Dictionary<CurrencyId, AttractableParticlesSystemUI>(); // [recovered] ctor

		public AttractableParticlesSystemUI GetAttractableParticlesSystem(CurrencyId currencyId)
		{
			// [recovered] (SpawnParticlesSystem inlined)
			if (attractableParticlesSystems.TryGetValue(currencyId, out AttractableParticlesSystemUI particlesSystem))
			{
				return particlesSystem;
			}
			return SpawnParticlesSystem(currencyId);
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUIService uiFactory)
		{
			// [recovered]
			this.uiFactory = uiFactory;
			currenciesConfig = configsProvider.GetConfig<CurrenciesConfig>();
		}

		private void Start()
		{
			// [recovered]
			PrewarmParticlesSystems();
		}

		private void PrewarmParticlesSystems()
		{
			// [recovered] (IUIService slot 7 = HUD)
			if (!uiFactory.HUD)
			{
				return;
			}
			foreach (CurrencyId currencyId in Enum.GetValues(typeof(CurrencyId)))
			{
				if (!attractableParticlesSystems.TryGetValue(currencyId, out _))
				{
					SpawnParticlesSystem(currencyId);
				}
			}
		}

		private AttractableParticlesSystemUI SpawnParticlesSystem(CurrencyId currencyId)
		{
			// [recovered] (SetIcons/SetVibrations inlined)
			AttractableParticlesSystemUI particlesSystem = AssetsProvider.Instantiate(attractableParticlesSystemPrefab, transform);
			particlesSystem.SetIcons(currenciesConfig.GetConfig(currencyId).Icon);
			particlesSystem.SetVibrations(true);
			AttractToCurrencyView(particlesSystem, currencyId);
			attractableParticlesSystems.Add(currencyId, particlesSystem);
			return particlesSystem;
		}

		private void AttractToCurrencyView(AttractableParticlesSystemUI particlesSystem, CurrencyId currencyId)
		{
			// [recovered] (IUIService slot 7 = HUD; SetAttractor inlined)
			CurrencyView currencyView = uiFactory.HUD ? uiFactory.HUD.GetCurrencyView(currencyId) : null;
			if ((bool)currencyView)
			{
				particlesSystem.SetAttractor(currencyView.Icon.rectTransform);
				particlesSystem.OnParticleAttracted += currencyView.PlayIconCatchAnimation;
			}
			else
			{
				particlesSystem.SetAttractor(transform as RectTransform);
			}
		}
	}
}
