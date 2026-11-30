using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.PaperDrapeService;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.PaperDrape
{
	public class TicketDrape : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private MeshRenderer cardRenderer;

		private readonly float[] shape = new float[PaperDrapeGrid.SlotStride];

		private readonly float[] bentShape = new float[PaperDrapeGrid.SlotStride];

		private IPaperDrapeService paperDrapeService;

		private Ticket ticket;

		private Tween straightening;

		private int slot = -1;

		// [recovered]
		public bool IsBent => slot >= 0;

		// [recovered]
		private Ticket Ticket
		{
			get
			{
				if ((bool)ticket)
				{
					return ticket;
				}
				return ticket = GetComponent<Ticket>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IPaperDrapeService paperDrapeService)
		{
			this.paperDrapeService = paperDrapeService;
		}

		// [recovered]
		private void OnDestroy()
		{
			if (straightening != null)
			{
				straightening.Kill();
			}
			if (slot >= 0)
			{
				paperDrapeService.ReleaseSlots(slot, 1);
			}
		}

		// [recovered] copy the drape of another slot into an own slot and show it on this card
		public void BendLike(int sourceSlot)
		{
			if (straightening != null)
			{
				straightening.Kill();
			}
			if (slot < 0)
			{
				slot = paperDrapeService.ReserveSlots(1);
			}
			paperDrapeService.ReadSlot(sourceSlot, shape, 0);
			for (int i = 0; i < PaperDrapeGrid.SlotStride; i++)
			{
				bentShape[i] = shape[i];
			}
			paperDrapeService.WriteSlot(slot, bentShape, 0);
			uint userValue = paperDrapeService.UserValueOf(slot);
			cardRenderer.SetShaderUserValue(userValue);
			Ticket.ScratchSurface.ApplyDrapeSlot(userValue);
			Ticket.Print.HidePrint(this);
		}

		// [recovered]
		public void Straighten(float duration, Ease ease)
		{
			if (slot < 0)
			{
				return;
			}
			if (straightening != null)
			{
				straightening.Kill();
			}
			straightening = DOVirtual.Float(1f, 0f, duration, ApplyBend).SetEase(ease).SetLink(base.gameObject).OnComplete(StopBending);
		}

		// [recovered]
		private void ApplyBend(float share)
		{
			for (int i = 0; i < PaperDrapeGrid.SlotStride; i++)
			{
				bentShape[i] = share * shape[i];
			}
			paperDrapeService.WriteSlot(slot, bentShape, 0);
		}

		// [recovered]
		private void StopBending()
		{
			straightening = null;
			cardRenderer.SetShaderUserValue(0u);
			Ticket.ScratchSurface.ApplyDrapeSlot(0u);
			paperDrapeService.ReleaseSlots(slot, 1);
			slot = -1;
			Ticket.Print.ShowPrint(this);
		}

		// [recovered]
		private void ShowDrape(uint userValue)
		{
			cardRenderer.SetShaderUserValue(userValue);
			Ticket.ScratchSurface.ApplyDrapeSlot(userValue);
		}
	}
}
