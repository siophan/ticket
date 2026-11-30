using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(TicketPrint))]
	public class SymbolStreakFeedback : MonoBehaviour, IInjectable
	{
		private ICameraService cameraService;

		private SymbolStreaksConfig streaksConfig;

		private TicketTiersConfig tiersConfig;

		private new TicketPrint print;

		private Ticket ticket;

		private TicketTierId lastFoundSymbol;

		private int streakLength;

		private int lastCueFrame;

		private Ticket Ticket => null;

		[Inject]
		private void Construct(ICameraService cameraService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void FollowStreak(TicketPrintSpot spot, int foundOfKind)
		{
		}

		private void CountStreak(TicketTierId symbol)
		{
		}

		private void PlayStreakCue(TicketPrintSpot spot, SymbolStreaksConfig.SymbolStreakConfig streak)
		{
		}
	}
}
