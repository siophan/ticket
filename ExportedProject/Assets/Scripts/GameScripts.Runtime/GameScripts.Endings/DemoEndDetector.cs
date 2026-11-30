using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Cameras;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Endings
{
	[RequireComponent(typeof(TicketRoom))]
	public class DemoEndDetector : MonoBehaviour, IInjectable
	{
		private GameStateMachine gameStateMachine;

		private ICameraService cameraService;

		private IAudioService audioService;

		private EndingConfig config;

		private bool isDemo;

		private TicketRoom room;

		private bool isEnding;

		// [recovered]
		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ICameraService cameraService, IAudioService audioService, IConfigsProvider configsProvider)
		{
			this.gameStateMachine = gameStateMachine;
			this.cameraService = cameraService;
			this.audioService = audioService;
			config = configsProvider.GetConfig<EndingConfig>();
			isDemo = configsProvider.GetConfig<GameConfig>().IsDemo;
		}

		// [recovered]
		private void Awake()
		{
			room = GetComponent<TicketRoom>();
		}

		// [recovered]
		private void Start()
		{
			if (!isDemo)
			{
				return;
			}
			if (!room.IsRestored)
			{
				room.OnRestored += StartWatching;
				return;
			}
			StartWatching();
		}

		// [recovered]
		private void OnDestroy()
		{
			room.OnRestored -= StartWatching;
			room.OnPaidTicketCountChanged -= EndIfCleared;
		}

		// [recovered]
		private void StartWatching()
		{
			room.OnPaidTicketCountChanged += EndIfCleared;
			EndIfCleared();
		}

		// [recovered]
		private void EndIfCleared()
		{
			if (!isEnding && room.PaidTicketCount >= config.DemoClearedTicketCount)
			{
				isEnding = true;
				EndAsync(this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		// [recovered] interface slots mapped via CameraService/AudioService vtables (13 = IsViewCovered, 9 = PlayShake(id), audio 8 = PlayAtListener)
		private async UniTaskVoid EndAsync(CancellationToken cancellationToken)
		{
			await UniTask.WaitWhile(() => cameraService.IsViewCovered, PlayerLoopTiming.Update, cancellationToken);
			audioService.PlayAtListener(SoundId.DemoCompleted);
			cameraService.PlayShake(CameraShakeId.DemoCompleted);
			await UniTask.Delay(TimeSpan.FromSeconds(config.DemoEndDelay), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
			await UniTask.WaitUntil(() => gameStateMachine.CurrentState is LevelLoopState && !cameraService.IsViewCovered, PlayerLoopTiming.Update, cancellationToken);
			gameStateMachine.Enter<LevelCompletedState>();
		}
	}
}
