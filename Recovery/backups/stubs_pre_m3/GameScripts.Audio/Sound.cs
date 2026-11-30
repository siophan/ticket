using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.AudioService;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Audio
{
	public class Sound : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadAudioClipAsync_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<AudioClip> _003C_003Et__builder;

			public Sound _003C_003E4__this;

			public AssetReference reference;

			private UniTask<AudioClip>.Awaiter _003C_003Eu__1;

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
		private struct _003CLoadClips_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public Sound _003C_003E4__this;

			private UniTask<AudioClip[]>.Awaiter _003C_003Eu__1;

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
		private struct _003CPlayNextClipAtEnd_003Ed__36 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public Sound _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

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

		private AudioSource audioSource;

		private readonly List<AudioClip> clips;

		private IAudioService audioService;

		private IAssetsProvider assetsProvider;

		private int currentSoundIndex;

		private float playVolume;

		private float volumeScale;

		private int lastPlaylistClipIndex;

		private CancellationTokenSource clipEndCancellation;

		private bool isLoopStarted;

		private const float MaxStartPosition = 0.9f;

		[CompilerGenerated]
		private Action m_OnReady;

		private bool IsReady => false;

		public SoundsConfig.SoundConfig Config { get; private set; }

		private event Action OnReady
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
		private void Construct(IAudioService audioService, IAssetsProvider assetsProvider)
		{
		}

		public void Initialize(SoundsConfig.SoundConfig config)
		{
		}

		private void InitializeAudioSource()
		{
		}

		[AsyncStateMachine(typeof(_003CLoadClips_003Ed__23))]
		private UniTask LoadClips()
		{
			return default;
		}

		private void ReleaseClips()
		{
		}

		[AsyncStateMachine(typeof(_003CLoadAudioClipAsync_003Ed__25))]
		private UniTask<AudioClip> LoadAudioClipAsync(AssetReference reference)
		{
			return default;
		}

		private void OnDestroy()
		{
		}

		private void TryAutoPlay()
		{
		}

		public void Play()
		{
		}

		public SoundHandle PlayOnVoice(SoundVoice voice, Vector3 position, Transform target, float volumeScale)
		{
			return default;
		}

		private SoundVariation RollVariation(float volumeScale)
		{
			return default;
		}

		public void Stop()
		{
		}

		public void RestartStoppedLoop()
		{
		}

		public void SetVolumeScale(float volumeScale)
		{
		}

		private void WaitForClipEnd()
		{
		}

		private void CancelWaitForClipEnd()
		{
		}

		[AsyncStateMachine(typeof(_003CPlayNextClipAtEnd_003Ed__36))]
		private UniTaskVoid PlayNextClipAtEnd(CancellationToken cancellationToken)
		{
			return default;
		}

		private void RunWhenReady(Action action)
		{
		}

		private void UpdatePitch()
		{
		}

		private void ResetPitch()
		{
		}

		private void UpdatePlayStartTime()
		{
		}

		private void RandomizePlayStartTime()
		{
		}

		private void ResetPlayStartTime()
		{
		}

		private void UpdateVolume()
		{
		}

		private void ApplyVolume()
		{
		}

		private AudioClip GetNextClip()
		{
			return null;
		}

		private AudioClip GetNextPlaylistClip()
		{
			return null;
		}

		private int GetNextClipIndex()
		{
			return 0;
		}

		private int GetNextInOrderClipIndex()
		{
			return 0;
		}

		private void TrySetLoop()
		{
		}
	}
}
