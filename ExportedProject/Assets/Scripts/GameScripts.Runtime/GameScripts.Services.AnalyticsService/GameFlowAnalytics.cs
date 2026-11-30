using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Services.AnalyticsService
{
	public class GameFlowAnalytics : MonoBehaviour, IInjectable
	{
		private GameStateMachine gameStateMachine;

		private IUpgradesService upgradesService;

		private IPlayerProgressService playerProgressService;

		private IAnalyticsService analyticsService;

		private IState reportedState;

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, IUpgradesService upgradesService, IPlayerProgressService playerProgressService, IAnalyticsService analyticsService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void ReportStateEntered(IState state)
		{
		}

		private void ReportStateLeft(IState state)
		{
		}

		private void ReportPurchase(UpgradeRank rank)
		{
		}
	}
}
