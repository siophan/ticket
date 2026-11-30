using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.AudioService;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Audio
{
	public class Sound : MonoBehaviour, IInjectable
	{
		private AudioSource audioSource;

		private readonly List<AudioClip> clips = new List<AudioClip>(); // [recovered]

		private IAudioService audioService;

		private IAssetsProvider assetsProvider;

		private int currentSoundIndex;

		private float playVolume;

		private float volumeScale = 1f; // [recovered]

		private int lastPlaylistClipIndex = -1; // [recovered]

		private CancellationTokenSource clipEndCancellation;

		private bool isLoopStarted;

		private const float MaxStartPosition = 0.9f;

		private bool IsReady => clips.Count > 0; // [recovered]

		public SoundsConfig.SoundConfig Config { get; private set; }

		private event Action OnReady;

		[Inject]
		private void Construct(IAudioService audioService, IAssetsProvider assetsProvider)
		{
			// [recovered]
			this.assetsProvider = assetsProvider;
			this.audioService = audioService;
		}

		// [recovered] (TrySetLoop and TryAutoPlay inlined)
		public void Initialize(SoundsConfig.SoundConfig config)
		{
			Config = config;
			if (!config.IsSpatial)
			{
				InitializeAudioSource();
				LoadClips().Forget();
				TrySetLoop();
				TryAutoPlay();
			}
			else
			{
				LoadClips().Forget();
			}
		}

		// [recovered] (IAudioService slot 1 = MainAudioSource)
		private void InitializeAudioSource()
		{
			if (Config.SourceType == SoundsConfig.SoundConfig.SourceTypes.MainSource)
			{
				audioSource = audioService.MainAudioSource;
				return;
			}
			audioSource = GetComponent<AudioSource>();
			if (!audioSource)
			{
				audioSource = gameObject.AddComponent<AudioSource>();
				audioSource.bypassEffects = true;
				audioSource.bypassListenerEffects = true;
				audioSource.bypassReverbZones = true;
				audioSource.playOnAwake = false;
				audioSource.loop = false;
			}
			audioSource.outputAudioMixerGroup = Config.Output;
		}

		// [recovered]
		private async UniTask LoadClips()
		{
			List<UniTask<AudioClip>> loads = new List<UniTask<AudioClip>>(Config.Clips.Length);
			for (int i = 0; i < Config.Clips.Length; i++)
			{
				loads.Add(LoadAudioClipAsync(Config.Clips[i]));
			}
			AudioClip[] loaded = await UniTask.WhenAll(loads);
			clips.AddRange(loaded);
			OnReady?.Invoke();
		}

		// [recovered] (IAssetsProvider slot 3 = Release)
		private void ReleaseClips()
		{
			for (int i = 0; i < Config.Clips.Length; i++)
			{
				assetsProvider.Release(Config.Clips[i]);
			}
			clips.Clear();
		}

		// [recovered]
		private async UniTask<AudioClip> LoadAudioClipAsync(AssetReference reference)
		{
			return await assetsProvider.Load<AudioClip>(reference);
		}

		// [recovered] (CancelWaitForClipEnd inlined)
		private void OnDestroy()
		{
			CancelWaitForClipEnd();
			ReleaseClips();
		}

		// [recovered]
		private void TryAutoPlay()
		{
			if (Config.PlayOnAwake)
			{
				Play();
			}
		}

		// [recovered] (the lambda inlines UpdatePitch, GetNextPlaylistClip, UpdatePlayStartTime, UpdateVolume, WaitForClipEnd)
		public void Play()
		{
			if (Config.IsSpatial)
			{
				Debug.LogError(string.Format("{0} is a spatial sound. Play it with {1}.{2} or {3} or {4}.", Config.Id, "IAudioService", "PlayAt", "PlayAttached", "PlayAtListener"));
				return;
			}
			RunWhenReady(() =>
			{
				UpdatePitch();
				if (Config.CanPlayAsOneShot())
				{
					audioSource.PlayOneShot(GetNextClip(), Config.Volume * volumeScale);
					return;
				}
				audioSource.clip = Config.IsPlaylist ? GetNextPlaylistClip() : GetNextClip();
				UpdatePlayStartTime();
				UpdateVolume();
				audioSource.Play();
				isLoopStarted = Config.Loop || Config.IsPlaylist;
				if (Config.IsPlaylist)
				{
					WaitForClipEnd();
				}
			});
		}

		// [recovered] (RollVariation, SoundVoice.Reserve and SoundVoice.SetVolumeScale inlined)
		public SoundHandle PlayOnVoice(SoundVoice voice, Vector3 position, Transform target, float volumeScale)
		{
			if (!Config.IsSpatial)
			{
				Debug.LogError(string.Format("{0} is not marked spatial in {1}. Play it with {2}.{3}.", Config.Id, "SoundsConfig", "IAudioService", "Play"));
				return default(SoundHandle);
			}
			SoundVariation variation = RollVariation(volumeScale);
			int playbackId = voice.Reserve(position, target, Config.Id, Config.Priority);
			voice.SetVolumeScale(this.volumeScale);
			RunWhenReady(() => voice.Play(playbackId, clips[variation.ClipIndex], Config, variation.Volume, variation.Pitch, variation.StartPosition));
			return new SoundHandle(voice, playbackId);
		}

		// [recovered]
		private SoundVariation RollVariation(float volumeScale)
		{
			int clipIndex = GetNextClipIndex();
			float volume = Config.Volume * volumeScale;
			float pitch = Config.Pitch;
			float startPosition = Config.RandomizeStartTime ? UnityEngine.Random.Range(0f, MaxStartPosition) : 0f;
			return new SoundVariation(clipIndex, volume, pitch, startPosition);
		}

		// [recovered]
		public void Stop()
		{
			OnReady = null;
			isLoopStarted = false;
			CancelWaitForClipEnd();
			if (!Config.IsSpatial)
			{
				audioSource.Stop();
			}
		}

		// [recovered]
		public void RestartStoppedLoop()
		{
			if (isLoopStarted && !audioSource.isPlaying)
			{
				Play();
			}
		}

		// [recovered]
		public void SetVolumeScale(float volumeScale)
		{
			this.volumeScale = volumeScale;
			if (!Config.IsSpatial && Config.SourceType == SoundsConfig.SoundConfig.SourceTypes.OwnSource)
			{
				ApplyVolume();
			}
		}

		// [recovered]
		private void WaitForClipEnd()
		{
			CancelWaitForClipEnd();
			clipEndCancellation = new CancellationTokenSource();
			PlayNextClipAtEnd(clipEndCancellation.Token).Forget();
		}

		// [recovered]
		private void CancelWaitForClipEnd()
		{
			if (clipEndCancellation != null)
			{
				clipEndCancellation.Cancel();
				clipEndCancellation.Dispose();
				clipEndCancellation = null;
			}
		}

		// [recovered]
		private async UniTaskVoid PlayNextClipAtEnd(CancellationToken cancellationToken)
		{
			await UniTask.WaitUntil(() => audioSource.isPlaying, PlayerLoopTiming.Update, cancellationToken);
			await UniTask.WaitWhile(() => audioSource.isPlaying, PlayerLoopTiming.Update, cancellationToken);
			Play();
		}

		// [recovered]
		private void RunWhenReady(Action action)
		{
			if (IsReady)
			{
				action();
				return;
			}
			void Handler()
			{
				OnReady -= Handler;
				action();
			}
			OnReady += Handler;
		}

		// [recovered]
		private void UpdatePitch()
		{
			audioSource.pitch = Config.Pitch;
		}

		// [recovered]
		private void ResetPitch()
		{
			audioSource.pitch = 1f;
		}

		// [recovered]
		private void UpdatePlayStartTime()
		{
			if (Config.RandomizeStartTime)
			{
				RandomizePlayStartTime();
			}
			else
			{
				ResetPlayStartTime();
			}
		}

		// [recovered]
		private void RandomizePlayStartTime()
		{
			audioSource.time = UnityEngine.Random.Range(0f, audioSource.clip.length);
		}

		// [recovered]
		private void ResetPlayStartTime()
		{
			audioSource.time = 0f;
		}

		// [recovered]
		private void UpdateVolume()
		{
			playVolume = Config.Volume;
			ApplyVolume();
		}

		// [recovered]
		private void ApplyVolume()
		{
			audioSource.volume = playVolume * volumeScale;
		}

		// [recovered]
		private AudioClip GetNextClip()
		{
			return clips[GetNextClipIndex()];
		}

		// [recovered] (avoids repeating the last clip when there is more than one)
		private AudioClip GetNextPlaylistClip()
		{
			int index = GetNextClipIndex();
			while (index == lastPlaylistClipIndex && Config.Clips.Length > 1)
			{
				index = GetNextClipIndex();
			}
			lastPlaylistClipIndex = index;
			return clips[index];
		}

		// [recovered]
		private int GetNextClipIndex()
		{
			if (Config.PlayOrderType == SoundsConfig.SoundConfig.PlayOrderTypes.Random)
			{
				return UnityEngine.Random.Range(0, Config.Clips.Length);
			}
			return GetNextInOrderClipIndex();
		}

		// [recovered]
		private int GetNextInOrderClipIndex()
		{
			int index = currentSoundIndex;
			currentSoundIndex++;
			if (currentSoundIndex > Config.Clips.Length - 1)
			{
				currentSoundIndex = 0;
			}
			return index;
		}

		// [recovered]
		private void TrySetLoop()
		{
			audioSource.loop = Config.Loop && !Config.IsPlaylist;
		}
	}
}
