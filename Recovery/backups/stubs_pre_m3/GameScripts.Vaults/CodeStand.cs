using System.Collections.Generic;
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
		private float placeDuration;

		[SerializeField]
		private float liftDuration;

		[SerializeField]
		private float moveDuration;

		private IAudioService audioService;

		private ICameraService cameraService;

		private IPlayerProgressService playerProgressService;

		[field: SerializeField]
		public Collider Body { get; private set; }

		public IReadOnlyList<CodeStandSlot> Slots => null;

		public CodeStandSlot LiftedSlot { get; private set; }

		public bool IsTicketLifted => false;

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService, IPlayerProgressService playerProgressService)
		{
		}

		private void Start()
		{
		}

		public void Place(Ticket ticket, CodeStandSlot slot)
		{
		}

		public void Lift(CodeStandSlot slot)
		{
		}

		public void PutLiftedBack()
		{
		}

		public void MoveLiftedTo(CodeStandSlot slot)
		{
		}

		public void RestorePlacedTicket(Ticket ticket, int slotIndex)
		{
		}

		private void SlideTicket(Ticket ticket, Transform point, float duration)
		{
		}
	}
}
