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

		public bool IsDetailShown { get; private set; }

		private Ticket Ticket => null;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void ShowDetail()
		{
		}

		public void HideDetail()
		{
		}

		private void ShowDetailOnScratch(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
		{
		}
	}
}
