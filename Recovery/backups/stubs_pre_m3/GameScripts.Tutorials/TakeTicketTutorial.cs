using System;
using GameScripts.Services.TutorialService;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class TakeTicketTutorial : SpotlightTutorial
	{
		protected override LayerMask SightBlockers => default;

		public TakeTicketTutorial()
		{
		}

		private TakeTicketTutorial(TakeTicketTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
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

		private static PileTicket FindNearestOpenCard(TicketRoom room)
		{
			return null;
		}
	}
}
