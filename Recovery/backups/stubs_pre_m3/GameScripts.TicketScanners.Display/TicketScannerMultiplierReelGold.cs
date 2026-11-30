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

		private TicketScannerMultiplierReel Reel => null;

		[Inject]
		private void Construct(IUpgradesService upgradesService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void TurnGoldOnceBought(UpgradeRank rank)
		{
		}
	}
}
