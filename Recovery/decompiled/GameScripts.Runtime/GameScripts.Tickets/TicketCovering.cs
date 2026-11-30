using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Tickets;

public class TicketCovering : MonoBehaviour
{
	private MeshRenderer card;

	private TrailRenderer flightTrail;

	private Ticket ticket;

	private ShadowCastingMode uncoveredShadowCasting;

	private bool IsCovered__BackingField;

	public bool IsCovered
	{
		get
		{
			return IsCovered__BackingField;
		}
		private set
		{
			IsCovered__BackingField = value;
		}
	}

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

	public void Cover()
	{
		if (!IsCovered__BackingField)
		{
			IsCovered__BackingField = true;
			Ticket ticket = Ticket;
			TicketPrint ticketPrint = ticket.Print__BackingField;
			bool flag = ticketPrint.printHiders.Add(this);
			ticketPrint.RefreshPrintRenderers();
			Ticket ticket2 = Ticket;
			ticket2.CodePrint__BackingField.HidePrint(this);
			Ticket ticket3 = Ticket;
			ticket3.ScratchSurface__BackingField.HideFoil(this);
			flightTrail.forceRenderingOff = true;
			ShadowCastingMode shadowCastingMode = card.shadowCastingMode;
			uncoveredShadowCasting = shadowCastingMode;
			card.shadowCastingMode = ShadowCastingMode.Off;
		}
	}

	public void Uncover()
	{
		if (IsCovered__BackingField)
		{
			IsCovered__BackingField = false;
			Ticket ticket = Ticket;
			ticket.Print__BackingField.ShowPrint(this);
			Ticket ticket2 = Ticket;
			ticket2.CodePrint__BackingField.ShowPrint(this);
			Ticket ticket3 = Ticket;
			ticket3.ScratchSurface__BackingField.ShowFoil(this);
			flightTrail.forceRenderingOff = false;
			card.shadowCastingMode = uncoveredShadowCasting;
		}
	}
}
