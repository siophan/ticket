using Cysharp.Threading.Tasks;
using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.AudioService
{
	public interface IAudioService : IService, IInjectable
	{
		bool IsSoundEnabled { get; }

		AudioSource MainAudioSource { get; }

		bool IsReady { get; }

		bool HasFreeVoice { get; }

		void ToggleSounds();

		UniTask Initialize();

		void Play(SoundId soundId);

		SoundHandle PlayAt(SoundId soundId, Vector3 position, float volumeScale = 1f);

		SoundHandle PlayAtListener(SoundId soundId, float volumeScale = 1f);

		SoundHandle PlayAttached(SoundId soundId, Transform target, float volumeScale = 1f);

		void Stop(SoundId soundId);

		void SetVolumeScale(SoundId soundId, float volumeScale);

		Sound GetSoundEffect(SoundId soundId);

		void EnableSound();

		void DisableSound();

		void DisableSoundSilently();

		void EnableSoundSilently();

		void PlayMusic(SoundId musicId);
	}
}
