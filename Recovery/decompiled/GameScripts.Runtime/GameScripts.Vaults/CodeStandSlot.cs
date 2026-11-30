using System;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Vaults;

public class CodeStandSlot : MonoBehaviour
{
	private Transform ticketPoint;

	private Transform liftPoint;

	private NumeralPlate Plate__BackingField;

	private CodeStand stand;

	private Ticket Ticket__BackingField;

	public NumeralPlate Plate
	{
		get
		{
			return Plate__BackingField;
		}
		private set
		{
			Plate__BackingField = value;
		}
	}

	public CodeStand Stand
	{
		get
		{
			if ((bool)stand)
			{
				return stand;
			}
			return stand = GetComponentInParent<CodeStand>();
		}
	}

	public Transform TicketPoint => ticketPoint;

	public Transform LiftPoint => liftPoint;

	public Ticket Ticket
	{
		get
		{
			return Ticket__BackingField;
		}
		private set
		{
			Ticket__BackingField = value;
		}
	}

	public bool IsTaken => Ticket__BackingField != null;

	public GameObject OutlineTarget
	{
		get
		{
			Component component = ((!(Ticket__BackingField != null)) ? ((MonoBehaviour)Plate__BackingField) : ((MonoBehaviour)Ticket__BackingField));
			if ((object)component != null)
			{
				return component.gameObject;
			}
			return (GameObject)(object)new NullReferenceException();
		}
	}

	public void Hold(Ticket ticket)
	{
		Ticket__BackingField = ticket;
	}

	public void Empty()
	{
		Ticket__BackingField = null;
	}
}
