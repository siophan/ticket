using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Croupiers
{
	[CreateAssetMenu(fileName = "CroupierConfig", menuName = "Configs/CroupierConfig")]
	public class CroupierConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float RideSpeed { get; private set; }

		[field: SerializeField]
		public float RideAcceleration { get; private set; }

		[field: SerializeField]
		public float TurnSpeed { get; private set; }

		[field: SerializeField]
		public float ReachHeight { get; private set; }

		[field: SerializeField]
		public float MinReach { get; private set; }

		[field: SerializeField]
		public float MaxReach { get; private set; }

		[field: SerializeField]
		public float CoverCheckHeight { get; private set; }

		[field: SerializeField]
		public LayerMask CoverMask { get; private set; }

		[field: SerializeField]
		public float PickDuration { get; private set; }

		[field: SerializeField]
		public float ClearDuration { get; private set; }

		[field: SerializeField]
		public int TrayCapacity { get; private set; }

		[field: SerializeField]
		public float UnloadInterval { get; private set; }

		[field: SerializeField]
		public int TicketsKeptPerMachine { get; private set; }

		[field: SerializeField]
		public int ScannerStackLimit { get; private set; }

		[field: SerializeField]
		public float RestDuration { get; private set; }

		[field: SerializeField]
		public float PlayerClearance { get; private set; }

		[field: SerializeField]
		public float PlayerRadius { get; private set; }

		[field: SerializeField]
		public float PlayerDetourRadius { get; private set; }

		[field: SerializeField]
		public float CroupierClearance { get; private set; }

		[field: SerializeField]
		public float CroupierWaitDuration { get; private set; }

		[field: SerializeField]
		public float HigherCroupierWaitDuration { get; private set; }

		[field: SerializeField]
		public float CardLeftAloneDuration { get; private set; }

		[field: SerializeField]
		public float CheerCooldown { get; private set; }

		[field: SerializeField]
		public float ProtestInterval { get; private set; }
	}
}
