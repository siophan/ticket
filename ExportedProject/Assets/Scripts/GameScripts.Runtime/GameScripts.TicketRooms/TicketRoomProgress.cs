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
			this.uiService = uiService; // [recovered]
		}

		// [recovered]
		private void Awake()
		{
			room = GetComponent<TicketRoom>();
			codeTicketDealer = GetComponent<CodeTicketDealer>();
		}

		// [recovered]
		private void Start()
		{
			if (!room.IsRestored)
			{
				room.OnRestored += StartShowing;
			}
			else
			{
				StartShowing();
			}
		}

		// [recovered]
		private void OnDisable()
		{
			if (uiService.HUD != null)
			{
				uiService.HUD.ClearedTickets.HideNow();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			room.OnRestored -= StartShowing;
			room.OnPaidTicketCountChanged -= ShowClearedTickets;
		}

		// [recovered]
		private void StartShowing()
		{
			prizeTicketCount = room.TotalTicketCount - codeTicketDealer.CodeTicketCount;
			room.OnPaidTicketCountChanged += ShowClearedTickets;
			uiService.HUD.ClearedTickets.Show(room.PaidTicketCount, prizeTicketCount);
		}

		// [recovered]
		private void ShowClearedTickets()
		{
			uiService.HUD.ClearedTickets.Show(room.PaidTicketCount, prizeTicketCount);
		}
	}
}
