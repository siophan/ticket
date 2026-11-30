using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades
{
	[RequireComponent(typeof(UpgradeBoard))]
	public class UpgradeBoardAnalytics : MonoBehaviour, IInjectable
	{
		private IAnalyticsService analyticsService;

		private UpgradeBoard board;

		[Inject]
		private void Construct(IAnalyticsService analyticsService)
		{
			// [recovered]
			this.analyticsService = analyticsService;
		}

		private void Awake()
		{
			// [recovered]
			board = GetComponent<UpgradeBoard>();
			board.OnOpened += ReportOpened;
		}

		private void OnDestroy()
		{
			// [recovered]
			board.OnOpened -= ReportOpened;
		}

		private void ReportOpened()
		{
			// [recovered] IAnalyticsManager slot 15
			analyticsService.SendBoardOpened();
		}
	}
}
