using System;
using UnityEngine;

namespace GameScripts.Tickets;

public class TicketDetail : MonoBehaviour
{
	private MeshRenderer card;

	private Material plainCardMaterial;

	private Ticket ticket;

	private Material detailedCardMaterial;

	private bool IsDetailShown__BackingField = true;

	public bool IsDetailShown
	{
		get
		{
			return IsDetailShown__BackingField;
		}
		private set
		{
			IsDetailShown__BackingField = value;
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

	private void OnEnable()
	{
		Ticket ticket = Ticket;
		ScratchSurface.ScratchedHandler value = ShowDetailOnScratch;
		ticket.ScratchSurface__BackingField.OnScratched += value;
		Ticket ticket2 = Ticket;
		Action value2 = ShowDetail;
		ticket2.ScratchSurface__BackingField.OnRevealed += value2;
	}

	private void OnDisable()
	{
		Ticket ticket = Ticket;
		ScratchSurface.ScratchedHandler value = ShowDetailOnScratch;
		ticket.ScratchSurface__BackingField.OnScratched -= value;
		Ticket ticket2 = Ticket;
		Action value2 = ShowDetail;
		ticket2.ScratchSurface__BackingField.OnRevealed -= value2;
	}

	public void ShowDetail()
	{
		if (!IsDetailShown__BackingField)
		{
			IsDetailShown__BackingField = true;
			((Renderer)card).SetMaterial(detailedCardMaterial);
			Ticket ticket = Ticket;
			ticket.ScratchSurface__BackingField.ShowFoil(this);
			Ticket ticket2 = Ticket;
			ticket2.Print__BackingField.ShowPrint(this);
			Ticket ticket3 = Ticket;
			ticket3.CodePrint__BackingField.ShowPrint(this);
		}
	}

	public void HideDetail()
	{
		if (IsDetailShown__BackingField)
		{
			Ticket ticket = Ticket;
			ScratchSurface scratchSurface = ticket.ScratchSurface__BackingField;
			if (!scratchSurface.IsRevealed__BackingField && scratchSurface.removal == null)
			{
				IsDetailShown__BackingField = false;
				Material sharedMaterial = ((Renderer)card).GetSharedMaterial();
				detailedCardMaterial = sharedMaterial;
				((Renderer)card).SetMaterial(plainCardMaterial);
				Ticket ticket2 = Ticket;
				ticket2.ScratchSurface__BackingField.HideFoil(this);
				Ticket ticket3 = Ticket;
				ticket3.Print__BackingField.HidePrint(this);
				Ticket ticket4 = Ticket;
				ticket4.CodePrint__BackingField.HidePrint(this);
			}
		}
	}

	private void ShowDetailOnScratch(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
	{
		ShowDetail();
	}
}
