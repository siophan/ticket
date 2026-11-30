using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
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
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCreateMainAudioSource_003Ed__30 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AudioService _003C_003E4__this;

			private UniTask<AudioSource>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCreateVoicePool_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public AudioService _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public AudioService _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadSoundEffectsPrefabs_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public AudioService _003C_003E4__this;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private SoundsConfig soundsConfig;

		private GameObject soundEffectPrefab;

		private readonly Dictionary<SoundId, Sound> soundEffects;

		private Sound currentMusic;

		private SoundVoicePool voicePool;

		private IAssetsProvider assetsProvider;

		private IPlayerProgressService playerProgressService;

		private IConfigsProvider configsProvider;

		private ISettingsService settingsService;

		private ICameraService cameraService;

		private const float SilentDecibels = -80f;

		[CompilerGenerated]
		private Action<bool> m_OnSoundToggled;

		public AudioSource MainAudioSource { get; private set; }

		public bool IsSoundEnabled
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		public bool IsReady { get; private set; }

		public bool HasFreeVoice => false;

		public event Action<bool> OnSoundToggled
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		public void Construct(IAssetsProvider assetsProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, ISettingsService settingsService, ICameraService cameraService)
		{
		}

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__28))]
		public UniTask Initialize()
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CLoadSoundEffectsPrefabs_003Ed__29))]
		private Task LoadSoundEffectsPrefabs()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCreateMainAudioSource_003Ed__30))]
		private Task CreateMainAudioSource()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCreateVoicePool_003Ed__31))]
		private UniTask CreateVoicePool(CancellationToken cancellationToken)
		{
			return default;
		}

		private void FollowVolumeSettings()
		{
		}

		private void FollowOutputDevice()
		{
		}

		private void OnDestroy()
		{
		}

		private void RestartStoppedLoops(bool deviceWasChanged)
		{
		}

		private void ApplyVolumeSetting(SettingId id)
		{
		}

		private void ApplyVolume(SoundsConfig.MixerVolume mixerVolume)
		{
		}

		private void Prewarm()
		{
		}

		private void TryInitializeMusic(KeyValuePair<SoundId, SoundsConfig.SoundConfig> configData)
		{
		}

		private void CreateSoundEffect(SoundId id)
		{
		}

		private void DestroySoundEffect(Sound sound)
		{
		}

		private void DestroyAllSoundEffects()
		{
		}

		public Sound GetSoundEffect(SoundId soundId)
		{
			return null;
		}

		public void Play(SoundId soundId)
		{
		}

		public SoundHandle PlayAt(SoundId soundId, Vector3 position, float volumeScale = 1f)
		{
			return default;
		}

		public SoundHandle PlayAtListener(SoundId soundId, float volumeScale = 1f)
		{
			return default;
		}

		public SoundHandle PlayAttached(SoundId soundId, Transform target, float volumeScale = 1f)
		{
			return default;
		}

		private SoundHandle PlaySpatial(SoundId soundId, Vector3 position, Transform target, float volumeScale)
		{
			return default;
		}

		public void Stop(SoundId soundId)
		{
		}

		public void SetVolumeScale(SoundId soundId, float volumeScale)
		{
		}

		public void PlayMusic(SoundId musicId)
		{
		}

		public void ToggleSounds()
		{
		}

		public void EnableSound()
		{
		}

		public void DisableSound()
		{
		}

		public void DisableSoundSilently()
		{
		}

		public void EnableSoundSilently()
		{
		}

		private void LoadSoundSettings()
		{
		}
	}
}
