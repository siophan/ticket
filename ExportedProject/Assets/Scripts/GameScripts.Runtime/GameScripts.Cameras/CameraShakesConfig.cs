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
			public bool Enabled { get; private set; } = true;

			[field: SerializeField]
			public float Strength { get; private set; } = 0.15f;

			[field: SerializeField]
			public float Cooldown { get; private set; } = 0.1f;

			[field: SerializeField]
			public bool IgnoreTimeScale { get; private set; }

			[field: SerializeField]
			public CinemachineImpulseDefinition Impulse { get; private set; } = new CinemachineImpulseDefinition
			{
				ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump,
				ImpulseDuration = 0.18f,
				ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Dissipating,
				DissipationRate = 0.5f,
				DissipationDistance = 8f
			};
		}

		[field: SerializeField]
		public float Gain { get; private set; } = 0.02f;

		[field: SerializeField]
		public CinemachineImpulseListener.ImpulseReaction Reaction { get; private set; }

		[field: SerializeField]
		public float MaxOffset { get; private set; } = 0.05f;

		[field: SerializeField]
		public float MaxAngle { get; private set; } = 2.5f;

		[field: SerializeField]
		public float ReducedStrength { get; private set; } = 0.3f;

		// [recovered]
		private void OnValidate()
		{
			foreach (ShakeConfig config in Configs.Values)
			{
				config.Impulse.OnValidate();
			}
		}
	}
}
