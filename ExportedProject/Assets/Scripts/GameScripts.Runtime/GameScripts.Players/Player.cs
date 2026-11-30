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

		public PlayerMovement Movement => (bool)movement ? movement : (movement = GetComponent<PlayerMovement>()); // [recovered]

		public PlayerLook Look => (bool)look ? look : (look = GetComponent<PlayerLook>()); // [recovered]

		public PlayerFlight Flight => (bool)flight ? flight : (flight = GetComponent<PlayerFlight>()); // [recovered]

		public PlayerFootsteps Footsteps => (bool)footsteps ? footsteps : (footsteps = GetComponent<PlayerFootsteps>()); // [recovered]

		public PlayerScratchTool ScratchTool => (bool)scratchTool ? scratchTool : (scratchTool = GetComponent<PlayerScratchTool>()); // [recovered]
	}
}
