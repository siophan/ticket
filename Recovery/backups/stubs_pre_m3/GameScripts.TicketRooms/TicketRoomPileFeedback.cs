using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.TicketPiles;
using UnityEngine;

namespace GameScripts.TicketRooms
{
	[RequireComponent(typeof(TicketRoom))]
	public class TicketRoomPileFeedback : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private float slideInterval;

		[SerializeField]
		private float hiddenSlideInterval;

		private IAudioService audioService;

		private ICameraService cameraService;

		private TicketRoom room;

		private TicketPileCoreRefill[] refills;

		private bool isStarted;

		private float nextSlideTime;

		private float nextHiddenSlideTime;

		private int totalTicketCount;

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Subscribe()
		{
		}

		private void PlayRoomCleared()
		{
		}

		private void PlaySlide(PileTicket card)
		{
		}

		private void PlaySlideAt(Vector3 position)
		{
		}

		private void PlayHiddenSlide(Vector3 position)
		{
		}
	}
}
