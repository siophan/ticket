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
		private int matchCount = 4;

		[SerializeField]
		private TicketTierStamp stamp;

		private readonly List<TicketTierId> symbols = new List<TicketTierId>();

		private readonly List<TicketTierId> fillerCandidates = new List<TicketTierId>();

		private readonly List<int> remainingSpots = new List<int>();

		private readonly HashSet<object> printHiders = new HashSet<object>();

		private TicketTiersConfig tiersConfig;

		private ScratchConfig scratchConfig;

		private Ticket ticket;

		private Rect[] spotFoilRects;

		private bool[] foundSpots;

		private readonly List<Renderer> printRenderers = new List<Renderer>();

		[CompilerGenerated]
		private Action<TicketPrintSpot, int> m_OnSymbolFound;

		// [recovered]
		public IReadOnlyList<TicketTierId> Symbols => symbols;

		// [recovered]
		public int MatchCount => matchCount;

		// [recovered]
		public bool IsPrintHidden => printHiders.Count > 0;

		// [recovered]
		public bool IsEverySymbolFound
		{
			get
			{
				if (foundSpots == null)
				{
					return false;
				}
				for (int i = 0; i < foundSpots.Length; i++)
				{
					if (!foundSpots[i])
					{
						return false;
					}
				}
				return true;
			}
		}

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
		private ScratchSurface Surface => Ticket.ScratchSurface;

		public event Action<TicketPrintSpot, int> OnSymbolFound
		{
			[CompilerGenerated]
			add
			{
				m_OnSymbolFound = (Action<TicketPrintSpot, int>)Delegate.Combine(m_OnSymbolFound, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnSymbolFound = (Action<TicketPrintSpot, int>)Delegate.Remove(m_OnSymbolFound, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			tiersConfig = configsProvider.GetConfig<TicketTiersConfig>();
			scratchConfig = configsProvider.GetConfig<ScratchConfig>();
		}

		// [recovered]
		private void OnEnable()
		{
			Ticket.ScratchSurface.OnScratched += FindUncoveredSymbols;
			Ticket.ScratchSurface.OnRevealed += ShowResult;
			stamp.OnLetteringChanged += RefreshPrintRenderers;
			RefreshPrintRenderers();
		}

		// [recovered]
		private void OnDisable()
		{
			Ticket.ScratchSurface.OnScratched -= FindUncoveredSymbols;
			Ticket.ScratchSurface.OnRevealed -= ShowResult;
			stamp.OnLetteringChanged -= RefreshPrintRenderers;
		}

		// [recovered]
		private void RefreshPrintRenderers()
		{
			GetComponentsInChildren(includeInactive: true, printRenderers);
			for (int i = 0; i < printRenderers.Count; i++)
			{
				printRenderers[i].forceRenderingOff = printHiders.Count > 0;
			}
		}

		// [recovered]
		private void Start()
		{
			PrintSymbols();
			MeasureSpots();
			ShowWhatIsAlreadyUncovered();
		}

		// [recovered]
		public void HidePrint(object source)
		{
			printHiders.Add(source);
			RefreshPrintRenderers();
		}

		// [recovered]
		public void ShowPrint(object source)
		{
			if (printHiders.Remove(source) && printHiders.Count <= 0)
			{
				RefreshPrintRenderers();
			}
		}

		// [recovered]
		public void Remove()
		{
			base.gameObject.SetActive(false);
		}

		// [recovered]
		public void RestoreSymbols(IReadOnlyList<TicketTierId> savedSymbols)
		{
			symbols.Clear();
			for (int i = 0; i < savedSymbols.Count; i++)
			{
				symbols.Add(savedSymbols[i]);
			}
		}

		// [recovered]
		public int GetFoundCount(TicketTierId symbol)
		{
			if (foundSpots == null)
			{
				return 0;
			}
			int count = 0;
			for (int i = 0; i < spots.Length; i++)
			{
				if (foundSpots[i] && spots[i].Symbol == symbol)
				{
					count++;
				}
			}
			return count;
		}

		// [recovered] symbols are composed only when none were restored from a save
		private void PrintSymbols()
		{
			if (symbols.Count != spots.Length)
			{
				ComposeSymbols(Ticket.Tier);
			}
			for (int i = 0; i < spots.Length; i++)
			{
				TicketTierId symbol = symbols[i];
				spots[i].Print(symbol, tiersConfig.GetConfig(symbol).Symbol);
			}
		}

		// [recovered] matchCount copies of the ticket's own tier, optional near miss, fillers, then shuffle
		private void ComposeSymbols(TicketTierId tier)
		{
			symbols.Clear();
			for (int i = 0; i < matchCount; i++)
			{
				symbols.Add(tier);
			}
			if (tiersConfig.NearMissChance > UnityEngine.Random.value)
			{
				AddNearMiss(tier);
			}
			while (symbols.Count < spots.Length)
			{
				symbols.Add(PickFiller(tier));
			}
			Shuffle(symbols);
		}

		// [recovered] matchCount - 1 copies of one random higher tier
		private void AddNearMiss(TicketTierId tier)
		{
			fillerCandidates.Clear();
			foreach (TicketTierId candidate in tiersConfig.Configs.Keys)
			{
				if (candidate > tier)
				{
					fillerCandidates.Add(candidate);
				}
			}
			if (fillerCandidates.Count == 0)
			{
				return;
			}
			TicketTierId nearMiss = fillerCandidates[UnityEngine.Random.Range(0, fillerCandidates.Count)];
			for (int j = 0; j < matchCount - 1; j++)
			{
				symbols.Add(nearMiss);
			}
		}

		// [recovered] any other tier still below its cap: lower tiers up to matchCount - 1, higher tiers up to matchCount - 2
		private TicketTierId PickFiller(TicketTierId tier)
		{
			fillerCandidates.Clear();
			foreach (TicketTierId candidate in tiersConfig.Configs.Keys)
			{
				if (candidate != tier)
				{
					int cap = matchCount - ((candidate > tier) ? 2 : 1);
					if (CountPrinted(candidate) < cap)
					{
						fillerCandidates.Add(candidate);
					}
				}
			}
			return fillerCandidates[UnityEngine.Random.Range(0, fillerCandidates.Count)];
		}

		// [recovered]
		private int CountPrinted(TicketTierId symbol)
		{
			int count = 0;
			for (int i = 0; i < symbols.Count; i++)
			{
				if (symbols[i] == symbol)
				{
					count++;
				}
			}
			return count;
		}

		// [recovered] Fisher-Yates
		private static void Shuffle(List<TicketTierId> list)
		{
			for (int i = list.Count - 1; i > 0; i--)
			{
				int j = UnityEngine.Random.Range(0, i + 1);
				TicketTierId value = list[j];
				TicketTierId value2 = list[i];
				list[i] = value;
				list[j] = value2;
			}
		}

		// [recovered]
		private void MeasureSpots()
		{
			spotFoilRects = new Rect[spots.Length];
			foundSpots = new bool[spots.Length];
			for (int i = 0; i < spots.Length; i++)
			{
				spotFoilRects[i] = spots[i].GetFoilRect(Ticket.ScratchSurface);
			}
		}

		// [recovered]
		private void ShowWhatIsAlreadyUncovered()
		{
			if (!Ticket.ScratchSurface.IsRevealed)
			{
				for (int i = 0; i < spots.Length; i++)
				{
					foundSpots[i] = IsSpotUncovered(i);
				}
			}
			else
			{
				ShowResult();
			}
		}

		// [recovered]
		private bool IsSpotUncovered(int spotIndex)
		{
			Rect rect = spotFoilRects[spotIndex];
			float uncoveredShare = Ticket.ScratchSurface.GetUncoveredShare(rect.min, rect.max);
			return !(uncoveredShare < scratchConfig.SpotRevealThreshold);
		}

		// [recovered]
		private void FindUncoveredSymbols(Vector3 strokeStart, Vector3 strokeEnd, float removedFoil)
		{
			for (int i = 0; i < spots.Length; i++)
			{
				if (Ticket.ScratchSurface.IsRevealed)
				{
					break;
				}
				if (!foundSpots[i] && IsSpotUncovered(i))
				{
					FindSymbol(i);
				}
			}
		}

		// [recovered]
		private void FindRemainingSymbols()
		{
			remainingSpots.Clear();
			for (int i = 0; i < foundSpots.Length; i++)
			{
				if (!foundSpots[i])
				{
					foundSpots[i] = true;
					remainingSpots.Add(i);
				}
			}
			for (int j = 0; j < remainingSpots.Count; j++)
			{
				TicketPrintSpot spot = spots[remainingSpots[j]];
				m_OnSymbolFound?.Invoke(spot, GetFoundCount(spot.Symbol));
			}
		}

		// [recovered] finding the last hidden symbol reveals the whole foil
		private void FindSymbol(int spotIndex)
		{
			foundSpots[spotIndex] = true;
			TicketPrintSpot spot = spots[spotIndex];
			m_OnSymbolFound?.Invoke(spot, GetFoundCount(spot.Symbol));
			if (IsEverySymbolFound)
			{
				Ticket.ScratchSurface.Reveal();
			}
		}

		// [recovered] winning-tier symbols glow in the tier colour, the rest fade; then the tier stamp
		private void ShowResult()
		{
			FindRemainingSymbols();
			TicketTiersConfig.TicketTierConfig config = tiersConfig.GetConfig(Ticket.Tier);
			for (int i = 0; i < spots.Length; i++)
			{
				if (spots[i].Symbol != Ticket.Tier)
				{
					spots[i].Fade();
				}
				else
				{
					spots[i].Highlight(config.Color);
				}
			}
			stamp.Show(config);
		}
	}
}
