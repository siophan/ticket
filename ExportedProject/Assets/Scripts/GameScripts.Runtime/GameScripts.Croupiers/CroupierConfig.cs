using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Croupiers
{
	[CreateAssetMenu(fileName = "CroupierConfig", menuName = "Configs/CroupierConfig")]
	public class CroupierConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float RideSpeed { get; private set; } = 1.5f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float RideAcceleration { get; private set; } = 3f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float TurnSpeed { get; private set; } = 160f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float ReachHeight { get; private set; } = 0.8f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float MinReach { get; private set; } = 0.35f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float MaxReach { get; private set; } = 0.85f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float CoverCheckHeight { get; private set; } = 0.5f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public LayerMask CoverMask { get; private set; } = 1; // [recovered] initializer from .ctor (LayerMask from int 1)

		[field: SerializeField]
		public float PickDuration { get; private set; } = 2f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float ClearDuration { get; private set; } = 1f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public int TrayCapacity { get; private set; } = 10; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float UnloadInterval { get; private set; } = 0.2f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public int TicketsKeptPerMachine { get; private set; } = 2; // [recovered] initializer from .ctor

		[field: SerializeField]
		public int ScannerStackLimit { get; private set; } = 30; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float RestDuration { get; private set; } = 3f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float PlayerClearance { get; private set; } = 1.3f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float PlayerRadius { get; private set; } = 0.4f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float PlayerDetourRadius { get; private set; } = 1.3f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float CroupierClearance { get; private set; } = 0.8f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float CroupierWaitDuration { get; private set; } = 0.5f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float HigherCroupierWaitDuration { get; private set; } = 1.5f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float CardLeftAloneDuration { get; private set; } = 10f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float CheerCooldown { get; private set; } = 3f; // [recovered] initializer from .ctor

		[field: SerializeField]
		public float ProtestInterval { get; private set; } = 3f; // [recovered] initializer from .ctor
	}
}
