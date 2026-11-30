using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketRooms
{
	[RequireComponent(typeof(TicketRoom))]
	public class TicketRoomAnalytics : MonoBehaviour, IInjectable
	{
		private IAnalyticsService analyticsService;

		private TicketRoom room;

		[Inject]
		private void Construct(IAnalyticsService analyticsService)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void ReportPaidTicketCount()
		{
		}

		private void ReportPayout(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
		{
		}
	}
}
