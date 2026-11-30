using System;
using GameScripts.Currency.Common;
using GameScripts.Endings;
using GameScripts.Services.SettingsService;
using GameScripts.Stats;
using GameScripts.StoryNotes;
using GameScripts.TicketRooms;
using GameScripts.Tutorials;
using GameScripts.Upgrades;
using GameScripts.Vaults;
using UnityEngine;

namespace GameScripts.Services.PlayerProgressService
{
	// [recovered] property initializers from .ctor
	[Serializable]
	public class PlayerProgress
	{
		[field: SerializeField]
		public int CurrentLevelNumber { get; set; } = 1;

		[field: SerializeField]
		public int CurrentLevelIndex { get; set; }

		[field: SerializeField]
		public bool IsVibroEnabled { get; set; } = true;

		[field: SerializeField]
		public bool IsSoundEnabled { get; set; } = true;

		[field: SerializeField]
		public bool IsPlayedFirstTime { get; set; }

		[field: SerializeField]
		public CurrenciesData Currencies { get; set; } = new CurrenciesData();

		[field: SerializeField]
		public TutorialsData Tutorials { get; set; } = new TutorialsData();

		[field: SerializeField]
		public UpgradesData Upgrades { get; set; } = new UpgradesData();

		[field: SerializeField]
		public TicketRoomsData TicketRooms { get; set; } = new TicketRoomsData();

		[field: SerializeField]
		public SettingsData Settings { get; set; } = new SettingsData();

		[field: SerializeField]
		public VaultData Vault { get; set; } = new VaultData();

		[field: SerializeField]
		public StoryNotesData StoryNotes { get; set; } = new StoryNotesData();

		[field: SerializeField]
		public StatsData Stats { get; set; } = new StatsData();

		[field: SerializeField]
		public EndingsData Endings { get; set; } = new EndingsData();
	}
}
