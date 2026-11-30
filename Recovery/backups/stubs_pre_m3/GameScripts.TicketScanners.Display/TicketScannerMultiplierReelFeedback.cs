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

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService)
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

		private void PlayStepFeedback()
		{
		}

		private void PlayLandedFeedback(int multiplier)
		{
		}
	}
}
