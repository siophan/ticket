using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Audio;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	public class ThePressEnding : VaultEndingContent, IInjectable
	{
		[SerializeField]
		private TicketPress press;

		[SerializeField]
		private TicketFlood flood;

		[SerializeField]
		private CardsOverEyes cardsOverEyes;

		private ThePressConfig config;

		private IAudioService audioService;

		private ICameraService cameraService;

		private SoundHandle pressRunning;

		private SoundHandle pouring;

		private Player buried;

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider, IAudioService audioService, ICameraService cameraService)
		{
			config = configsProvider.GetConfig<ThePressConfig>();
			this.audioService = audioService;
			this.cameraService = cameraService;
		}

		// [recovered]
		private void Awake()
		{
			press.StandSilent();
		}

		// [recovered]
		private void Update()
		{
			if (flood.IsStarted && !buried)
			{
				pouring.SetVolumeScale(flood.FlowShare);
			}
		}

		// [recovered]
		private void OnDisable()
		{
			pressRunning.Stop();
			pouring.Stop();
			if (buried)
			{
				buried.Movement.EnableMoveInput();
				buried.Look.EnableLookInput();
			}
			buried = null;
		}

		// [recovered]
		public override async UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			StartPress();
			flood.Wading.StartWading(player);
			await UniTask.WaitUntil(() => flood.Wading.IsOverEyes, PlayerLoopTiming.Update, cancellationToken);
			CloseOverEyes(player);
			await UniTask.Delay(TimeSpan.FromSeconds(config.CoverTime), ignoreTimeScale: false, PlayerLoopTiming.Update, cancellationToken);
		}

		// [recovered]
		private void StartPress()
		{
			Vector3 position = press.transform.position;
			audioService.PlayAt(SoundId.PressStarted, position);
			cameraService.PlayShake(CameraShakeId.PressStarted, position);
			pressRunning = audioService.PlayAttached(SoundId.PressRunning, press.transform);
			pouring = audioService.PlayAttached(SoundId.TicketsPouring, flood.HeapMiddle);
			flood.StartFlood();
			press.StartPress(flood);
			pouring.SetVolumeScale(flood.FlowShare);
		}

		// [recovered]
		private void CloseOverEyes(Player player)
		{
			buried = player;
			player.Movement.DisableMoveInput();
			player.Look.DisableLookInput();
			cardsOverEyes.Show(player, config.CoverTime);
			pressRunning.SetVolumeScale(config.BuriedVolumeShare);
			pressRunning.Stop(config.BuriedFadeOutTime);
			pouring.SetVolumeScale(config.BuriedVolumeShare);
			pouring.Stop(config.BuriedFadeOutTime);
		}
	}
}
