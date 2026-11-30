using GameScripts.AttractAttentionAnimations;
using GameScripts.Currency.Common;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerWinView : UIPanel
	{
		[SerializeField]
		private TMP_Text amountText;

		[SerializeField]
		private TMP_Text tierText;

		[SerializeField]
		private AttractAnimation pop;

		[SerializeField]
		private LocalizedString multipliedTierFormat = new LocalizedString(); // [recovered]

		[SerializeField]
		private LocalizedString jackpotFormat = new LocalizedString(); // [recovered]

		// default was a static Color constant (not visible in Cpp2IL); serialized value overrides it.
		[SerializeField]
		private Color jackpotColor;

		private Color? tierLineColor;

		private TicketTiersConfig.TicketTierConfig shownTier;

		private TicketScannerConfig.ScanMultiplier shownFace;

		// [recovered]
		private void OnDestroy()
		{
			if (shownTier != null)
			{
				shownTier.DisplayName.StringChanged -= ShowTierName;
			}
		}

		// [recovered]
		public void Show(Price payout, TicketTiersConfig.TicketTierConfig tier, TicketScannerConfig.ScanMultiplier face)
		{
			if (!tierLineColor.HasValue)
			{
				tierLineColor = tierText.color;
			}
			amountText.text = payout.ToSingleLineStringWithPlus();
			tierText.color = face.IsJackpot ? jackpotColor : tierLineColor.Value;
			if (shownTier != null)
			{
				shownTier.DisplayName.StringChanged -= ShowTierName;
			}
			shownTier = tier;
			shownFace = face;
			tierText.text = string.Empty;
			tier.DisplayName.StringChanged += ShowTierName;
			ShowRoot();
			pop.StartAnimation();
		}

		// [recovered]
		public void Hide()
		{
			HideRoot();
		}

		// [recovered]
		private void ShowTierName(string tierName)
		{
			tierText.text = FormatTierLine(tierName, shownFace);
		}

		// [recovered]
		private string FormatTierLine(string tierName, TicketScannerConfig.ScanMultiplier face)
		{
			if (face.IsJackpot)
			{
				return jackpotFormat.GetLocalizedString(face.Multiplier);
			}
			if (face.Multiplier > 1)
			{
				return multipliedTierFormat.GetLocalizedString(tierName, face.Multiplier);
			}
			return tierName;
		}
	}
}
