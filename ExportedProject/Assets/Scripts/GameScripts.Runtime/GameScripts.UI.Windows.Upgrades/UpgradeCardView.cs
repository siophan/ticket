using System.Collections.Generic;
using System.Text;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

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
		private LocalizedString buyFormat = new LocalizedString(); // [recovered]

		[SerializeField]
		private LocalizedString ownedText = new LocalizedString(); // [recovered]

		[SerializeField]
		private LocalizedString needsFormat = new LocalizedString(); // [recovered]

		[SerializeField]
		private LocalizedString needsSeparator = new LocalizedString(); // [recovered]

		[SerializeField]
		private LocalizedString notForSaleText = new LocalizedString(); // [recovered]

		[SerializeField]
		private LocalizedString fullGameText = new LocalizedString(); // [recovered]

		[SerializeField]
		private Color shortPriceColor = Color.red; // [recovered]

		private readonly List<UpgradeRank> missingRequirements = new List<UpgradeRank>(); // [recovered]

		private readonly StringBuilder requirementTitles = new StringBuilder(); // [recovered]

		private IUpgradesService upgradesService;

		private UpgradesConfig config;

		private RectTransform rectTransform;

		private UpgradeRank shownRank;

		private bool isPriceShown;

		private bool isShownPriceCovered;

		// [recovered]
		public RectTransform RectTransform => rectTransform ? rectTransform : (rectTransform = (RectTransform)transform);

		[Inject]
		private void Construct(IUpgradesService upgradesService, IConfigsProvider configsProvider)
		{
			// [recovered]
			this.upgradesService = upgradesService;
			config = configsProvider.GetConfig<UpgradesConfig>();
		}

		public void ShowNode(UpgradeRank rank)
		{
			// [recovered] the price is shown (and re-checked on balance changes) for OnSale and Locked ranks
			UpgradeRankConfig rankConfig = config.GetRank(rank);
			UpgradeRankState state = upgradesService.GetState(rank);
			shownRank = rank;
			isPriceShown = state == UpgradeRankState.OnSale || state == UpgradeRankState.Locked;
			isShownPriceCovered = upgradesService.IsAffordable(rank);
			string effect = rankConfig.EffectLine.GetLocalizedStringOrEmpty(GetShownValue(rankConfig));
			Show(rankConfig, effect, GetFooter(rank, rankConfig, state));
		}

		public void ShowBoardRoot()
		{
			// [recovered]
			isPriceShown = false;
			UpgradeCardConfig root = config.Root;
			Show(root, root.EffectLine.GetLocalizedStringOrEmpty(), notForSaleText.GetLocalizedString());
		}

		public void RefreshPrice()
		{
			// [recovered]
			if (IsVisible && isPriceShown && upgradesService.IsAffordable(shownRank) != isShownPriceCovered)
			{
				ShowNode(shownRank);
			}
		}

		public void Hide()
		{
			// [recovered]
			HideRoot();
		}

		public void HideNow()
		{
			// [recovered]
			HideRootNow();
		}

		private void Show(UpgradeCardConfig card, string effect, string footerText)
		{
			// [recovered]
			title.text = card.Title.GetLocalizedStringOrEmpty();
			effectLine.text = effect;
			string messageText = card.Message.GetLocalizedStringOrEmpty();
			message.text = messageText;
			message.gameObject.SetActive(messageText.Length > 0);
			footer.text = footerText;
			ShowRoot();
			LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransform);
		}

		private string GetFooter(UpgradeRank rank, UpgradeRankConfig rankConfig, UpgradeRankState state)
		{
			// [recovered]
			switch (state)
			{
				case UpgradeRankState.Owned:
					return ownedText.GetLocalizedString();
				case UpgradeRankState.OnSale:
					return buyFormat.GetLocalizedString(GetPrice(rank, rankConfig));
				case UpgradeRankState.Locked:
					return needsFormat.GetLocalizedString(GetMissingRequirementTitles(rank), GetPrice(rank, rankConfig));
				case UpgradeRankState.FullGame:
					return fullGameText.GetLocalizedString();
				default:
					return notForSaleText.GetLocalizedString();
			}
		}

		private float GetShownValue(UpgradeRankConfig rankConfig)
		{
			// [recovered]
			if (rankConfig.ShownValueMultipliedBy == UpgradeId.None)
			{
				return rankConfig.Value;
			}
			return upgradesService.GetValue(rankConfig.ShownValueMultipliedBy, 1f) * rankConfig.Value;
		}

		private string GetPrice(UpgradeRank rank, UpgradeRankConfig rankConfig)
		{
			// [recovered]
			string price = rankConfig.Price.ToSingleLineString();
			if (upgradesService.IsAffordable(rank))
			{
				return price;
			}
			return "<color=#" + ColorUtility.ToHtmlStringRGBA(shortPriceColor) + ">" + price + "</color>";
		}

		private string GetMissingRequirementTitles(UpgradeRank rank)
		{
			// [recovered]
			upgradesService.GetMissingRequirements(rank, missingRequirements);
			requirementTitles.Clear();
			for (int i = 0; i < missingRequirements.Count; i++)
			{
				if (i > 0)
				{
					requirementTitles.Append(needsSeparator.GetLocalizedString());
				}
				requirementTitles.Append(config.GetRank(missingRequirements[i]).Title.GetLocalizedStringOrEmpty());
			}
			return requirementTitles.ToString();
		}
	}
}
