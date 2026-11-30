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
		private float fadeOutSeconds;

		private IAudioService audioService;

		private ICameraService cameraService;

		private SoundsConfig.SoundConfig config;

		private SoundHandle playback;

		public bool IsEmitting { get; private set; }

		public bool IsListenerInRange { get; private set; }

		private float FadeOutSeconds => 0f;

		[Inject]
		private void Construct(IAudioService audioService, IConfigsProvider configsProvider, ICameraService cameraService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void TryStartEmitting()
		{
		}

		private void StartEmitting()
		{
		}

		private void StopEmitting()
		{
		}

		private void KeepLoopWithinEarshot()
		{
		}

		private void EnterListenerRange()
		{
		}

		private void ExitListenerRange()
		{
		}

		private void Play()
		{
		}

		private bool IsListenerCloserThan(float distance)
		{
			return false;
		}

		private SoundsConfig.SoundConfig FindSpatialConfig(SoundsConfig soundsConfig)
		{
			return null;
		}
	}
}
