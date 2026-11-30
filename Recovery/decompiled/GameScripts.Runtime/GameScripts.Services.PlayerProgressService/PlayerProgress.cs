using System;
using Cpp2ILInjected;
using GameScripts.Currency.Common;
using GameScripts.Endings;
using GameScripts.Services.SettingsService;
using GameScripts.Stats;
using GameScripts.StoryNotes;
using GameScripts.TicketRooms;
using GameScripts.Tutorials;
using GameScripts.Upgrades;
using GameScripts.Vaults;

namespace GameScripts.Services.PlayerProgressService;

[Serializable]
public class PlayerProgress
{
	public int CurrentLevelNumber
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	} = 1;

	public int CurrentLevelIndex
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public bool IsVibroEnabled
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	} = true;

	public bool IsSoundEnabled
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public bool IsPlayedFirstTime
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public CurrenciesData Currencies
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public TutorialsData Tutorials
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public UpgradesData Upgrades
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public TicketRoomsData TicketRooms
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public SettingsData Settings
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public VaultData Vault
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public StoryNotesData StoryNotes
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public StatsData Stats
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public EndingsData Endings
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public PlayerProgress()
	{
		CurrenciesData currenciesData = new CurrenciesData();
		Currencies__BackingField = currenciesData;
		TutorialsData tutorialsData = new TutorialsData();
		Tutorials__BackingField = tutorialsData;
		UpgradesData upgradesData = new UpgradesData();
		Upgrades__BackingField = upgradesData;
		TicketRoomsData ticketRoomsData = new TicketRoomsData();
		TicketRooms__BackingField = ticketRoomsData;
		SettingsData settingsData = new SettingsData();
		Settings__BackingField = settingsData;
		VaultData vaultData = new VaultData();
		Vault__BackingField = vaultData;
		StoryNotesData storyNotesData = new StoryNotesData();
		StoryNotes__BackingField = storyNotesData;
		StatsData statsData = new StatsData();
		Stats__BackingField = statsData;
		EndingsData endingsData = new EndingsData();
		Endings__BackingField = endingsData;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
