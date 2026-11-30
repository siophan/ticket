using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class CodeStand : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CodeStandSlot[] slots;

		[SerializeField]
		private float placeDuration = 0.45f;

		[SerializeField]
		private float liftDuration = 0.15f;

		[SerializeField]
		private float moveDuration = 0.3f;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IPlayerProgressService playerProgressService;

		[field: SerializeField]
		public Collider Body { get; private set; }

		// [recovered]
		public IReadOnlyList<CodeStandSlot> Slots => slots;

		public CodeStandSlot LiftedSlot { get; private set; }

		// [recovered]
		public bool IsTicketLifted => LiftedSlot != null;

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IPlayerProgressService playerProgressService)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
			this.playerProgressService = playerProgressService;
		}

		// [recovered]
		private void Start()
		{
			for (int i = 0; i < slots.Length; i++)
			{
				slots[i].Plate.Engrave(i + 1);
			}
		}

		// [recovered]
		public void Place(Ticket ticket, CodeStandSlot slot)
		{
			slot.Hold(ticket);
			ticket.Flight.FlyTo(slot.TicketPoint, slot.TicketPoint, placeDuration, this.GetCancellationTokenOnDestroy()).Forget();
			audioService.PlayAttached(SoundId.CodeTicketPlaced, ticket.transform);
			cameraService.PlayShake(CameraShakeId.CodeTicketPlaced, slot.TicketPoint.position);
			playerProgressService.Save();
		}

		// [recovered]
		public void Lift(CodeStandSlot slot)
		{
			LiftedSlot = slot;
			SlideTicket(slot.Ticket, slot.LiftPoint, liftDuration);
			audioService.PlayAttached(SoundId.CodeTicketMoved, slot.Ticket.transform);
			cameraService.PlayShake(CameraShakeId.CodeTicketLifted, slot.TicketPoint.position);
		}

		// [recovered]
		public void PutLiftedBack()
		{
			SlideTicket(LiftedSlot.Ticket, LiftedSlot.TicketPoint, liftDuration);
			audioService.PlayAttached(SoundId.CodeTicketMoved, LiftedSlot.Ticket.transform);
			cameraService.PlayShake(CameraShakeId.CodeTicketReturned, LiftedSlot.TicketPoint.position);
			LiftedSlot = null;
		}

		// [recovered] swaps with the ticket already in the target slot, if any
		public void MoveLiftedTo(CodeStandSlot slot)
		{
			Ticket ticket = LiftedSlot.Ticket;
			Ticket displaced = slot.Ticket;
			slot.Hold(ticket);
			if (displaced != null)
			{
				LiftedSlot.Hold(displaced);
				SlideTicket(displaced, LiftedSlot.TicketPoint, moveDuration);
			}
			else
			{
				LiftedSlot.Empty();
			}
			SlideTicket(ticket, slot.TicketPoint, moveDuration);
			LiftedSlot = null;
			audioService.PlayAttached(SoundId.CodeTicketMoved, ticket.transform);
			cameraService.PlayShake(CameraShakeId.CodeTicketMoved, slot.TicketPoint.position);
			playerProgressService.Save();
		}

		// [recovered]
		public void RestorePlacedTicket(Ticket ticket, int slotIndex)
		{
			slots[slotIndex].Hold(ticket);
			ticket.RestIn(slots[slotIndex].TicketPoint);
		}

		// [recovered]
		private void SlideTicket(Ticket ticket, Transform point, float duration)
		{
			ticket.transform.SetParent(point, true);
			ticket.Flight.SlideTo(point, duration, this.GetCancellationTokenOnDestroy()).Forget();
		}
	}
}
