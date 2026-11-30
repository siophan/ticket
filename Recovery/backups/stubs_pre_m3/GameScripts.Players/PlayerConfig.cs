using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Players
{
	[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/PlayerConfig")]
	public class PlayerConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float WalkSpeed { get; private set; }

		[field: SerializeField]
		public float Acceleration { get; private set; }

		[field: SerializeField]
		public float FirstFootstepDistance { get; private set; }

		[field: SerializeField]
		public float FootstepDistance { get; private set; }

		[field: SerializeField]
		public float JumpHeight { get; private set; }

		[field: SerializeField]
		public float Gravity { get; private set; }

		[field: SerializeField]
		public float FallGravityMultiplier { get; private set; }

		[field: SerializeField]
		public float LandingFallHeight { get; private set; }

		[field: SerializeField]
		public float PileClimbSpeed { get; private set; }

		[field: SerializeField]
		public LayerMask PileClimbMask { get; private set; }

		[field: SerializeField]
		public float LookSensitivity { get; private set; }

		[field: SerializeField]
		public float PitchLimit { get; private set; }

		[field: SerializeField]
		public float Reach { get; private set; }

		[field: SerializeField]
		public float AimTolerance { get; private set; }

		[field: SerializeField]
		public LayerMask ReachMask { get; private set; }

		[field: SerializeField]
		public int CarryCapacity { get; private set; }

		[field: SerializeField]
		public float SendReach { get; private set; }

		[field: SerializeField]
		public float PocketDropInterval { get; private set; }

		[field: SerializeField]
		public float HandfulReach { get; private set; }

		[field: SerializeField]
		public float HandfulStashDelay { get; private set; }

		[field: SerializeField]
		public float FanRevealInterval { get; private set; }

		[field: SerializeField]
		public LocalizedString PickUpPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString ScratchPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString ClearFoilPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString StashPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString SendPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString SendStackPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString HandsFullPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString NoTicketsPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString ScannerFullPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString EnterCodePrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString PlacePrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString LiftPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString MoveHerePrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString SwapPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString PutBackPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString NotAPrizePrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString NoCodeTicketPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString PutAwayPrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString ReadNotePrompt { get; private set; }

		[field: SerializeField]
		public LocalizedString PutOnPrompt { get; private set; }

		[field: SerializeField]
		public float ZoomMagnification { get; private set; }

		[field: SerializeField]
		public float ZoomDuration { get; private set; }
	}
}
