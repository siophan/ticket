using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.EndlessVaults
{
	[CreateAssetMenu(fileName = "EndlessVaultsConfig", menuName = "Configs/EndlessVaultsConfig")]
	// [recovered] initializers from .ctor
	public class EndlessVaultsConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float BackDoorDelay { get; private set; } = 1.5f;

		[field: SerializeField]
		public float DoorShutClearance { get; private set; } = 1.5f;

		[field: SerializeField]
		public int RunFromVault { get; private set; } = 4;

		[field: SerializeField]
		public float RunTriggerSpeed { get; private set; } = 0.9f;

		[field: SerializeField]
		public int SelfStartVault { get; private set; } = 6;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float RunSettleTime { get; private set; } = 0.6f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float RunDuration { get; private set; } = 3.5f;

		[field: SerializeField]
		[field: Unit(Units.MetersPerSecond)]
		public float RunTopSpeed { get; private set; } = 16f;

		[field: SerializeField]
		public Ease RunEase { get; private set; } = Ease.InOutSine;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float RunSoundCrossfadeTime { get; private set; } = 1.5f;

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float WindFadeOutTime { get; private set; } = 3f;
	}
}
