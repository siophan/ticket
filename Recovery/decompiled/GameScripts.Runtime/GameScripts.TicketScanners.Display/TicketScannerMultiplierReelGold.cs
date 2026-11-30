using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.TicketScanners.Display;

public class TicketScannerMultiplierReelGold : MonoBehaviour, IInjectable
{
	private IUpgradesService upgradesService;

	private TicketScannerMultiplierReel reel;

	private TicketScannerMultiplierReel Reel
	{
		get
		{
			if ((bool)reel)
			{
				return reel;
			}
			return reel = GetComponent<TicketScannerMultiplierReel>();
		}
	}

	private void Construct(IUpgradesService upgradesService)
	{
		this.upgradesService = upgradesService;
		Action<UpgradeRank> action = TurnGoldOnceBought;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void Start()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if ((nint)obj > 0)
		{
			TicketScannerMultiplierReel ticketScannerMultiplierReel = Reel;
			ticketScannerMultiplierReel.TurnGold();
		}
	}

	private void OnDestroy()
	{
		if (upgradesService != null)
		{
			Action<UpgradeRank> action = TurnGoldOnceBought;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void TurnGoldOnceBought(UpgradeRank rank)
	{
		//IL_0031: Invalid comparison between VT and I4
		if ((bool)this)
		{
			if (rank == (UpgradeRank)(object)25)
			{
				TicketScannerMultiplierReel ticketScannerMultiplierReel = Reel;
				ticketScannerMultiplierReel.TurnGold();
			}
		}
		else
		{
			Action<UpgradeRank> action = TurnGoldOnceBought;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}
}
