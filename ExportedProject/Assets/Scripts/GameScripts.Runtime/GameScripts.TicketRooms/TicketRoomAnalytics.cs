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
			this.analyticsService = analyticsService; // [recovered]
		}

		// [recovered]
		private void Awake()
		{
			room = GetComponent<TicketRoom>();
		}

		// [recovered]
		private void Start()
		{
			room.OnRestored += ReportPaidTicketCount;
			room.OnPaidTicketCountChanged += ReportPaidTicketCount;
			for (int i = 0; i < room.TicketScanners.Count; i++)
			{
				room.TicketScanners[i].OnTicketPaidOut += ReportPayout;
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			room.OnRestored -= ReportPaidTicketCount;
			room.OnPaidTicketCountChanged -= ReportPaidTicketCount;
			for (int i = 0; i < room.TicketScanners.Count; i++)
			{
				room.TicketScanners[i].OnTicketPaidOut -= ReportPayout;
			}
		}

		// [recovered] (IAnalyticsManager slot 14)
		private void ReportPaidTicketCount()
		{
			analyticsService.SendPaidTicketCount(room.PaidTicketCount);
		}

		// [recovered] (IAnalyticsManager slot 13)
		private void ReportPayout(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
		{
			ulong bills = payout.TryGet(CurrencyId.Bills, out GameScripts.Currency.Common.Currency currency) ? currency.Amount : 0uL;
			analyticsService.SendTicketPaid(tier, face.Multiplier, bills);
		}
	}
}
