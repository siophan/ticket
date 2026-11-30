using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Endings;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class Vault : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLockBehindPlayerAsync_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public Vault _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private int _003Ci_003E5__2;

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
		private struct _003CReleaseLocksAndOpenAsync_003Ed__33 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public Vault _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private int _003Ci_003E5__2;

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

		[SerializeField]
		private VaultLock[] locks;

		[SerializeField]
		private VaultDoor door;

		[SerializeField]
		private Collider doorwayBlocker;

		[SerializeField]
		private float firstLockDelay;

		[SerializeField]
		private float lockReleaseInterval;

		[SerializeField]
		private float doorDelay;

		[SerializeField]
		private float firstLockCatchDelay;

		[SerializeField]
		private float lockCatchInterval;

		private IPlayerProgressService playerProgressService;

		private IAudioService audioService;

		private EndingsConfig endingsConfig;

		private CancellationTokenSource opening;

		[CompilerGenerated]
		private Action m_OnOpened;

		public string Code => null;

		public bool IsOpen => false;

		public bool IsAnyFragmentFound => false;

		public EndingId Ending => EndingId.None;

		public bool IsEndingPlayed => false;

		private VaultData Data => null;

		public event Action OnOpened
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
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, IAudioService audioService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void Unlock()
		{
		}

		[AsyncStateMachine(typeof(_003CLockBehindPlayerAsync_003Ed__31))]
		public UniTask LockBehindPlayerAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		private void OpenWith(EndingId ending)
		{
		}

		[AsyncStateMachine(typeof(_003CReleaseLocksAndOpenAsync_003Ed__33))]
		private UniTaskVoid ReleaseLocksAndOpenAsync(CancellationToken cancellationToken)
		{
			return default;
		}

		private void PlayVaultMusic()
		{
		}

		private void ShowOpen()
		{
		}

		private void ShowShut()
		{
		}

		private void CancelOpening()
		{
		}
	}
}
