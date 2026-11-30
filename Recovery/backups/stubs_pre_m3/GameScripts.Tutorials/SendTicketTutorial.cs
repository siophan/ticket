using System;
using GameScripts.Players;
using GameScripts.Services.TutorialService;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class SendTicketTutorial : SpotlightTutorial
	{
		public SendTicketTutorial()
		{
		}

		private SendTicketTutorial(SendTicketTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
		}

		public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
			return null;
		}

		protected override bool IsDone(TicketRoom room)
		{
			return false;
		}

		protected override bool IsDue(TicketRoom room)
		{
			return false;
		}

		protected override Collider FindTarget(TicketRoom room)
		{
			return null;
		}

		protected override bool IsStillTarget(TicketRoom room, Collider target)
		{
			return false;
		}

		private static bool HasQueuedTicket(TicketRoom room)
		{
			return false;
		}

		private static bool HasStackedPrizeTicket(PlayerHands hands)
		{
			return false;
		}
	}
}
