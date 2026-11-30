using System;
using System.Collections.Generic;
using GameScripts.Services.TutorialService;
using GameScripts.TicketRooms;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class PlaceCodeTicketTutorial : SpotlightTutorial
	{
		// [recovered]
		public PlaceCodeTicketTutorial()
		{
		}

		// [recovered]
		private PlaceCodeTicketTutorial(PlaceCodeTicketTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
			: base(authored, config, tutorialService)
		{
		}

		// [recovered]
		public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
			return new PlaceCodeTicketTutorial(this, config, tutorialService);
		}

		// [recovered]
		protected override bool IsDone(TicketRoom room)
		{
			IReadOnlyList<CodeStandSlot> slots = room.CodeStand.Slots;
			for (int i = 0; i < slots.Count; i++)
			{
				if (slots[i].IsTaken)
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		protected override bool IsDue(TicketRoom room)
		{
			return room.PlayerHands.HasStackedCodeTicket;
		}

		// [recovered]
		protected override Collider FindTarget(TicketRoom room)
		{
			return room.CodeStand.Body;
		}

		// [recovered]
		protected override bool IsStillTarget(TicketRoom room, Collider target)
		{
			return true;
		}
	}
}
