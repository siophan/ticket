using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Cameras
{
	public class CameraShakeListener : CinemachineExtension, IInjectable
	{
		private const int GameTimeChannel = 1;

		private const int RealTimeChannel = 2;

		private readonly List<CinemachineImpulseManager.ImpulseEvent> realTimeImpulses;

		private ICameraService cameraService;

		private ISettingsService settingsService;

		private CameraShakesConfig config;

		private CinemachineImpulseListener.ImpulseReaction gameTimeReaction;

		private CinemachineImpulseListener.ImpulseReaction realTimeReaction;

		[Inject]
		private void Construct(ICameraService cameraService, ISettingsService settingsService, IConfigsProvider configsProvider)
		{
		}

		protected override void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		public void Play(CameraShakesConfig.ShakeConfig shake, Vector3 position)
		{
		}

		protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
		{
		}

		private void KeepRealTimeImpulsesOnRealTime()
		{
		}

		private void LimitShake(ref Vector3 offset, ref Quaternion turn)
		{
		}

		private void WeakenShakeIfReduced(ref Vector3 offset, ref Quaternion turn)
		{
		}

		private void ResetReactions()
		{
		}
	}
}
