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

		private readonly List<CinemachineImpulseManager.ImpulseEvent> realTimeImpulses = new List<CinemachineImpulseManager.ImpulseEvent>();

		private ICameraService cameraService;

		private ISettingsService settingsService;

		private CameraShakesConfig config;

		private CinemachineImpulseListener.ImpulseReaction gameTimeReaction;

		private CinemachineImpulseListener.ImpulseReaction realTimeReaction;

		// [recovered]
		[Inject]
		private void Construct(ICameraService cameraService, ISettingsService settingsService, IConfigsProvider configsProvider)
		{
			this.cameraService = cameraService;
			this.settingsService = settingsService;
			config = configsProvider.GetConfig<CameraShakesConfig>();
			ResetReactions();
			if (isActiveAndEnabled)
			{
				cameraService.AddShakeListener(this);
			}
		}

		// [recovered]
		protected override void OnEnable()
		{
			base.OnEnable();
			if (cameraService != null)
			{
				cameraService.AddShakeListener(this);
			}
		}

		// [recovered]
		private void OnDisable()
		{
			if (cameraService != null)
			{
				cameraService.RemoveShakeListener(this);
				CinemachineImpulseManager.Instance.Clear();
				realTimeImpulses.Clear();
				ResetReactions();
			}
		}

		// [recovered] (KeepRealTimeImpulsesOnRealTime inlined in the original)
		private void Update()
		{
			KeepRealTimeImpulsesOnRealTime();
		}

		// [recovered:inferred] the impulse velocity argument was lost; Vector3.down * Strength assumed (Cinemachine's default impulse direction)
		public void Play(CameraShakesConfig.ShakeConfig shake, Vector3 position)
		{
			CinemachineImpulseManager.ImpulseEvent impulseEvent = shake.Impulse.CreateAndReturnEvent(position, Vector3.down * shake.Strength);
			if (impulseEvent == null)
			{
				return;
			}
			impulseEvent.Channel = shake.IgnoreTimeScale ? RealTimeChannel : GameTimeChannel;
			if (shake.IgnoreTimeScale)
			{
				realTimeImpulses.Add(impulseEvent);
			}
		}

		// [recovered:inferred] structure follows CinemachineImpulseListener (two channels, game/real time); how the two impulses and reactions
		// are combined is garbled in the Cpp2IL output and reconstructed; an extra early-out on a CameraState field (+0x1C0) was not identified and is omitted
		protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
		{
			if (stage != CinemachineCore.Stage.Noise || !Application.isPlaying)
			{
				return;
			}
			// [recovered:fix] CinemachineBrain.OnSceneLoaded can run the pipeline on the additive level scene before
			// AssetsProvider.InjectAdditiveScene (a later sceneLoaded subscriber) has injected this listener; throwing here
			// aborts the sceneLoaded delegate chain so the whole scene stays uninjected (run 23 hang).
			if (config == null)
			{
				return;
			}
			Vector3 listenerPosition = state.GetCorrectedPosition();
			CinemachineImpulseManager impulseManager = CinemachineImpulseManager.Instance;
			impulseManager.GetImpulseAt(listenerPosition, false, GameTimeChannel, out Vector3 gamePosition, out Quaternion gameRotation);
			impulseManager.GetImpulseAt(listenerPosition, false, RealTimeChannel, out Vector3 realPosition, out Quaternion realRotation);
			gameTimeReaction.GetReaction(Time.deltaTime, gamePosition, out Vector3 gameReactionPosition, out Quaternion gameReactionRotation);
			realTimeReaction.GetReaction(Time.unscaledDeltaTime, realPosition, out Vector3 realReactionPosition, out Quaternion realReactionRotation);
			Vector3 offset = (gamePosition + realPosition) * config.Gain + gameReactionPosition + realReactionPosition;
			Quaternion turn = Quaternion.SlerpUnclamped(Quaternion.identity, gameRotation * realRotation, config.Gain) * gameReactionRotation * realReactionRotation;
			LimitShake(ref offset, ref turn);
			WeakenShakeIfReduced(ref offset, ref turn);
			state.PositionCorrection += state.RawOrientation * offset;
			state.OrientationCorrection = state.OrientationCorrection * turn;
		}

		// [recovered]
		private void KeepRealTimeImpulsesOnRealTime()
		{
			float lag = Time.unscaledDeltaTime - Time.deltaTime;
			for (int i = realTimeImpulses.Count - 1; i >= 0; i--)
			{
				realTimeImpulses[i].StartTime -= lag;
				if (realTimeImpulses[i].Expired)
				{
					realTimeImpulses.RemoveAt(i);
				}
			}
		}

		// [recovered] (Quaternion.Angle inlined in the original)
		private void LimitShake(ref Vector3 offset, ref Quaternion turn)
		{
			float maxOffset = config.MaxOffset;
			if (offset.sqrMagnitude > maxOffset * maxOffset)
			{
				offset = offset / offset.magnitude * maxOffset;
			}
			float angle = Quaternion.Angle(Quaternion.identity, turn);
			if (angle > config.MaxAngle)
			{
				turn = Quaternion.SlerpUnclamped(Quaternion.identity, turn, config.MaxAngle / angle);
			}
		}

		// [recovered] (the bool query is an unresolved interface call, read as IsOn(ReduceScreenShake))
		private void WeakenShakeIfReduced(ref Vector3 offset, ref Quaternion turn)
		{
			if (settingsService.IsOn(SettingId.ReduceScreenShake))
			{
				offset *= config.ReducedStrength;
				turn = Quaternion.SlerpUnclamped(Quaternion.identity, turn, config.ReducedStrength);
			}
		}

		// [recovered]
		private void ResetReactions()
		{
			gameTimeReaction = config.Reaction;
			realTimeReaction = config.Reaction;
		}
	}
}
