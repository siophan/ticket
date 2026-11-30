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
	[Serializable]
	public class PlayerProgress
	{
		[field: SerializeField]
		public int CurrentLevelNumber { get; set; }

		[field: SerializeField]
		public int CurrentLevelIndex { get; set; }

		[field: SerializeField]
		public bool IsVibroEnabled { get; set; }

		[field: SerializeField]
		public bool IsSoundEnabled { get; set; }

		[field: SerializeField]
		public bool IsPlayedFirstTime { get; set; }

		[field: SerializeField]
		public CurrenciesData Currencies { get; set; }

		[field: SerializeField]
		public TutorialsData Tutorials { get; set; }

		[field: SerializeField]
		public UpgradesData Upgrades { get; set; }

		[field: SerializeField]
		public TicketRoomsData TicketRooms { get; set; }

		[field: SerializeField]
		public SettingsData Settings { get; set; }

		[field: SerializeField]
		public VaultData Vault { get; set; }

		[field: SerializeField]
		public StoryNotesData StoryNotes { get; set; }

		[field: SerializeField]
		public StatsData Stats { get; set; }

		[field: SerializeField]
		public EndingsData Endings { get; set; }
	}
}
