using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerHands))]
	public class PlayerAnalytics : MonoBehaviour, IInjectable
	{
		private IAnalyticsService analyticsService;

		private PlayerHands hands;

		private Ticket followedTicket;

		private bool isScratchReported;

		[Inject]
		private void Construct(IAnalyticsService analyticsService)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void LateUpdate()
		{
		}

		private void StartFollowing(Ticket ticket)
		{
		}

		private void StopFollowing()
		{
		}

		private void ReportTake()
		{
		}

		private void ReportSend(int count)
		{
		}

		private void ReportScratch(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
		{
		}

		private void ReportReveal()
		{
		}
	}
}
