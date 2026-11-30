using System;
using GameScripts.Services.ConfigsProvider;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Cameras
{
	[CreateAssetMenu(fileName = "CameraShakesConfig", menuName = "Configs/CameraShakesConfig")]
	public class CameraShakesConfig : ConfigsContainerDictionary<CameraShakesConfig.ShakeConfig, CameraShakeId>
	{
		[Serializable]
		public class ShakeConfig
		{
			[field: SerializeField]
			public bool Enabled { get; private set; }

			[field: SerializeField]
			public float Strength { get; private set; }

			[field: SerializeField]
			public float Cooldown { get; private set; }

			[field: SerializeField]
			public bool IgnoreTimeScale { get; private set; }

			[field: SerializeField]
			public CinemachineImpulseDefinition Impulse { get; private set; }
		}

		[field: SerializeField]
		public float Gain { get; private set; }

		[field: SerializeField]
		public CinemachineImpulseListener.ImpulseReaction Reaction { get; private set; }

		[field: SerializeField]
		public float MaxOffset { get; private set; }

		[field: SerializeField]
		public float MaxAngle { get; private set; }

		[field: SerializeField]
		public float ReducedStrength { get; private set; }

		private void OnValidate()
		{
		}
	}
}
