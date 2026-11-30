using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.LuckyGlints;
using GameScripts.Services.PlayerProgressService;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.TicketRooms
{
	[RequireComponent(typeof(TicketRoom))]
	[RequireComponent(typeof(LuckyGlint))]
	public class TicketRoomStats : MonoBehaviour, IInjectable
	{
		private IPlayerProgressService playerProgressService;

		private TicketRoom room;

		private LuckyGlint luckyGlint;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService)
		{
			this.playerProgressService = playerProgressService; // [recovered]
		}

		// [recovered]
		private void Awake()
		{
			room = GetComponent<TicketRoom>();
			luckyGlint = GetComponent<LuckyGlint>();
		}

		// [recovered]
		private void Start()
		{
			luckyGlint.OnGlintTaken += CountLuckyGlint;
			for (int i = 0; i < room.TicketScanners.Count; i++)
			{
				room.TicketScanners[i].OnTicketPaidOut += CountPaidTicket;
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			luckyGlint.OnGlintTaken -= CountLuckyGlint;
			for (int i = 0; i < room.TicketScanners.Count; i++)
			{
				room.TicketScanners[i].OnTicketPaidOut -= CountPaidTicket;
			}
		}

		// [recovered]
		private void CountPaidTicket(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
		{
			playerProgressService.PlayerProgress.Stats.CountPaidTicket(tier, face.Multiplier, face.IsJackpot, payout);
		}

		// [recovered]
		private void CountLuckyGlint()
		{
			playerProgressService.PlayerProgress.Stats.CountLuckyGlint();
		}
	}
}
