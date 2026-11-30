using System;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Endings.WallsAreATicket;

public class WallHole : MonoBehaviour
{
	private Transform eyesEnd;

	private FoilPanel foil;

	public FoilPanel Foil
	{
		get
		{
			if ((bool)foil)
			{
				return foil;
			}
			return foil = GetComponent<FoilPanel>();
		}
	}

	public Transform EyesEnd => eyesEnd;

	public bool IsOpen
	{
		get
		{
			//IL_0047: Expected I4, but got Obj
			FoilPanel foilPanel = Foil;
			if ((object)foilPanel != null)
			{
				return foilPanel.IsScratchedOpen;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public void Show()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
	}
}
