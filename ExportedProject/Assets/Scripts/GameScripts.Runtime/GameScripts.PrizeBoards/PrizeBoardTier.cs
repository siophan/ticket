using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace GameScripts.PrizeBoards
{
	public class PrizeBoardTier : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TicketTierId tierId;

		[SerializeField]
		private TMP_Text nameText;

		[SerializeField]
		private RawImage symbol;

		[SerializeField]
		private TMP_Text prizeText;

		[SerializeField]
		private TMP_Text chanceText;

		[SerializeField]
		private LocalizedString chanceFormat = new LocalizedString(); // [recovered] initializer from .ctor

		private TicketTiersConfig tiersConfig;

		private LadyLuckConfig ladyLuckConfig;

		private IUpgradesService upgradesService;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUpgradesService upgradesService)
		{
			tiersConfig = configsProvider.GetConfig<TicketTiersConfig>();
			ladyLuckConfig = configsProvider.GetConfig<LadyLuckConfig>();
			this.upgradesService = upgradesService;
		}

		// [recovered]
		private void Start()
		{
			Fill(tiersConfig, GetLuck(), GetLowestTier());
			upgradesService.OnPurchased += OnUpgradePurchased;
			LocalizationSettings.SelectedLocaleChanged += ShowInLanguage;
		}

		// [recovered]
		private void OnDestroy()
		{
			upgradesService.OnPurchased -= OnUpgradePurchased;
			LocalizationSettings.SelectedLocaleChanged -= ShowInLanguage;
		}

		// [recovered]
		private void ShowInLanguage(Locale language)
		{
			Fill(tiersConfig, GetLuck(), GetLowestTier());
		}

		// [recovered]
		private void OnUpgradePurchased(UpgradeRank rank)
		{
			ShowChance(tiersConfig, GetLuck(), GetLowestTier());
		}

		// [recovered]
		private float GetLuck()
		{
			return upgradesService.GetValue(UpgradeId.Luck, 0f);
		}

		// [recovered]
		private TicketTierId GetLowestTier()
		{
			if (upgradesService.GetLevel(UpgradeId.LadyLuck) <= 0)
			{
				return TicketTierId.Common;
			}
			return ladyLuckConfig.LowestTier;
		}

		// [recovered]
		private void Fill(TicketTiersConfig config, float luck, TicketTierId lowestTier)
		{
			TicketTiersConfig.TicketTierConfig tierConfig = config.GetConfig(tierId);
			nameText.text = tierConfig.DisplayName.GetLocalizedString();
			nameText.color = tierConfig.Color;
			symbol.texture = tierConfig.Symbol;
			prizeText.text = tierConfig.Payout.ToSingleLineString();
			ShowChance(config, luck, lowestTier);
		}

		// [recovered]
		private void ShowChance(TicketTiersConfig config, float luck, TicketTierId lowestTier)
		{
			float chance = config.GetChance(tierId, luck, lowestTier);
			chanceText.text = chanceFormat.GetLocalizedString(chance * 100f);
		}
	}
}
