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
		private LocalizedString multipliedTierFormat;

		[SerializeField]
		private LocalizedString jackpotFormat;

		[SerializeField]
		private Color jackpotColor;

		private Color? tierLineColor;

		private TicketTiersConfig.TicketTierConfig shownTier;

		private TicketScannerConfig.ScanMultiplier shownFace;

		private void OnDestroy()
		{
		}

		public void Show(Price payout, TicketTiersConfig.TicketTierConfig tier, TicketScannerConfig.ScanMultiplier face)
		{
		}

		public void Hide()
		{
		}

		private void ShowTierName(string tierName)
		{
		}

		private string FormatTierLine(string tierName, TicketScannerConfig.ScanMultiplier face)
		{
			return null;
		}
	}
}
