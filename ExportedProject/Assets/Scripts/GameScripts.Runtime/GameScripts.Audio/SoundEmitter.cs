using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Audio
{
	[DisallowMultipleComponent]
	public class SoundEmitter : MonoBehaviour, IInjectable
	{
		private const float ReleaseDistanceFactor = 1.1f;

		[SerializeField]
		private SoundId sound;

		[SerializeField]
		private float fadeOutSeconds = 0.3f; // [recovered]

		private IAudioService audioService;

		private ICameraService cameraService;

		private SoundsConfig.SoundConfig config;

		private SoundHandle playback;

		public bool IsEmitting { get; private set; }

		public bool IsListenerInRange { get; private set; }

		private float FadeOutSeconds => gameObject.scene.isLoaded ? fadeOutSeconds : 0f; // [recovered]

		[Inject]
		private void Construct(IAudioService audioService, IConfigsProvider configsProvider, ICameraService cameraService)
		{
			// [recovered]
			this.audioService = audioService;
			this.cameraService = cameraService;
			config = FindSpatialConfig(configsProvider.GetConfig<SoundsConfig>());
			TryStartEmitting();
		}

		// [recovered]
		private void OnEnable()
		{
			TryStartEmitting();
		}

		// [recovered] (StopEmitting inlined)
		private void OnDisable()
		{
			StopEmitting();
		}

		// [recovered]
		private void Update()
		{
			TryStartEmitting();
			if (IsEmitting && config.Loop)
			{
				KeepLoopWithinEarshot();
			}
		}

		// [recovered] (IAudioService slot 2 = IsReady; StartEmitting inlined)
		private void TryStartEmitting()
		{
			if (audioService != null && audioService.IsReady)
			{
				StartEmitting();
			}
		}

		// [recovered]
		private void StartEmitting()
		{
			if (IsEmitting || config == null || !isActiveAndEnabled)
			{
				return;
			}
			IsEmitting = true;
			if (!config.Loop)
			{
				Play();
			}
			else
			{
				KeepLoopWithinEarshot();
			}
		}

		// [recovered]
		private void StopEmitting()
		{
			if (IsEmitting)
			{
				IsEmitting = false;
				playback.Stop(FadeOutSeconds);
			}
		}

		// [recovered] (Enter/ExitListenerRange inlined; IAudioService slot 2 = IsReady, slot 3 = HasFreeVoice)
		private void KeepLoopWithinEarshot()
		{
			if (!IsListenerInRange)
			{
				if (IsListenerCloserThan(config.MaxDistance))
				{
					EnterListenerRange();
				}
				return;
			}
			if (!IsListenerCloserThan(config.MaxDistance * ReleaseDistanceFactor))
			{
				ExitListenerRange();
				return;
			}
			if (!playback.IsActive && audioService.IsReady && audioService.HasFreeVoice)
			{
				Play();
			}
		}

		// [recovered]
		private void EnterListenerRange()
		{
			IsListenerInRange = true;
			Play();
		}

		// [recovered]
		private void ExitListenerRange()
		{
			IsListenerInRange = false;
			playback.Stop(FadeOutSeconds);
		}

		// [recovered] (IAudioService slot 9 = PlayAttached)
		private void Play()
		{
			playback = audioService.PlayAttached(sound, transform);
		}

		// [recovered] (ICameraService slot 0 = MainCamera)
		private bool IsListenerCloserThan(float distance)
		{
			if (cameraService == null)
			{
				return false;
			}
			var listener = cameraService.MainCamera;
			if (listener == null)
			{
				return false;
			}
			return distance * distance >= (listener.transform.position - transform.position).sqrMagnitude;
		}

		// [recovered]
		private SoundsConfig.SoundConfig FindSpatialConfig(SoundsConfig soundsConfig)
		{
			if (!soundsConfig.Contains(sound))
			{
				Debug.LogError(string.Format("{0} on {1}: {2} has no entry in {3}.", "SoundEmitter", name, sound, "SoundsConfig"), this);
				return null;
			}
			SoundsConfig.SoundConfig soundConfig = soundsConfig.GetConfig(sound);
			if (soundConfig.IsSpatial)
			{
				return soundConfig;
			}
			Debug.LogError(string.Format("{0} on {1}: enable Spatial on {2} in {3}.", "SoundEmitter", name, sound, "SoundsConfig"), this);
			return null;
		}
	}
}
