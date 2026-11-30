using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.TicketPiles;

public class TicketPileCascade
{
	private int wakesLeft;

	private readonly Collider Taker__BackingField;

	private readonly bool IsFromTake__BackingField;

	public Collider Taker => Taker__BackingField;

	public bool IsFromTake => IsFromTake__BackingField;

	public TicketPileCascade(Collider taker, int maxWakes)
	{
		Taker__BackingField = taker;
		wakesLeft = maxWakes;
		IsFromTake__BackingField = false;
	}

	private TicketPileCascade(Collider taker, int maxWakes, bool isFromTake)
	{
		Taker__BackingField = taker;
		wakesLeft = maxWakes;
		IsFromTake__BackingField = isFromTake;
	}

	public static TicketPileCascade OfTake(Collider taker, int maxWakes)
	{
		TicketPileCascade ticketPileCascade = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		ticketPileCascade.Taker__BackingField = taker;
		ticketPileCascade.wakesLeft = maxWakes;
		ticketPileCascade.IsFromTake__BackingField = true;
		return ticketPileCascade;
	}

	public bool TryUseWake()
	{
		if (wakesLeft > 0)
		{
			int num = wakesLeft - 1;
			wakesLeft = num;
			return true;
		}
		return false;
	}
}
