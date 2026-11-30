using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.TicketScanners.Common;
using UnityEngine;

namespace GameScripts.TicketScanners.Display
{
	[RequireComponent(typeof(TicketScannerMultiplierReel))]
	public class TicketScannerMultiplierReelFeedback : MonoBehaviour, IInjectable
	{
		private IAudioService audioService;

		private ICameraService cameraService;

		private TicketScannerMultiplierReel reel;

		private TicketScanner ticketScanner;

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
		}

		// [recovered]
		private void Awake()
		{
			reel = GetComponent<TicketScannerMultiplierReel>();
			ticketScanner = GetComponentInParent<TicketScanner>();
		}

		// [recovered]
		private void OnEnable()
		{
			reel.OnStepped += PlayStepFeedback;
			reel.OnLanded += PlayLandedFeedback;
		}

		// [recovered]
		private void OnDisable()
		{
			reel.OnStepped -= PlayStepFeedback;
			reel.OnLanded -= PlayLandedFeedback;
		}

		// [recovered]
		private void PlayStepFeedback()
		{
			audioService.PlayAttached(SoundId.TicketScannerReelTick, ticketScanner.transform);
			cameraService.PlayShake(CameraShakeId.MultiplierReelStepped, ticketScanner.transform.position);
		}

		// [recovered]
		private void PlayLandedFeedback(int multiplier)
		{
			cameraService.PlayShake(CameraShakeId.MultiplierReelLanded, ticketScanner.transform.position);
			if (multiplier > reel.SmallestMultiplier)
			{
				audioService.PlayAttached(SoundId.TicketScannerMultiplierHit, ticketScanner.transform);
			}
		}
	}
}
