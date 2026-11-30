using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Players
{
	[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/PlayerConfig")]
	// [recovered] initializers from .ctor; the two LayerMask initializers (call @4587D0, args lost) left default — the asset sets them
	public class PlayerConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float WalkSpeed { get; private set; } = 3.5f;

		[field: SerializeField]
		public float Acceleration { get; private set; } = 20f;

		[field: SerializeField]
		public float FirstFootstepDistance { get; private set; } = 0.1f;

		[field: SerializeField]
		public float FootstepDistance { get; private set; } = 1.2f;

		[field: SerializeField]
		public float JumpHeight { get; private set; } = 1f;

		[field: SerializeField]
		public float Gravity { get; private set; } = 20f;

		[field: SerializeField]
		public float FallGravityMultiplier { get; private set; } = 1.5f;

		[field: SerializeField]
		public float LandingFallHeight { get; private set; } = 0.5f;

		[field: SerializeField]
		public float PileClimbSpeed { get; private set; } = 2.5f;

		[field: SerializeField]
		public LayerMask PileClimbMask { get; private set; }

		[field: SerializeField]
		public float LookSensitivity { get; private set; } = 0.1f;

		[field: SerializeField]
		public float PitchLimit { get; private set; } = 80f;

		[field: SerializeField]
		public float Reach { get; private set; } = 2.5f;

		[field: SerializeField]
		public float AimTolerance { get; private set; } = 0.15f;

		[field: SerializeField]
		public LayerMask ReachMask { get; private set; }

		[field: SerializeField]
		public int CarryCapacity { get; private set; } = 2;

		[field: SerializeField]
		public float SendReach { get; private set; } = 3f;

		[field: SerializeField]
		public float PocketDropInterval { get; private set; } = 0.25f;

		[field: SerializeField]
		public float HandfulReach { get; private set; } = 1f;

		[field: SerializeField]
		public float HandfulStashDelay { get; private set; } = 0.8f;

		[field: SerializeField]
		public float FanRevealInterval { get; private set; } = 0.12f;

		[field: SerializeField]
		public LocalizedString PickUpPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString ScratchPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString ClearFoilPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString StashPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString SendPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString SendStackPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString HandsFullPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString NoTicketsPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString ScannerFullPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString EnterCodePrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString PlacePrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString LiftPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString MoveHerePrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString SwapPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString PutBackPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString NotAPrizePrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString NoCodeTicketPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString PutAwayPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString ReadNotePrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public LocalizedString PutOnPrompt { get; private set; } = new LocalizedString();

		[field: SerializeField]
		public float ZoomMagnification { get; private set; } = 1.25f;

		[field: SerializeField]
		public float ZoomDuration { get; private set; } = 0.2f;
	}
}
