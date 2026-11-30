using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.EndlessVaults
{
	[CreateAssetMenu(fileName = "EndlessVaultsConfig", menuName = "Configs/EndlessVaultsConfig")]
	public class EndlessVaultsConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float BackDoorDelay { get; private set; }

		[field: SerializeField]
		public float DoorShutClearance { get; private set; }

		[field: SerializeField]
		public int RunFromVault { get; private set; }

		[field: SerializeField]
		public float RunTriggerSpeed { get; private set; }

		[field: SerializeField]
		public int SelfStartVault { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float RunSettleTime { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float RunDuration { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.MetersPerSecond)]
		public float RunTopSpeed { get; private set; }

		[field: SerializeField]
		public Ease RunEase { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float RunSoundCrossfadeTime { get; private set; }

		[field: SerializeField]
		[field: Unit(Units.Second)]
		public float WindFadeOutTime { get; private set; }
	}
}
