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

		private void PlaySymbolFoundFeedback(TicketPrintSpot spot, int foundOfKind)
		{
		}
	}
}
