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

		private readonly float[] shape;

		private readonly float[] bentShape;

		private IPaperDrapeService paperDrapeService;

		private Ticket ticket;

		private Tween straightening;

		private int slot;

		public bool IsBent => false;

		private Ticket Ticket => null;

		[Inject]
		private void Construct(IPaperDrapeService paperDrapeService)
		{
		}

		private void OnDestroy()
		{
		}

		public void BendLike(int sourceSlot)
		{
		}

		public void Straighten(float duration, Ease ease)
		{
		}

		private void ApplyBend(float share)
		{
		}

		private void StopBending()
		{
		}

		private void ShowDrape(uint userValue)
		{
		}
	}
}
