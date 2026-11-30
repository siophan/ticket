using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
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

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IEffectsFactory effectsFactory, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void FollowLoop()
		{
		}

		private void PlayArrival()
		{
		}

		private void PlayScanStarted(TicketTierId tierId)
		{
		}

		private void PlayInsertedFeedback()
		{
		}

		private void PlayPaidOutFeedback(TicketTierId tierId, TicketScannerConfig.ScanMultiplier face, Price payout)
		{
		}
	}
}
