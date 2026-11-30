using GameScripts.Audio;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Effects;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.EffectsFactory;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketScanners.Common
{
	[RequireComponent(typeof(TicketScanner))]
	[RequireComponent(typeof(TicketScannerArrival))]
	public class TicketScannerFeedback : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TicketScannerSlotGlow slotGlow;

		[SerializeField]
		private Transform scanBurstPoint;

		[SerializeField]
		private Transform winBurstPoint;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IEffectsFactory effectsFactory;

		private TicketTiersConfig tiersConfig;

		private TicketScannerConfig scannerConfig;

		private SoundsConfig.SoundConfig idleSound;

		private SoundsConfig.SoundConfig scanningSound;

		private SoundsConfig.SoundConfig loopConfig;

		private TicketScanner ticketScanner;

		private TicketScannerArrival arrival;

		private SoundHandle arrivalPlayback;

		private SoundHandle loopPlayback;

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IEffectsFactory effectsFactory, IConfigsProvider configsProvider)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.effectsFactory = effectsFactory;
			tiersConfig = configsProvider.GetConfig<TicketTiersConfig>();
			scannerConfig = configsProvider.GetConfig<TicketScannerConfig>();
			SoundsConfig soundsConfig = configsProvider.GetConfig<SoundsConfig>();
			idleSound = soundsConfig.GetConfig(SoundId.TicketScannerIdle);
			scanningSound = soundsConfig.GetConfig(SoundId.TicketScanStarted);
		}

		// [recovered]
		private void Awake()
		{
			ticketScanner = GetComponent<TicketScanner>();
			arrival = GetComponent<TicketScannerArrival>();
		}

		// [recovered]
		private void OnEnable()
		{
			ticketScanner.OnTicketInserted += PlayInsertedFeedback;
			ticketScanner.OnScanStarted += PlayScanStarted;
			ticketScanner.OnScanPaidOut += PlayPaidOutFeedback;
			arrival.OnRising += PlayArrival;
		}

		// [recovered]
		private void OnDisable()
		{
			ticketScanner.OnTicketInserted -= PlayInsertedFeedback;
			ticketScanner.OnScanStarted -= PlayScanStarted;
			ticketScanner.OnScanPaidOut -= PlayPaidOutFeedback;
			arrival.OnRising -= PlayArrival;
			arrivalPlayback.Stop();
			loopPlayback.Stop();
		}

		// [recovered]
		private void Update()
		{
			FollowLoop();
		}

		// [recovered:inferred] the three IAudioService bool getters were unresolved; read as IsReady,
		// IsSoundEnabled and HasFreeVoice from the interface. Loop = idle hum, or scanning sound while scanning.
		private void FollowLoop()
		{
			if (audioService == null || !audioService.IsReady)
			{
				return;
			}
			SoundsConfig.SoundConfig wanted = ticketScanner.IsScanning ? scanningSound : idleSound;
			if (loopConfig != wanted)
			{
				loopPlayback.Stop();
				loopConfig = wanted;
			}
			if (ticketScanner.IsBought && audioService.IsSoundEnabled && (!ticketScanner.IsScanning || Time.timeScale > 0f))
			{
				if (loopConfig.Clips.Length == 0)
				{
					return;
				}
				if (!loopPlayback.IsActive && audioService.HasFreeVoice)
				{
					loopPlayback = audioService.PlayAttached(loopConfig.Id, transform);
				}
				return;
			}
			loopPlayback.Stop();
		}

		// [recovered]
		private void PlayArrival()
		{
			arrivalPlayback = audioService.PlayAttached(SoundId.TicketScannerRaised, transform);
			cameraService.PlayShake(CameraShakeId.ScannerRaised, transform.position);
		}

		// [recovered]
		private void PlayScanStarted(TicketTierId tierId)
		{
			FollowLoop();
			cameraService.PlayShake(CameraShakeId.ScanStarted, transform.position);
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(tierId);
			if (config.ScanStartedEffect != EffectId.None)
			{
				Vector3 burstPosition = scanBurstPoint.position;
				Quaternion burstRotation = scanBurstPoint.rotation;
				effectsFactory.GetEffect(config.ScanStartedEffect, effect => effect.Play(burstPosition, burstRotation));
			}
		}

		// [recovered] TicketScannerSlotGlow.Pulse inlined.
		private void PlayInsertedFeedback()
		{
			slotGlow.Pulse();
			audioService.PlayAttached(SoundId.TicketInserted, transform);
			cameraService.PlayShake(CameraShakeId.TicketInserted, transform.position);
		}

		// [recovered]
		private void PlayPaidOutFeedback(TicketTierId tierId, TicketScannerConfig.ScanMultiplier face, Price payout)
		{
			CameraShakeId shake;
			if (face.IsJackpot)
			{
				shake = CameraShakeId.JackpotPaidOut;
			}
			else
			{
				switch (tierId)
				{
					case TicketTierId.Common:
						shake = CameraShakeId.CommonTicketPaidOut;
						break;
					case TicketTierId.Rare:
						shake = CameraShakeId.RareTicketPaidOut;
						break;
					case TicketTierId.Epic:
						shake = CameraShakeId.EpicTicketPaidOut;
						break;
					default:
						shake = CameraShakeId.LegendaryTicketPaidOut;
						break;
				}
			}
			cameraService.PlayShake(shake, winBurstPoint.position);
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(tierId);
			audioService.PlayAttached(face.IsJackpot ? scannerConfig.JackpotPaidOutSound : config.PaidOutSound, transform);
			EffectId effectId = face.IsJackpot ? scannerConfig.JackpotPaidOutEffect : config.PaidOutEffect;
			if (effectId != EffectId.None)
			{
				Vector3 burstPosition = winBurstPoint.position;
				effectsFactory.GetEffect(effectId, effect => effect.Play(burstPosition));
			}
		}
	}
}
