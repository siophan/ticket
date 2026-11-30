using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.Services.AudioService
{
	public class AudioService : MonoBehaviour, IAudioService, IService, IInjectable
	{
		private SoundsConfig soundsConfig;

		private GameObject soundEffectPrefab;

		// [recovered]
		private readonly Dictionary<SoundId, Sound> soundEffects = new Dictionary<SoundId, Sound>();

		private Sound currentMusic;

		private SoundVoicePool voicePool;

		private IAssetsProvider assetsProvider;

		private IPlayerProgressService playerProgressService;

		private IConfigsProvider configsProvider;

		private ISettingsService settingsService;

		private ICameraService cameraService;

		private const float SilentDecibels = -80f;

		public AudioSource MainAudioSource { get; private set; }

		// [recovered]
		public bool IsSoundEnabled
		{
			get
			{
				return playerProgressService.PlayerProgress.IsSoundEnabled && !soundsConfig.MuteAllSounds;
			}
			private set
			{
				playerProgressService.PlayerProgress.IsSoundEnabled = value;
			}
		}

		public bool IsReady { get; private set; }

		// [recovered]
		public bool HasFreeVoice => IsReady && voicePool.HasFreeVoice;

		// [recovered]
		public event Action<bool> OnSoundToggled;

		// [recovered]
		[Inject]
		public void Construct(IAssetsProvider assetsProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, ISettingsService settingsService, ICameraService cameraService)
		{
			this.settingsService = settingsService;
			this.cameraService = cameraService;
			this.configsProvider = configsProvider;
			this.playerProgressService = playerProgressService;
			this.assetsProvider = assetsProvider;
		}

		// [recovered]
		public async UniTask Initialize()
		{
			soundsConfig = configsProvider.GetConfig<SoundsConfig>();
			await LoadSoundEffectsPrefabs();
			await CreateMainAudioSource();
			await CreateVoicePool(this.GetCancellationTokenOnDestroy());
			FollowVolumeSettings();
			FollowOutputDevice();
			LoadSoundSettings();
			IsReady = true;
		}

		// [recovered]
		private async Task LoadSoundEffectsPrefabs()
		{
			soundEffectPrefab = await assetsProvider.Load<GameObject>(soundsConfig.SoundEffectPrefab);
		}

		// [recovered]
		private async Task CreateMainAudioSource()
		{
			if (!MainAudioSource)
			{
				MainAudioSource = await assetsProvider.InstantiateAsync<AudioSource>(soundsConfig.MainAudioSourcePrefab);
				MainAudioSource.transform.SetParent(transform, false);
				MainAudioSource.outputAudioMixerGroup = soundsConfig.MainSourceOutput;
			}
		}

		// [recovered] (pool capacity = AudioConfiguration.numRealVoices)
		private async UniTask CreateVoicePool(CancellationToken cancellationToken)
		{
			GameObject voicePrefab = await assetsProvider.Load<GameObject>(soundsConfig.SoundVoicePrefab).AttachExternalCancellation(cancellationToken);
			voicePool = new SoundVoicePool(voicePrefab.GetComponent<SoundVoice>(), transform, AudioSettings.GetConfiguration().numRealVoices);
		}

		// [recovered]
		private void FollowVolumeSettings()
		{
			for (int i = 0; i < soundsConfig.MixerVolumes.Length; i++)
			{
				SoundsConfig.MixerVolume mixerVolume = soundsConfig.MixerVolumes[i];
				float value = settingsService.GetValue(mixerVolume.Setting);
				float decibels = SilentDecibels;
				if (value > 0f)
				{
					decibels = Mathf.Log10(value) * 20f;
					if (!(decibels > SilentDecibels))
					{
						decibels = SilentDecibels;
					}
				}
				soundsConfig.Mixer.SetFloat(mixerVolume.ExposedParameter, decibels);
			}
			settingsService.OnSettingChanged -= ApplyVolumeSetting;
			settingsService.OnSettingChanged += ApplyVolumeSetting;
		}

		// [recovered]
		private void FollowOutputDevice()
		{
			AudioSettings.OnAudioConfigurationChanged -= RestartStoppedLoops;
			AudioSettings.OnAudioConfigurationChanged += RestartStoppedLoops;
		}

		// [recovered]
		private void OnDestroy()
		{
			settingsService.OnSettingChanged -= ApplyVolumeSetting;
			AudioSettings.OnAudioConfigurationChanged -= RestartStoppedLoops;
		}

		// [recovered]
		private void RestartStoppedLoops(bool deviceWasChanged)
		{
			foreach (Sound sound in soundEffects.Values)
			{
				sound.RestartStoppedLoop();
			}
		}

		// [recovered]
		private void ApplyVolumeSetting(SettingId id)
		{
			for (int i = 0; i < soundsConfig.MixerVolumes.Length; i++)
			{
				if (soundsConfig.MixerVolumes[i].Setting == id)
				{
					ApplyVolume(soundsConfig.MixerVolumes[i]);
				}
			}
		}

		// [recovered] (lower clamp constant read from rdata; -80 dB as in FollowVolumeSettings)
		private void ApplyVolume(SoundsConfig.MixerVolume mixerVolume)
		{
			float value = settingsService.GetValue(mixerVolume.Setting);
			float decibels;
			if (value > 0f)
			{
				decibels = Mathf.Max(Mathf.Log10(value) * 20f, SilentDecibels);
			}
			else
			{
				decibels = SilentDecibels;
			}
			soundsConfig.Mixer.SetFloat(mixerVolume.ExposedParameter, decibels);
		}

		// [recovered]
		private void Prewarm()
		{
			if (!playerProgressService.PlayerProgress.IsSoundEnabled || soundsConfig.MuteAllSounds)
			{
				return;
			}
			foreach (KeyValuePair<SoundId, SoundsConfig.SoundConfig> pair in soundsConfig.Configs)
			{
				if (pair.Value.Prewarm || pair.Value.PlayOnAwake)
				{
					CreateSoundEffect(pair.Key);
				}
				TryInitializeMusic(pair);
			}
		}

		// [recovered]
		private void TryInitializeMusic(KeyValuePair<SoundId, SoundsConfig.SoundConfig> configData)
		{
			if (!configData.Key.ToString().Contains("Music"))
			{
				return;
			}
			if (configData.Value.Loop && configData.Value.PlayOnAwake)
			{
				currentMusic = soundEffects[configData.Key];
			}
		}

		// [recovered]
		private void CreateSoundEffect(SoundId id)
		{
			SoundsConfig.SoundConfig config = soundsConfig.Configs[id];
			GameObject gameObject = GameScripts.Services.AssetsProvider.AssetsProvider.Instantiate(soundEffectPrefab);
			Sound sound = gameObject.GetComponent<Sound>();
			sound.transform.SetParent(transform, false);
			sound.name = $"{id}Sound";
			sound.Initialize(config);
			soundEffects.TryAdd(config.Id, sound);
		}

		// [recovered]
		private void DestroySoundEffect(Sound sound)
		{
			if (soundEffects.TryGetValue(sound.Config.Id, out Sound value))
			{
				Destroy(value.gameObject);
				soundEffects.Remove(sound.Config.Id);
			}
		}

		// [recovered]
		private void DestroyAllSoundEffects()
		{
			foreach (Sound sound in soundEffects.Values)
			{
				Destroy(sound.gameObject);
			}
			soundEffects.Clear();
		}

		// [recovered]
		public Sound GetSoundEffect(SoundId soundId)
		{
			if (soundEffects.TryGetValue(soundId, out Sound value))
			{
				return value;
			}
			CreateSoundEffect(soundId);
			return soundEffects[soundId];
		}

		// [recovered]
		public void Play(SoundId soundId)
		{
			if (playerProgressService.PlayerProgress.IsSoundEnabled && !soundsConfig.MuteAllSounds)
			{
				GetSoundEffect(soundId).Play();
			}
		}

		// [recovered]
		public SoundHandle PlayAt(SoundId soundId, Vector3 position, float volumeScale = 1f)
		{
			return PlaySpatial(soundId, position, null, volumeScale);
		}

		// [recovered]
		public SoundHandle PlayAtListener(SoundId soundId, float volumeScale = 1f)
		{
			if (!IsReady || !IsSoundEnabled)
			{
				return default;
			}
			return PlayAttached(soundId, cameraService.MainCamera.transform, volumeScale);
		}

		// [recovered]
		public SoundHandle PlayAttached(SoundId soundId, Transform target, float volumeScale = 1f)
		{
			if (!IsReady || !IsSoundEnabled || !(target != null))
			{
				return default;
			}
			return PlaySpatial(soundId, target.position, target, volumeScale);
		}

		// [recovered]
		private SoundHandle PlaySpatial(SoundId soundId, Vector3 position, Transform target, float volumeScale)
		{
			if (!IsReady || !IsSoundEnabled)
			{
				return default;
			}
			Sound sound = GetSoundEffect(soundId);
			SoundsConfig.SoundConfig config = sound.Config;
			if (config.IsSpatial)
			{
				if (voicePool.TryRent(config.Priority, out SoundVoice voice))
				{
					return sound.PlayOnVoice(voice, position, target, volumeScale);
				}
			}
			else
			{
				Debug.LogError(string.Format("{0} is not marked spatial in {1}. Play it with {2}.", soundId, "SoundsConfig", "Play"));
			}
			return default;
		}

		// [recovered]
		public void Stop(SoundId soundId)
		{
			voicePool?.Stop(soundId);
			if (soundEffects.TryGetValue(soundId, out Sound value) && (bool)value)
			{
				value.Stop();
			}
		}

		// [recovered]
		public void SetVolumeScale(SoundId soundId, float volumeScale)
		{
			voicePool?.SetVolumeScale(soundId, volumeScale);
			if (soundEffects.TryGetValue(soundId, out Sound value) && (bool)value)
			{
				value.SetVolumeScale(volumeScale);
			}
		}

		// [recovered]
		public void PlayMusic(SoundId musicId)
		{
			if (!playerProgressService.PlayerProgress.IsSoundEnabled || soundsConfig.MuteAllSounds)
			{
				return;
			}
			SoundId soundId = musicId;
			if (musicId == SoundId.VaultMusic && !soundsConfig.Contains(musicId))
			{
				soundId = SoundId.GameplayMusic;
			}
			Sound sound = GetSoundEffect(soundId);
			if (sound != currentMusic)
			{
				if ((bool)currentMusic)
				{
					currentMusic.Stop();
				}
				currentMusic = sound;
				currentMusic.Play();
			}
		}

		// [recovered]
		public void ToggleSounds()
		{
			if (playerProgressService.PlayerProgress.IsSoundEnabled && !soundsConfig.MuteAllSounds)
			{
				IsSoundEnabled = false;
				voicePool.ReleaseAll();
				DestroyAllSoundEffects();
			}
			else
			{
				IsSoundEnabled = true;
				Prewarm();
			}
			OnSoundToggled?.Invoke(IsSoundEnabled);
		}

		// [recovered]
		public void EnableSound()
		{
			IsSoundEnabled = true;
			Prewarm();
		}

		// [recovered]
		public void DisableSound()
		{
			IsSoundEnabled = false;
			voicePool.ReleaseAll();
			DestroyAllSoundEffects();
		}

		// [recovered]
		public void DisableSoundSilently()
		{
			voicePool.ReleaseAll();
			DestroyAllSoundEffects();
		}

		// [recovered]
		public void EnableSoundSilently()
		{
			Prewarm();
		}

		// [recovered]
		private void LoadSoundSettings()
		{
			if (playerProgressService.PlayerProgress.IsSoundEnabled && !soundsConfig.MuteAllSounds)
			{
				Prewarm();
				return;
			}
			voicePool.ReleaseAll();
			DestroyAllSoundEffects();
		}
	}
}
