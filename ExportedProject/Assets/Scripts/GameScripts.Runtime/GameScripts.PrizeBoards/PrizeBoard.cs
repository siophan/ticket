using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketScanners.Common;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.PrizeBoards
{
	public class PrizeBoard : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_Text multiplierText;

		[SerializeField]
		private LocalizedString multiplierFormat = new LocalizedString(); // [recovered] initializer from .ctor

		private TicketScannerConfig scannerConfig;

		private IUpgradesService upgradesService;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUpgradesService upgradesService)
		{
			scannerConfig = configsProvider.GetConfig<TicketScannerConfig>();
			this.upgradesService = upgradesService;
		}

		// [recovered]
		private void Start()
		{
			ShowMultiplierRange(BuildFaces());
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
			ShowMultiplierRange(BuildFaces());
		}

		// [recovered]
		private void OnUpgradePurchased(UpgradeRank rank)
		{
			ShowMultiplierRange(BuildFaces());
		}

		// [recovered]
		private TicketScannerConfig.ScanMultiplier[] BuildFaces()
		{
			int jackpotMultiplier = (int)upgradesService.GetValue(UpgradeId.Jackpot, 0f);
			int faceMultiplier = (int)upgradesService.GetValue(UpgradeId.GoldenReels, 1f);
			return scannerConfig.BuildFaces(jackpotMultiplier, faceMultiplier);
		}

		// [recovered]
		private void ShowMultiplierRange(IReadOnlyList<TicketScannerConfig.ScanMultiplier> faces)
		{
			int min = int.MaxValue;
			int max = int.MinValue;
			for (int i = 0; i < faces.Count; i++)
			{
				if (faces[i].Multiplier < min)
				{
					min = faces[i].Multiplier;
				}
				if (faces[i].Multiplier > max)
				{
					max = faces[i].Multiplier;
				}
			}
			multiplierText.text = multiplierFormat.GetLocalizedString(min, max);
		}
	}
}
