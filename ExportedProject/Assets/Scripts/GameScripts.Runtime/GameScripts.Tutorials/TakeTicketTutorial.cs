using System;
using System.Collections.Generic;
using GameScripts.Services.TutorialService;
using GameScripts.TicketPiles;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Tutorials
{
	[Serializable]
	public class TakeTicketTutorial : SpotlightTutorial
	{
		// [recovered]
		protected override LayerMask SightBlockers => 0;

		// [recovered]
		public TakeTicketTutorial()
		{
		}

		// [recovered]
		private TakeTicketTutorial(TakeTicketTutorial authored, TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
			: base(authored, config, tutorialService)
		{
		}

		// [recovered]
		public override Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
		{
			return new TakeTicketTutorial(this, config, tutorialService);
		}

		// [recovered]
		protected override bool IsDone(TicketRoom room)
		{
			return room.TakenCardCount > 0;
		}

		// [recovered]
		protected override bool IsDue(TicketRoom room)
		{
			return room.PlayerHands.FreeCarryRoom > 0;
		}

		// [recovered]
		protected override Collider FindTarget(TicketRoom room)
		{
			PileTicket card = FindNearestOpenCard(room);
			if (card != null)
			{
				return card.Collider;
			}
			return null;
		}

		// [recovered]
		protected override bool IsStillTarget(TicketRoom room, Collider target)
		{
			if (target && target.TryGetComponent(out PileTicket card))
			{
				return card.IsOpen();
			}
			return false;
		}

		// [recovered]
		private static PileTicket FindNearestOpenCard(TicketRoom room)
		{
			Vector3 position = room.PlayerHands.transform.position;
			PileTicket nearest = null;
			float nearestSqrDistance = float.MaxValue;
			IReadOnlyList<TicketPile> piles = room.Piles;
			for (int i = 0; i < piles.Count; i++)
			{
				TicketPile pile = piles[i];
				for (int j = 0; j < pile.CardCount; j++)
				{
					PileTicket card = pile.GetCard(j);
					if (card != null)
					{
						float sqrDistance = (card.Centre - position).sqrMagnitude;
						if (sqrDistance < nearestSqrDistance && card.IsOpen())
						{
							nearest = card;
							nearestSqrDistance = sqrDistance;
						}
					}
				}
			}
			return nearest;
		}
	}
}
