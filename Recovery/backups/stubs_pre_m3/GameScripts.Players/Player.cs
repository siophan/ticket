using UnityEngine;

namespace GameScripts.Players
{
	[RequireComponent(typeof(PlayerMovement))]
	[RequireComponent(typeof(PlayerLook))]
	[RequireComponent(typeof(PlayerHands))]
	[RequireComponent(typeof(PlayerFlight))]
	[RequireComponent(typeof(PlayerFootsteps))]
	[RequireComponent(typeof(PlayerScratchTool))]
	public class Player : MonoBehaviour
	{
		private PlayerMovement movement;

		private PlayerLook look;

		private PlayerFlight flight;

		private PlayerFootsteps footsteps;

		private PlayerScratchTool scratchTool;

		[field: SerializeField]
		public PlayerZoom Zoom { get; private set; }

		[field: SerializeField]
		public PlayerViewDistance ViewDistance { get; private set; }

		public PlayerMovement Movement => null;

		public PlayerLook Look => null;

		public PlayerFlight Flight => null;

		public PlayerFootsteps Footsteps => null;

		public PlayerScratchTool ScratchTool => null;
	}
}
