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
		private void Construct(IAnalyticsService analyticsService) // [recovered]
		{
			this.analyticsService = analyticsService;
		}

		private void Awake() // [recovered]
		{
			hands = GetComponent<PlayerHands>();
		}

		private void OnEnable() // [recovered]
		{
			hands.OnTookFromPile += ReportTake;
			hands.OnSentTickets += ReportSend;
		}

		private void OnDisable() // [recovered]
		{
			hands.OnTookFromPile -= ReportTake;
			hands.OnSentTickets -= ReportSend;
			StopFollowing();
		}

		// [recovered] (original inlines StartFollowing)
		private void LateUpdate()
		{
			if (hands.HeldTicket != followedTicket)
			{
				StopFollowing();
				if (hands.HeldTicket != null && !hands.HeldTicket.IsCodeTicket)
				{
					StartFollowing(hands.HeldTicket);
				}
			}
		}

		private void StartFollowing(Ticket ticket) // [recovered]
		{
			followedTicket = ticket;
			isScratchReported = false;
			ticket.ScratchSurface.OnScratched += ReportScratch;
			ticket.ScratchSurface.OnRevealed += ReportReveal;
		}

		private void StopFollowing() // [recovered]
		{
			if (followedTicket != null)
			{
				followedTicket.ScratchSurface.OnScratched -= ReportScratch;
				followedTicket.ScratchSurface.OnRevealed -= ReportReveal;
			}
			followedTicket = null;
		}

		// [recovered:inferred] interface call targets lost; matched by name/signature on IAnalyticsManager
		private void ReportTake()
		{
			analyticsService.SendTicketTaken();
		}

		// [recovered:inferred] see ReportTake
		private void ReportSend(int count)
		{
			analyticsService.SendTicketsSent(count);
		}

		// [recovered:inferred] see ReportTake
		private void ReportScratch(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
		{
			if (!isScratchReported)
			{
				isScratchReported = true;
				analyticsService.SendScratchStarted();
			}
		}

		// [recovered:inferred] see ReportTake
		private void ReportReveal()
		{
			analyticsService.SendTicketRevealed(followedTicket.Tier);
		}
	}
}
