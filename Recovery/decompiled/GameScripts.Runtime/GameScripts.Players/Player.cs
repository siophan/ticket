using UnityEngine;

namespace GameScripts.Players;

public class Player : MonoBehaviour
{
	private PlayerMovement movement;

	private PlayerLook look;

	private PlayerFlight flight;

	private PlayerFootsteps footsteps;

	private PlayerScratchTool scratchTool;

	public PlayerZoom Zoom
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public PlayerViewDistance ViewDistance
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public PlayerMovement Movement
	{
		get
		{
			if ((bool)movement)
			{
				return movement;
			}
			return movement = GetComponent<PlayerMovement>();
		}
	}

	public PlayerLook Look
	{
		get
		{
			if ((bool)look)
			{
				return look;
			}
			return look = GetComponent<PlayerLook>();
		}
	}

	public PlayerFlight Flight
	{
		get
		{
			if ((bool)flight)
			{
				return flight;
			}
			return flight = GetComponent<PlayerFlight>();
		}
	}

	public PlayerFootsteps Footsteps
	{
		get
		{
			if ((bool)footsteps)
			{
				return footsteps;
			}
			return footsteps = GetComponent<PlayerFootsteps>();
		}
	}

	public PlayerScratchTool ScratchTool
	{
		get
		{
			if ((bool)scratchTool)
			{
				return scratchTool;
			}
			return scratchTool = GetComponent<PlayerScratchTool>();
		}
	}
}
