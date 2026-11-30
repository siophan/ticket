using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketScanners.Common;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.PrizeBoards
{
	public class PrizeBoard : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_Text multiplierText;

		[SerializeField]
		private LocalizedString multiplierFormat;

		private TicketScannerConfig scannerConfig;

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

		private TicketScannerConfig.ScanMultiplier[] BuildFaces()
		{
			return null;
		}

		private void ShowMultiplierRange(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces)
		{
		}
	}
}
