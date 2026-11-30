using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using UnityEngine;

namespace GameScripts.Tickets
{
	public class TicketPrint : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TicketPrintSpot[] spots;

		[SerializeField]
		private int matchCount;

		[SerializeField]
		private TicketTierStamp stamp;

		private readonly List<TicketTierId> symbols;

		private readonly List<TicketTierId> fillerCandidates;

		private readonly List<int> remainingSpots;

		private readonly HashSet<object> printHiders;

		private TicketTiersConfig tiersConfig;

		private ScratchConfig scratchConfig;

		private Ticket ticket;

		private Rect[] spotFoilRects;

		private bool[] foundSpots;

		private readonly List<Renderer> printRenderers;

		[CompilerGenerated]
		private Action<TicketPrintSpot, int> m_OnSymbolFound;

		public IReadOnlyList<TicketTierId> Symbols => null;

		public int MatchCount => 0;

		public bool IsPrintHidden => false;

		public bool IsEverySymbolFound => false;

		private Ticket Ticket => null;

		private ScratchSurface Surface => null;

		public event Action<TicketPrintSpot, int> OnSymbolFound
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void RefreshPrintRenderers()
		{
		}

		private void Start()
		{
		}

		public void HidePrint(object source)
		{
		}

		public void ShowPrint(object source)
		{
		}

		public void Remove()
		{
		}

		public void RestoreSymbols(IReadOnlyList<TicketTierId> savedSymbols)
		{
		}

		public int GetFoundCount(TicketTierId symbol)
		{
			return 0;
		}

		private void PrintSymbols()
		{
		}

		private void ComposeSymbols(TicketTierId tier)
		{
		}

		private void AddNearMiss(TicketTierId tier)
		{
		}

		private TicketTierId PickFiller(TicketTierId tier)
		{
			return TicketTierId.Common;
		}

		private int CountPrinted(TicketTierId symbol)
		{
			return 0;
		}

		private static void Shuffle(List<TicketTierId> list)
		{
		}

		private void MeasureSpots()
		{
		}

		private void ShowWhatIsAlreadyUncovered()
		{
		}

		private bool IsSpotUncovered(int spotIndex)
		{
			return false;
		}

		private void FindUncoveredSymbols(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
		{
		}

		private void FindRemainingSymbols()
		{
		}

		private void FindSymbol(int spotIndex)
		{
		}

		private void ShowResult()
		{
		}
	}
}
