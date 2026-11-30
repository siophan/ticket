using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Stats;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerStats : MonoBehaviour, IInjectable
{
	private IPlayerProgressService playerProgressService;

	private PlayerHands hands;

	private void Construct(IPlayerProgressService playerProgressService)
	{
		this.playerProgressService = playerProgressService;
	}

	private void Awake()
	{
		PlayerHands component = GetComponent<PlayerHands>();
		hands = component;
	}

	private void OnEnable()
	{
		//IL_004c: Expected I, but got Obj
		//IL_0129: Expected Obj, but got I
		//IL_0012: Expected I, but got Obj
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_00ec: Expected Obj, but got I
		//IL_00d2: Expected Obj, but got I
		PlayerHands playerHands = hands;
		Action<Ticket> action = CountRevealedTicket;
		Delegate obj = playerHands.OnTicketRevealed;
		Action<Ticket> action2 = default;
		while (true)
		{
			Delegate obj2 = Delegate.Combine(obj, action);
			nint num;
			Action<Ticket> onTicketRevealed;
			if ((object)obj2 == null)
			{
				num = (nint)action;
				onTicketRevealed = null;
			}
			else
			{
				((PlayerStats)(object)obj2).CountRevealedTicket((Ticket)(object)typeof(Action<Ticket>));
				bool flag = action2 == null;
				num = (nint)typeof(Action<Ticket>);
				onTicketRevealed = action2;
				if (flag)
				{
					break;
				}
			}
			bool flag2 = (object)obj == playerHands.OnTicketRevealed;
			Delegate obj3;
			if ((object)obj == playerHands.OnTicketRevealed)
			{
				playerHands.OnTicketRevealed = onTicketRevealed;
				obj3 = obj;
			}
			else
			{
				obj3 = playerHands.OnTicketRevealed;
			}
			PlayerStats playerStats = (PlayerStats)(playerHands + 400);
			if (!flag2)
			{
				playerStats.CountRevealedTicket((Ticket)num);
				obj = obj3;
				continue;
			}
			playerStats.CountRevealedTicket((Ticket)num);
			return;
		}
		IntPtr intPtr = default;
		CountRevealedTicket((Ticket)(nint)intPtr);
	}

	private void OnDisable()
	{
		//IL_004c: Expected I, but got Obj
		//IL_0129: Expected Obj, but got I
		//IL_0012: Expected I, but got Obj
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_00ec: Expected Obj, but got I
		//IL_00d2: Expected Obj, but got I
		PlayerHands playerHands = hands;
		Action<Ticket> action = CountRevealedTicket;
		Delegate obj = playerHands.OnTicketRevealed;
		Action<Ticket> action2 = default;
		while (true)
		{
			Delegate obj2 = Delegate.Remove(obj, action);
			nint num;
			Action<Ticket> onTicketRevealed;
			if ((object)obj2 == null)
			{
				num = (nint)action;
				onTicketRevealed = null;
			}
			else
			{
				((PlayerStats)(object)obj2).CountRevealedTicket((Ticket)(object)typeof(Action<Ticket>));
				bool flag = action2 == null;
				num = (nint)typeof(Action<Ticket>);
				onTicketRevealed = action2;
				if (flag)
				{
					break;
				}
			}
			bool flag2 = (object)obj == playerHands.OnTicketRevealed;
			Delegate obj3;
			if ((object)obj == playerHands.OnTicketRevealed)
			{
				playerHands.OnTicketRevealed = onTicketRevealed;
				obj3 = obj;
			}
			else
			{
				obj3 = playerHands.OnTicketRevealed;
			}
			PlayerStats playerStats = (PlayerStats)(playerHands + 400);
			if (!flag2)
			{
				playerStats.CountRevealedTicket((Ticket)num);
				obj = obj3;
				continue;
			}
			playerStats.CountRevealedTicket((Ticket)num);
			return;
		}
		IntPtr intPtr = default;
		CountRevealedTicket((Ticket)(nint)intPtr);
	}

	private void CountRevealedTicket(Ticket ticket)
	{
		//IL_0056: Expected Obj, but got I
		if (!ticket.IsCodeTicket)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			float foilArea = ticket.FoilArea;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ rax_v6+58]");
			((StatsData)0).CountPlayerScratch(foilArea);
		}
	}
}
