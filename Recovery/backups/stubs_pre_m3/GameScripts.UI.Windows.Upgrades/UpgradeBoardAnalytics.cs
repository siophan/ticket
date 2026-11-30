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
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void ReportOpened()
		{
		}
	}
}
