using System;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;

namespace GameScripts.Services.AudioService;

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

		private bool IsPlaylist__BackingField;

		private SourceTypes sourceType;

		private bool Loop__BackingField;

		private bool RandomizeStartTime__BackingField;

		private bool useRandomVolume;

		private float volume = 0.5f;

		private Vector2 volumeRandom = (Vector2)1053609165;

		private bool useRandomPitch;

		private float pitch;

		private Vector2 pitchRandom;

		private bool isSpatial;

		private const float MinVolume = 0f;

		private const float MaxVolume = 1f;

		private const float MinPitch = -3f;

		private const float MaxPitch = 3f;

		public SoundId Id
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public AssetReference[] Clips
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public PlayOrderTypes PlayOrderType
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool IsPlaylist
		{
			get
			{
				return IsPlaylist__BackingField;
			}
			private set
			{
				IsPlaylist__BackingField = value;
			}
		}

		public bool Prewarm
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool PlayOnAwake
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool Loop
		{
			get
			{
				return Loop__BackingField;
			}
			private set
			{
				Loop__BackingField = value;
			}
		}

		public bool RandomizeStartTime
		{
			get
			{
				return RandomizeStartTime__BackingField;
			}
			private set
			{
				RandomizeStartTime__BackingField = value;
			}
		}

		public AudioMixerGroup Output
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool IsFullGameOnly
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public float MinDistance
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public float MaxDistance
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public AudioRolloffMode Rolloff
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public int Priority
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public bool IsSpatial => isSpatial;

		public SourceTypes SourceType
		{
			get
			{
				if (!Loop__BackingField && !RandomizeStartTime__BackingField && !IsPlaylist__BackingField)
				{
					return sourceType;
				}
				return SourceTypes.OwnSource;
			}
		}

		public float Volume
		{
			get
			{
				//IL_0036: Expected F4, but got I
				//IL_0036: Expected F4, but got VT
				if (useRandomVolume)
				{
					Vector2 vector = volumeRandom;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AudioService.SoundsConfig+SoundConfig)+44]");
					return UnityEngine.Random.Range((float)vector, 0f);
				}
				return volume;
			}
		}

		public float Pitch
		{
			get
			{
				//IL_0036: Expected F4, but got I
				//IL_0036: Expected F4, but got VT
				if (useRandomPitch)
				{
					Vector2 vector = pitchRandom;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.AudioService.SoundsConfig+SoundConfig)+54]");
					return UnityEngine.Random.Range((float)vector, 0f);
				}
				return pitch;
			}
		}

		public bool CanPlayAsOneShot()
		{
			if (!Loop__BackingField && !RandomizeStartTime__BackingField)
			{
				return !IsPlaylist__BackingField;
			}
			return false;
		}

		public bool CanOnlyPlayAsClip()
		{
			if (!Loop__BackingField && !RandomizeStartTime__BackingField)
			{
				bool flag = !IsPlaylist__BackingField;
				return !flag;
			}
			return true;
		}

		public SoundConfig()
		{
			//IL_0016: Expected VT, but got I4
			//IL_003d: Expected VT, but got I4
			_ = 1056964608;
			useRandomPitch = true;
			pitch = 1f;
			pitchRandom = (Vector2)1063675494;
			_ = 1066192077;
			isSpatial = true;
			MinDistance__BackingField = 0.5f;
			MaxDistance__BackingField = 5f;
			Priority__BackingField = 128;
			base._002Ector();
		}
	}

	[Serializable]
	public class MixerVolume
	{
		public SettingId Setting
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public string ExposedParameter
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}
	}

	public AssetReference MainAudioSourcePrefab
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public AssetReference SoundEffectPrefab
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public AssetReference SoundVoicePrefab
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public bool MuteAllSounds
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public AudioMixer Mixer
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public AudioMixerGroup MainSourceOutput
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public MixerVolume[] MixerVolumes
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public SoundsConfig()
	{
		//IL_0020: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.Services.AudioService.SoundsConfig+MixerVolume>>)+98]");
		object obj = 0;
		MixerVolumes__BackingField = (MixerVolume[])obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
