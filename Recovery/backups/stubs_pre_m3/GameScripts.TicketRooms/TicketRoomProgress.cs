using GameScripts.Core.Common;
using GameScripts.Services.UIService;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.TicketRooms
{
	[RequireComponent(typeof(TicketRoom))]
	[RequireComponent(typeof(CodeTicketDealer))]
	public class TicketRoomProgress : MonoBehaviour, IInjectable
	{
		private IUIService uiService;

		private TicketRoom room;

		private CodeTicketDealer codeTicketDealer;

		private int prizeTicketCount;

		[Inject]
		private void Construct(IUIService uiService)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void StartShowing()
		{
		}

		private void ShowClearedTickets()
		{
		}
	}
}
