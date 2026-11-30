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
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void CountPaidTicket(TicketTierId tier, TicketScannerConfig.ScanMultiplier face, Price payout)
		{
		}

		private void CountLuckyGlint()
		{
		}
	}
}
