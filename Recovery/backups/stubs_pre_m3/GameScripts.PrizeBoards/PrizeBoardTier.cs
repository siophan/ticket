using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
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
		private LocalizedString chanceFormat;

		private TicketTiersConfig tiersConfig;

		private LadyLuckConfig ladyLuckConfig;

		private IUpgradesService upgradesService;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUpgradesService upgradesService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void ShowInLanguage(Locale language)
		{
		}

		private void OnUpgradePurchased(UpgradeRank rank)
		{
		}

		private float GetLuck()
		{
			return 0f;
		}

		private TicketTierId GetLowestTier()
		{
			return TicketTierId.Common;
		}

		private void Fill(TicketTiersConfig config, float luck, TicketTierId lowestTier)
		{
		}

		private void ShowChance(TicketTiersConfig config, float luck, TicketTierId lowestTier)
		{
		}
	}
}
