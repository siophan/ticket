using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerTicketTally : MonoBehaviour, IInjectable
{
	private IUIService uiService;

	private PlayerHands hands;

	private Ticket shownTicket;

	private void Construct(IUIService uiService)
	{
		this.uiService = uiService;
	}

	private void Awake()
	{
		PlayerHands component = GetComponent<PlayerHands>();
		hands = component;
	}

	private void LateUpdate()
	{
		//IL_0055: Expected Obj, but got I
		//IL_0140: Expected Obj, but got I
		PlayerHands playerHands = hands;
		if (!(playerHands.heldTicket != shownTicket))
		{
			return;
		}
		ForgetShownTicket();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rax_v10+A0]");
		((TicketSymbolTallyView)0).Hide();
		PlayerHands playerHands2 = hands;
		if (playerHands2.heldTicket != null)
		{
			PlayerHands playerHands3 = hands;
			Ticket heldTicket = playerHands3.heldTicket;
			shownTicket = playerHands3.heldTicket;
			if (!playerHands3.heldTicket.IsCodeTicket)
			{
				Action<TicketPrintSpot, int> value = CountUp;
				heldTicket.Print__BackingField.OnSymbolFound += value;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Func<TicketTierId, int> getFoundCount = heldTicket.Print__BackingField.GetFoundCount;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v19+A0]");
				((TicketSymbolTallyView)0).Show(getFoundCount);
			}
		}
	}

	private void OnDisable()
	{
		//IL_004c: Expected Obj, but got I
		ForgetShownTicket();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		UnityEngine.Object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v5 (UnityEngine.Object)+A0]");
			((TicketSymbolTallyView)0).HideNow();
		}
	}

	private void StartShowingTicket(Ticket ticket)
	{
		//IL_008f: Expected Obj, but got I
		shownTicket = ticket;
		if (!ticket.IsCodeTicket)
		{
			Action<TicketPrintSpot, int> value = CountUp;
			ticket.Print__BackingField.OnSymbolFound += value;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Func<TicketTierId, int> getFoundCount = ticket.Print__BackingField.GetFoundCount;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v10+A0]");
			((TicketSymbolTallyView)0).Show(getFoundCount);
		}
	}

	private void StopShowingTicket()
	{
		//IL_0025: Expected Obj, but got I
		ForgetShownTicket();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v5+A0]");
		((TicketSymbolTallyView)0).Hide();
	}

	private void ForgetShownTicket()
	{
		if (shownTicket != null)
		{
			Ticket ticket = shownTicket;
			Action<TicketPrintSpot, int> value = CountUp;
			ticket.Print__BackingField.OnSymbolFound -= value;
		}
		shownTicket = null;
	}

	private void CountUp(TicketPrintSpot spot, int count)
	{
		//IL_0032: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+A0]");
		((TicketSymbolTallyView)0).CountUp(spot.Symbol__BackingField, count);
	}
}
