using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Tickets
{
	public class TicketCovering : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer card;

		[SerializeField]
		private TrailRenderer flightTrail;

		private Ticket ticket;

		private ShadowCastingMode uncoveredShadowCasting;

		public bool IsCovered { get; private set; }

		// [recovered]
		private Ticket Ticket
		{
			get
			{
				if ((bool)ticket)
				{
					return ticket;
				}
				return ticket = GetComponent<Ticket>();
			}
		}

		// [recovered]
		public void Cover()
		{
			if (!IsCovered)
			{
				IsCovered = true;
				Ticket.Print.HidePrint(this);
				Ticket.CodePrint.HidePrint(this);
				Ticket.ScratchSurface.HideFoil(this);
				flightTrail.forceRenderingOff = true;
				uncoveredShadowCasting = card.shadowCastingMode;
				card.shadowCastingMode = ShadowCastingMode.Off;
			}
		}

		// [recovered]
		public void Uncover()
		{
			if (IsCovered)
			{
				IsCovered = false;
				Ticket.Print.ShowPrint(this);
				Ticket.CodePrint.ShowPrint(this);
				Ticket.ScratchSurface.ShowFoil(this);
				flightTrail.forceRenderingOff = false;
				card.shadowCastingMode = uncoveredShadowCasting;
			}
		}
	}
}
