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
			private float volume = 0.5f; // [recovered]

			[SerializeField]
			private Vector2 volumeRandom = new Vector2(0.4f, 0.5f); // [recovered]

			[SerializeField]
			private bool useRandomPitch = true; // [recovered]

			[SerializeField]
			private float pitch = 1f; // [recovered]

			[SerializeField]
			private Vector2 pitchRandom = new Vector2(0.9f, 1.1f); // [recovered]

			[SerializeField]
			private bool isSpatial = true; // [recovered]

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
			public float MinDistance { get; private set; } = 0.5f; // [recovered]

			[field: SerializeField]
			public float MaxDistance { get; private set; } = 5f; // [recovered]

			[field: SerializeField]
			public AudioRolloffMode Rolloff { get; private set; }

			[field: SerializeField]
			public int Priority { get; private set; } = 128; // [recovered]

			// [recovered]
			public bool IsSpatial => isSpatial;

			// [recovered]
			public SourceTypes SourceType => !Loop && !RandomizeStartTime && !IsPlaylist ? sourceType : SourceTypes.OwnSource;

			// [recovered]
			public float Volume => useRandomVolume ? UnityEngine.Random.Range(volumeRandom.x, volumeRandom.y) : volume;

			// [recovered]
			public float Pitch => useRandomPitch ? UnityEngine.Random.Range(pitchRandom.x, pitchRandom.y) : pitch;

			// [recovered]
			public bool CanPlayAsOneShot()
			{
				return !Loop && !RandomizeStartTime && !IsPlaylist;
			}

			// [recovered]
			public bool CanOnlyPlayAsClip()
			{
				return Loop || RandomizeStartTime || IsPlaylist;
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
		public MixerVolume[] MixerVolumes { get; private set; } = Array.Empty<MixerVolume>(); // [recovered]
	}
}
