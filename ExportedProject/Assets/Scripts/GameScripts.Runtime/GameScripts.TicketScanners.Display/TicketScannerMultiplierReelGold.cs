using GameScripts.Core.Common;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.TicketScanners.Display
{
	[RequireComponent(typeof(TicketScannerMultiplierReel))]
	public class TicketScannerMultiplierReelGold : MonoBehaviour, IInjectable
	{
		private IUpgradesService upgradesService;

		private TicketScannerMultiplierReel reel;

		// [recovered]
		private TicketScannerMultiplierReel Reel
		{
			get
			{
				if ((bool)reel)
				{
					return reel;
				}
				return reel = GetComponent<TicketScannerMultiplierReel>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IUpgradesService upgradesService)
		{
			this.upgradesService = upgradesService;
			upgradesService.OnPurchased += TurnGoldOnceBought;
		}

		// [recovered]
		private void Start()
		{
			if (upgradesService.GetLevel(UpgradeId.GoldenReels) > 0)
			{
				Reel.TurnGold();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			if (upgradesService != null)
			{
				upgradesService.OnPurchased -= TurnGoldOnceBought;
			}
		}

		// [recovered]
		private void TurnGoldOnceBought(UpgradeRank rank)
		{
			if (!this)
			{
				upgradesService.OnPurchased -= TurnGoldOnceBought;
				return;
			}
			if (rank.Id == UpgradeId.GoldenReels)
			{
				Reel.TurnGold();
			}
		}
	}
}
