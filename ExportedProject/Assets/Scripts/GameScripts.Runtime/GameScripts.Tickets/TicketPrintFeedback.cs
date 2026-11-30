using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(TicketPrint))]
	public class TicketPrintFeedback : MonoBehaviour, IInjectable
	{
		private IAudioService audioService;

		private ICameraService cameraService;

		private new TicketPrint print;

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
			print = GetComponent<TicketPrint>();
		}

		// [recovered]
		private void OnEnable()
		{
			print.OnSymbolFound += PlaySymbolFoundFeedback;
		}

		// [recovered]
		private void OnDisable()
		{
			print.OnSymbolFound -= PlaySymbolFoundFeedback;
		}

		// [recovered] shake ids from constants (13/14/61); sound ids picked by name [recovered:inferred]; silent once every symbol is found (the reveal takes over)
		private void PlaySymbolFoundFeedback(TicketPrintSpot spot, int foundOfKind)
		{
			if (print.IsEverySymbolFound)
			{
				return;
			}
			if (foundOfKind == print.MatchCount)
			{
				audioService.PlayAt(SoundId.TicketSymbolMatched, base.transform.position);
				cameraService.PlayShake(CameraShakeId.SymbolMatched, base.transform.position);
				return;
			}
			switch (foundOfKind)
			{
			case 1:
				audioService.PlayAt(SoundId.TicketSymbolFound, base.transform.position);
				cameraService.PlayShake(CameraShakeId.SymbolFound, base.transform.position);
				break;
			case 2:
				audioService.PlayAt(SoundId.TicketSymbolPaired, base.transform.position);
				cameraService.PlayShake(CameraShakeId.SymbolPaired, base.transform.position);
				break;
			case 3:
				audioService.PlayAt(SoundId.TicketSymbolTripled, base.transform.position);
				cameraService.PlayShake(CameraShakeId.SymbolTripled, base.transform.position);
				break;
			}
		}
	}
}
