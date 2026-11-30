using UnityEngine;

namespace GameScripts.Tickets
{
	public class TicketDetail : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer card;

		[SerializeField]
		private Material plainCardMaterial;

		private Ticket ticket;

		private Material detailedCardMaterial;

		public bool IsDetailShown { get; private set; } = true;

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
		private void OnEnable()
		{
			Ticket.ScratchSurface.OnScratched += ShowDetailOnScratch;
			Ticket.ScratchSurface.OnRevealed += ShowDetail;
		}

		// [recovered]
		private void OnDisable()
		{
			Ticket.ScratchSurface.OnScratched -= ShowDetailOnScratch;
			Ticket.ScratchSurface.OnRevealed -= ShowDetail;
		}

		// [recovered]
		public void ShowDetail()
		{
			if (!IsDetailShown)
			{
				IsDetailShown = true;
				card.material = detailedCardMaterial;
				Ticket.ScratchSurface.ShowFoil(this);
				Ticket.Print.ShowPrint(this);
				Ticket.CodePrint.ShowPrint(this);
			}
		}

		// [recovered] only an untouched, unrevealed ticket drops to the plain material
		public void HideDetail()
		{
			if (IsDetailShown)
			{
				ScratchSurface scratchSurface = Ticket.ScratchSurface;
				if (scratchSurface.IsUntouched)
				{
					IsDetailShown = false;
					detailedCardMaterial = card.sharedMaterial;
					card.material = plainCardMaterial;
					Ticket.ScratchSurface.HideFoil(this);
					Ticket.Print.HidePrint(this);
					Ticket.CodePrint.HidePrint(this);
				}
			}
		}

		// [recovered]
		private void ShowDetailOnScratch(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
		{
			ShowDetail();
		}
	}
}
