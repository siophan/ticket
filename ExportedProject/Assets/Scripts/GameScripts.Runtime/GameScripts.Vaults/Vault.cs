using System;
using System.Threading;
using Cysharp.Threading.Tasks;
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
		[SerializeField]
		private VaultLock[] locks;

		[SerializeField]
		private VaultDoor door;

		[SerializeField]
		private Collider doorwayBlocker;

		[SerializeField]
		private float firstLockDelay = 0.6f;

		[SerializeField]
		private float lockReleaseInterval = 0.7f;

		[SerializeField]
		private float doorDelay = 0.8f;

		[SerializeField]
		private float firstLockCatchDelay = 0.3f;

		[SerializeField]
		private float lockCatchInterval = 0.35f;

		private IPlayerProgressService playerProgressService;

		private IAudioService audioService;

		private EndingsConfig endingsConfig;

		private CancellationTokenSource opening;

		// [recovered]
		public string Code => Data.Code;

		// [recovered]
		public bool IsOpen => Data.IsOpen;

		// [recovered]
		public bool IsAnyFragmentFound => Data.IsAnyFragmentFound;

		// [recovered]
		public EndingId Ending => Data.Ending;

		// [recovered]
		public bool IsEndingPlayed => Data.IsEndingPlayed;

		// [recovered]
		private VaultData Data => playerProgressService.PlayerProgress.Vault;

		public event Action OnOpened;

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, IAudioService audioService)
		{
			this.playerProgressService = playerProgressService;
			this.audioService = audioService;
			endingsConfig = configsProvider.GetConfig<EndingsConfig>();
		}

		// [recovered]
		private void Start()
		{
			doorwayBlocker.enabled = false;
			door.OnSwingOpenStarted += PlayVaultMusic;
			if (Data.IsOpen)
			{
				ShowOpen();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			door.OnSwingOpenStarted -= PlayVaultMusic;
			CancelOpening();
		}

		// [recovered]
		public void Unlock()
		{
			OpenWith(playerProgressService.PlayerProgress.Endings.Draw(endingsConfig.Endings));
		}

		// [recovered]
		public async UniTask LockBehindPlayerAsync(CancellationToken cancellationToken)
		{
			CancelOpening();
			doorwayBlocker.enabled = true;
			await door.CloseAsync(cancellationToken);
			for (int i = 0; i < locks.Length; i++)
			{
				await UniTask.Delay(TimeSpan.FromSeconds(i == 0 ? firstLockCatchDelay : lockCatchInterval), cancellationToken: cancellationToken);
				locks[i].Engage();
			}
		}

		// [recovered]
		private void OpenWith(EndingId ending)
		{
			Data.Open(ending);
			playerProgressService.Save();
			CancelOpening();
			opening = new CancellationTokenSource();
			ReleaseLocksAndOpenAsync(opening.Token).Forget();
			OnOpened?.Invoke();
		}

		// [recovered]
		private async UniTaskVoid ReleaseLocksAndOpenAsync(CancellationToken cancellationToken)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(firstLockDelay), cancellationToken: cancellationToken);
			for (int i = 0; i < locks.Length; i++)
			{
				if (i > 0)
				{
					await UniTask.Delay(TimeSpan.FromSeconds(lockReleaseInterval), cancellationToken: cancellationToken);
				}
				locks[i].Release();
			}
			await UniTask.Delay(TimeSpan.FromSeconds(doorDelay), cancellationToken: cancellationToken);
			door.Open();
		}

		// [recovered]
		private void PlayVaultMusic()
		{
			audioService.PlayMusic(SoundId.VaultMusic);
		}

		// [recovered]
		private void ShowOpen()
		{
			for (int i = 0; i < locks.Length; i++)
			{
				locks[i].ShowReleased();
			}
			door.ShowOpen();
		}

		// [recovered]
		private void ShowShut()
		{
			CancelOpening();
			doorwayBlocker.enabled = false;
			for (int i = 0; i < locks.Length; i++)
			{
				locks[i].ShowEngaged();
			}
			door.ShowClosed();
		}

		// [recovered]
		private void CancelOpening()
		{
			opening?.Cancel();
			opening?.Dispose();
			opening = null;
		}
	}
}
