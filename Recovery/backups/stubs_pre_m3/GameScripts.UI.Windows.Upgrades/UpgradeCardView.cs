using System.Collections.Generic;
using System.Text;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeCardView : UIPanel, IInjectable
	{
		[SerializeField]
		private TMP_Text title;

		[SerializeField]
		private TMP_Text effectLine;

		[SerializeField]
		private TMP_Text message;

		[SerializeField]
		private TMP_Text footer;

		[SerializeField]
		private LocalizedString buyFormat;

		[SerializeField]
		private LocalizedString ownedText;

		[SerializeField]
		private LocalizedString needsFormat;

		[SerializeField]
		private LocalizedString needsSeparator;

		[SerializeField]
		private LocalizedString notForSaleText;

		[SerializeField]
		private LocalizedString fullGameText;

		[SerializeField]
		private Color shortPriceColor;

		private readonly List<UpgradeRank> missingRequirements;

		private readonly StringBuilder requirementTitles;

		private IUpgradesService upgradesService;

		private UpgradesConfig config;

		private RectTransform rectTransform;

		private UpgradeRank shownRank;

		private bool isPriceShown;

		private bool isShownPriceCovered;

		public RectTransform RectTransform => null;

		[Inject]
		private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
		}

		public void ShowNode(UpgradeRank rank)
		{
		}

		public void ShowBoardRoot()
		{
		}

		public void RefreshPrice()
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		private void Show(UpgradeCardConfig card, string effect, string footerText)
		{
		}

		private string GetFooter(UpgradeRank rank, UpgradeRankConfig rankConfig, UpgradeRankState state)
		{
			return null;
		}

		private float GetShownValue(UpgradeRankConfig rankConfig)
		{
			return 0f;
		}

		private string GetPrice(UpgradeRank rank, UpgradeRankConfig rankConfig)
		{
			return null;
		}

		private string GetMissingRequirementTitles(UpgradeRank rank)
		{
			return null;
		}
	}
}
