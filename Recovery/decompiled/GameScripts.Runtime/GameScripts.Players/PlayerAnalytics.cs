using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AnalyticsService.Common;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerAnalytics : MonoBehaviour, IInjectable
{
	private IAnalyticsService analyticsService;

	private PlayerHands hands;

	private Ticket followedTicket;

	private bool isScratchReported;

	private void Construct(IAnalyticsService analyticsService)
	{
		this.analyticsService = analyticsService;
	}

	private void Awake()
	{
		PlayerHands component = GetComponent<PlayerHands>();
		hands = component;
	}

	private void OnEnable()
	{
		//IL_025e: Expected Obj, but got I4
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_02aa: Expected Obj, but got I4
		//IL_02af: Expected I, but got Obj
		//IL_0104: Expected Obj, but got I4
		//IL_0156: Expected I, but got Obj
		//IL_017d: Expected Obj, but got I4
		//IL_0182: Expected I, but got Obj
		//IL_0125: Expected I, but got Obj
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected Obj, but got Unknown
		PlayerHands playerHands = hands;
		Action b = ReportTake;
		bool flag = (object)hands == null;
		object obj = 0;
		nint num = 0;
		if (!flag)
		{
			Delegate obj2 = playerHands.OnTookFromPile;
			Action<int> action2 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Combine(obj2, b);
				bool flag2 = (object)obj3 == null;
				Delegate obj4 = null;
				Action typeFromHandle;
				if (!flag2)
				{
					bool flag3 = (object)obj3.GetType() != typeof(Action);
					obj4 = null;
					if (!flag3)
					{
						obj4 = obj3;
					}
					bool flag4 = (object)obj4 == null;
					typeFromHandle = (Action)(object)typeof(Action);
					obj = 0;
					num = unchecked((nint)null);
					if (flag4)
					{
						goto IL_0385;
					}
				}
				bool flag5 = (object)obj2 == playerHands.OnTookFromPile;
				Delegate obj5;
				if ((object)obj2 == playerHands.OnTookFromPile)
				{
					playerHands.OnTookFromPile = (Action)obj4;
					obj5 = obj2;
				}
				else
				{
					obj5 = playerHands.OnTookFromPile;
				}
				object obj6 = playerHands + 376;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj5;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				PlayerHands playerHands2 = hands;
				Action<int> action = ReportSend;
				bool flag6 = (object)hands == null;
				obj = 0;
				num = 0;
				if (flag6)
				{
					break;
				}
				Delegate obj7 = playerHands2.OnSentTickets;
				Action typeFromHandle2;
				while (true)
				{
					Delegate obj8 = Delegate.Combine(obj7, action);
					Action<int> onSentTickets;
					if ((object)obj8 == null)
					{
						nint num2 = (nint)action;
						onSentTickets = null;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag7 = action2 == null;
						nint num2 = (nint)typeof(Action<int>);
						onSentTickets = action2;
						playerHands = (PlayerHands)(object)obj8;
						typeFromHandle2 = (Action)(object)typeof(Action<int>);
						obj = 0;
						num = unchecked((nint)null);
						if (flag7)
						{
							break;
						}
					}
					bool flag8 = (object)obj7 == playerHands2.OnSentTickets;
					Delegate obj9;
					if ((object)obj7 == playerHands2.OnSentTickets)
					{
						playerHands2.OnSentTickets = onSentTickets;
						obj9 = obj7;
					}
					else
					{
						obj9 = playerHands2.OnSentTickets;
					}
					object obj10 = hands + 392;
					if (!flag8)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
						obj7 = obj9;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					return;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				typeFromHandle = typeFromHandle2;
				goto IL_0385;
				IL_0385:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				return;
			}
		}
		throw new NullReferenceException();
	}

	private void OnDisable()
	{
		//IL_0269: Expected Obj, but got I4
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected Obj, but got Unknown
		//IL_02b5: Expected Obj, but got I4
		//IL_02ba: Expected I, but got Obj
		//IL_0104: Expected Obj, but got I4
		//IL_0156: Expected I, but got Obj
		//IL_017d: Expected Obj, but got I4
		//IL_0182: Expected I, but got Obj
		//IL_0125: Expected I, but got Obj
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected Obj, but got Unknown
		PlayerHands playerHands = hands;
		Action value = ReportTake;
		bool flag = (object)hands == null;
		object obj = 0;
		nint num = 0;
		if (!flag)
		{
			Delegate obj2 = playerHands.OnTookFromPile;
			Action<int> action2 = default;
			while (true)
			{
				Delegate obj3 = Delegate.Remove(obj2, value);
				bool flag2 = (object)obj3 == null;
				Delegate obj4 = null;
				Action typeFromHandle;
				if (!flag2)
				{
					bool flag3 = (object)obj3.GetType() != typeof(Action);
					obj4 = null;
					if (!flag3)
					{
						obj4 = obj3;
					}
					bool flag4 = (object)obj4 == null;
					typeFromHandle = (Action)(object)typeof(Action);
					obj = 0;
					num = unchecked((nint)null);
					if (flag4)
					{
						goto IL_0390;
					}
				}
				bool flag5 = (object)obj2 == playerHands.OnTookFromPile;
				Delegate obj5;
				if ((object)obj2 == playerHands.OnTookFromPile)
				{
					playerHands.OnTookFromPile = (Action)obj4;
					obj5 = obj2;
				}
				else
				{
					obj5 = playerHands.OnTookFromPile;
				}
				object obj6 = playerHands + 376;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj5;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				PlayerHands playerHands2 = hands;
				Action<int> action = ReportSend;
				bool flag6 = (object)hands == null;
				obj = 0;
				num = 0;
				if (flag6)
				{
					break;
				}
				Delegate obj7 = playerHands2.OnSentTickets;
				Action typeFromHandle2;
				while (true)
				{
					Delegate obj8 = Delegate.Remove(obj7, action);
					Action<int> onSentTickets;
					if ((object)obj8 == null)
					{
						nint num2 = (nint)action;
						onSentTickets = null;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag7 = action2 == null;
						nint num2 = (nint)typeof(Action<int>);
						onSentTickets = action2;
						playerHands = (PlayerHands)(object)obj8;
						typeFromHandle2 = (Action)(object)typeof(Action<int>);
						obj = 0;
						num = unchecked((nint)null);
						if (flag7)
						{
							break;
						}
					}
					bool flag8 = (object)obj7 == playerHands2.OnSentTickets;
					Delegate obj9;
					if ((object)obj7 == playerHands2.OnSentTickets)
					{
						playerHands2.OnSentTickets = onSentTickets;
						obj9 = obj7;
					}
					else
					{
						obj9 = playerHands2.OnSentTickets;
					}
					object obj10 = hands + 392;
					if (!flag8)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
						obj7 = obj9;
						continue;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					StopFollowing();
					return;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				typeFromHandle = typeFromHandle2;
				goto IL_0390;
				IL_0390:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				return;
			}
		}
		throw new NullReferenceException();
	}

	private void LateUpdate()
	{
		PlayerHands playerHands = hands;
		if (!(playerHands.heldTicket != followedTicket))
		{
			return;
		}
		StopFollowing();
		PlayerHands playerHands2 = hands;
		if (playerHands2.heldTicket != null)
		{
			PlayerHands playerHands3 = hands;
			if (!playerHands3.heldTicket.IsCodeTicket)
			{
				PlayerHands playerHands4 = hands;
				Ticket heldTicket = playerHands4.heldTicket;
				followedTicket = playerHands4.heldTicket;
				isScratchReported = false;
				ScratchSurface.ScratchedHandler value = ReportScratch;
				heldTicket.ScratchSurface__BackingField.OnScratched += value;
				Action value2 = ReportReveal;
				heldTicket.ScratchSurface__BackingField.OnRevealed += value2;
			}
		}
	}

	private void StartFollowing(Ticket ticket)
	{
		followedTicket = ticket;
		isScratchReported = false;
		ScratchSurface.ScratchedHandler value = ReportScratch;
		ticket.ScratchSurface__BackingField.OnScratched += value;
		Action value2 = ReportReveal;
		ticket.ScratchSurface__BackingField.OnRevealed += value2;
	}

	private void StopFollowing()
	{
		if (followedTicket != null)
		{
			Ticket ticket = followedTicket;
			ScratchSurface.ScratchedHandler value = ReportScratch;
			ticket.ScratchSurface__BackingField.OnScratched -= value;
			Ticket ticket2 = followedTicket;
			Action value2 = ReportReveal;
			ticket2.ScratchSurface__BackingField.OnRevealed -= value2;
		}
		followedTicket = null;
	}

	private void ReportTake()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	private void ReportSend(int count)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	private void ReportScratch(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
	{
		if (!isScratchReported)
		{
			isScratchReported = true;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void ReportReveal()
	{
		Ticket ticket = followedTicket;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}
}
