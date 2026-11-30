using System;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;
using UnityEngine.Serialization;

namespace GameScripts.Services.AudioService
{
	[CreateAssetMenu(fileName = "SoundsConfig", menuName = "Configs/SoundsConfig")]
	public class SoundsConfig : ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>
	{
		[Serializable]
		public class SoundConfig
		{
			public enum PlayOrderTypes
			{
				Random,
				Loop
			}

			public enum SourceTypes
			{
				MainSource,
				OwnSource
			}

			[FormerlySerializedAs("SourceType")]
			[SerializeField]
			private SourceTypes sourceType;

			[SerializeField]
			private bool useRandomVolume;

			[SerializeField]
			private float volume;

			[SerializeField]
			private Vector2 volumeRandom;

			[SerializeField]
			private bool useRandomPitch;

			[SerializeField]
			private float pitch;

			[SerializeField]
			private Vector2 pitchRandom;

			[SerializeField]
			private bool isSpatial;

			private const float MinVolume = 0f;

			private const float MaxVolume = 1f;

			private const float MinPitch = -3f;

			private const float MaxPitch = 3f;

			[field: SerializeField]
			public SoundId Id { get; private set; }

			[field: SerializeField]
			[field: RequiredListLength(MinLength = 1)]
			public AssetReference[] Clips { get; private set; }

			[field: SerializeField]
			public PlayOrderTypes PlayOrderType { get; private set; }

			[field: SerializeField]
			public bool IsPlaylist { get; private set; }

			[field: SerializeField]
			public bool Prewarm { get; private set; }

			[field: SerializeField]
			public bool PlayOnAwake { get; private set; }

			[field: SerializeField]
			public bool Loop { get; private set; }

			[field: SerializeField]
			public bool RandomizeStartTime { get; private set; }

			[field: SerializeField]
			public AudioMixerGroup Output { get; private set; }

			[field: SerializeField]
			public bool IsFullGameOnly { get; private set; }

			[field: SerializeField]
			public float MinDistance { get; private set; }

			[field: SerializeField]
			public float MaxDistance { get; private set; }

			[field: SerializeField]
			public AudioRolloffMode Rolloff { get; private set; }

			[field: SerializeField]
			public int Priority { get; private set; }

			public bool IsSpatial => false;

			public SourceTypes SourceType => SourceTypes.MainSource;

			public float Volume => 0f;

			public float Pitch => 0f;

			public bool CanPlayAsOneShot()
			{
				return false;
			}

			public bool CanOnlyPlayAsClip()
			{
				return false;
			}
		}

		[Serializable]
		public class MixerVolume
		{
			[field: SerializeField]
			public SettingId Setting { get; private set; }

			[field: SerializeField]
			public string ExposedParameter { get; private set; }
		}

		[field: SerializeField]
		public AssetReference MainAudioSourcePrefab { get; private set; }

		[field: SerializeField]
		public AssetReference SoundEffectPrefab { get; private set; }

		[field: SerializeField]
		public AssetReference SoundVoicePrefab { get; private set; }

		[field: SerializeField]
		public bool MuteAllSounds { get; private set; }

		[field: SerializeField]
		public AudioMixer Mixer { get; private set; }

		[field: SerializeField]
		public AudioMixerGroup MainSourceOutput { get; private set; }

		[field: SerializeField]
		public MixerVolume[] MixerVolumes { get; private set; }
	}
}
