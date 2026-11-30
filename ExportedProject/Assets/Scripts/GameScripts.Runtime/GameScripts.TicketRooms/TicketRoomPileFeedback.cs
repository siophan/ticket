using GameScripts.Cameras;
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
		private float slideInterval = 0.15f; // [recovered]

		[SerializeField]
		private float hiddenSlideInterval = 0.2f; // [recovered]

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
			// [recovered]
			this.audioService = audioService;
			this.cameraService = cameraService;
		}

		// [recovered]
		private void Awake()
		{
			room = GetComponent<TicketRoom>();
			refills = GetComponentsInChildren<TicketPileCoreRefill>();
		}

		// [recovered]
		private void Start()
		{
			isStarted = true;
			Subscribe();
		}

		// [recovered]
		private void OnEnable()
		{
			if (isStarted)
			{
				Subscribe();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			if (!isStarted)
			{
				return;
			}
			room.OnPaidTicketCountChanged -= PlayRoomCleared;
			for (int i = 0; i < room.Piles.Count; i++)
			{
				room.Piles[i].OnCardWoken -= PlaySlide;
			}
			for (int i = 0; i < refills.Length; i++)
			{
				refills[i].OnPushedOut -= PlayHiddenSlide;
			}
		}

		// [recovered]
		private void Subscribe()
		{
			room.OnPaidTicketCountChanged += PlayRoomCleared;
			for (int i = 0; i < room.Piles.Count; i++)
			{
				room.Piles[i].OnCardWoken += PlaySlide;
			}
			for (int i = 0; i < refills.Length; i++)
			{
				refills[i].OnPushedOut += PlayHiddenSlide;
			}
		}

		// [recovered] (ICameraService slot 9 = PlayShake(id))
		private void PlayRoomCleared()
		{
			if (!room.IsRestored)
			{
				return;
			}
			if (totalTicketCount == 0)
			{
				totalTicketCount = room.TotalTicketCount;
			}
			if (room.PaidTicketCount >= totalTicketCount)
			{
				cameraService.PlayShake(CameraShakeId.RoomCleared);
			}
		}

		// [recovered]
		private void PlaySlide(PileTicket card)
		{
			PlaySlideAt(card.transform.position);
		}

		// [recovered] (IAudioService slot 7 = PlayAt, ICameraService slot 10 = PlayShake(id, position))
		private void PlaySlideAt(Vector3 position)
		{
			if (!room.IsRestored || Time.time < nextSlideTime)
			{
				return;
			}
			nextSlideTime = Time.time + slideInterval;
			audioService.PlayAt(SoundId.PileCardsSliding, position);
			cameraService.PlayShake(CameraShakeId.PileCardsSliding, position);
		}

		// [recovered]
		private void PlayHiddenSlide(Vector3 position)
		{
			if (!room.IsRestored || Time.time < nextHiddenSlideTime)
			{
				return;
			}
			nextHiddenSlideTime = Time.time + hiddenSlideInterval;
			audioService.PlayAt(SoundId.HiddenTicketsSliding, position);
			cameraService.PlayShake(CameraShakeId.HiddenTicketsSliding, position);
		}
	}
}
