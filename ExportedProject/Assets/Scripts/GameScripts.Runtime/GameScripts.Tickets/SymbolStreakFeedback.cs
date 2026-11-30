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

		private int lastCueFrame = -1;

		// [recovered]
		private Ticket Ticket
		{
			get
			{
				if ((bool)ticket)
				{
					return ticket;
				}
				return ticket = GetComponentInParent<Ticket>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(ICameraService cameraService, IConfigsProvider configsProvider)
		{
			this.cameraService = cameraService;
			streaksConfig = configsProvider.GetConfig<SymbolStreaksConfig>();
			tiersConfig = configsProvider.GetConfig<TicketTiersConfig>();
		}

		// [recovered]
		private void Awake()
		{
			print = GetComponent<TicketPrint>();
		}

		// [recovered]
		private void OnEnable()
		{
			print.OnSymbolFound += FollowStreak;
		}

		// [recovered]
		private void OnDisable()
		{
			print.OnSymbolFound -= FollowStreak;
		}

		// [recovered] a streak = consecutive finds of the same symbol; cue from the 2nd find on, not on the last symbol of the ticket
		private void FollowStreak(TicketPrintSpot spot, int foundOfKind)
		{
			CountStreak(spot.Symbol);
			if (streakLength < 2 || print.IsEverySymbolFound)
			{
				return;
			}
			if (streaksConfig.Contains(spot.Symbol))
			{
				PlayStreakCue(spot, streaksConfig.GetConfig(spot.Symbol));
			}
		}

		// [recovered]
		private void CountStreak(TicketTierId symbol)
		{
			if (streakLength > 0 && symbol == lastFoundSymbol)
			{
				streakLength++;
				lastFoundSymbol = symbol;
			}
			else
			{
				streakLength = 1;
				lastFoundSymbol = symbol;
			}
		}

		// [recovered] glow pulse every find; shake + tool grip at most once per frame; long variants from LongStreakLength on
		private void PlayStreakCue(TicketPrintSpot spot, SymbolStreaksConfig.SymbolStreakConfig streak)
		{
			bool isLong = streakLength >= streaksConfig.LongStreakLength;
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(spot.Symbol);
			float peak = isLong ? streak.LongGlowPeak : streak.GlowPeak;
			spot.PulseGlow(config.Color, peak);
			if (lastCueFrame != Time.frameCount)
			{
				lastCueFrame = Time.frameCount;
				cameraService.PlayShake(isLong ? streak.LongShake : streak.Shake, base.transform.position);
				Ticket.ScratchSurface.Grip(isLong ? streak.LongToolSlowdown : streak.ToolSlowdown, streak.GripDuration);
			}
		}
	}
}
