using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Endings;
using GameScripts.Owners;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SaveGameService;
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
	public class PlayerProgressService : IPlayerProgressService, IService, IInjectable, ISaveable
	{
		private PlayerProgress playerProgress;

		private GameScripts.Services.SaveGameService.SaveGameService saveGameService;

		private IConfigsProvider configsProvider;

		private const string ProgressKey = "progress";

		[CompilerGenerated]
		private Action m_OnSaving;

		// [recovered]
		public PlayerProgress PlayerProgress
		{
			get
			{
				return playerProgress;
			}
			private set
			{
				playerProgress = value;
			}
		}

		// [recovered] ctor initial value
		public RuntimePlayerProgress RuntimePlayerProgress { get; private set; } = new RuntimePlayerProgress();

		// [recovered]
		public bool HasGameInProgress => playerProgress.TicketRooms.Rooms.Count > 0;

		public event Action OnSaving
		{
			[CompilerGenerated]
			add
			{
				m_OnSaving = (Action)Delegate.Combine(m_OnSaving, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnSaving = (Action)Delegate.Remove(m_OnSaving, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(GameScripts.Services.SaveGameService.SaveGameService saveGameService, IConfigsProvider configsProvider)
		{
			this.saveGameService = saveGameService;
			this.configsProvider = configsProvider;
		}

		// [recovered] OnSaving lets other services write their state into PlayerProgress first.
		public void Save()
		{
			if (playerProgress == null)
			{
				Debug.LogError("The progress isn't saved: it failed to load.");
				return;
			}
			m_OnSaving?.Invoke();
			saveGameService.Save(ProgressKey, playerProgress);
		}

		// [recovered]
		public void Load()
		{
			playerProgress = saveGameService.Load(ProgressKey, new PlayerProgress());
			FixPlayerProgress();
		}

		// [recovered] migrates older saves: missing sub-objects, sound/rumble flags, vault code and ending.
		private void FixPlayerProgress()
		{
			PlayerProgress progress = playerProgress;
			if (progress.Currencies == null)
			{
				progress.Currencies = new CurrenciesData();
			}
			progress = playerProgress;
			if (progress.Tutorials == null)
			{
				progress.Tutorials = new TutorialsData();
			}
			progress = playerProgress;
			if (progress.Upgrades == null)
			{
				progress.Upgrades = new UpgradesData();
			}
			progress = playerProgress;
			if (progress.TicketRooms == null)
			{
				progress.TicketRooms = new TicketRoomsData();
			}
			progress = playerProgress;
			if (progress.Settings == null)
			{
				progress.Settings = new SettingsData();
			}
			progress = playerProgress;
			if (progress.Vault == null)
			{
				progress.Vault = new VaultData();
			}
			progress = playerProgress;
			if (progress.StoryNotes == null)
			{
				progress.StoryNotes = new StoryNotesData();
			}
			playerProgress.StoryNotes.AddMissingLists();
			progress = playerProgress;
			if (progress.Stats == null)
			{
				progress.Stats = new StatsData();
			}
			progress = playerProgress;
			if (progress.Endings == null)
			{
				progress.Endings = new EndingsData();
			}
			playerProgress.Endings.AddMissingLists();
			MoveSoundAndRumbleSwitchesIntoSettings();
			if (!playerProgress.Vault.IsCodeDealt)
			{
				DealVaultCode();
			}
			VaultData vault = playerProgress.Vault;
			if (vault.IsOpen && vault.Ending == EndingId.None)
			{
				DrawEndingForOpenVault();
			}
		}

		// [recovered]
		private void DrawEndingForOpenVault()
		{
			List<EndingId> endings = configsProvider.GetConfig<EndingsConfig>().Endings;
			playerProgress.Vault.Open(playerProgress.Endings.Draw(endings));
		}

		// [recovered] old saves kept sound/rumble as bools; "off" becomes a 0 setting once.
		private void MoveSoundAndRumbleSwitchesIntoSettings()
		{
			if (!playerProgress.IsSoundEnabled)
			{
				playerProgress.Settings.SetValue(SettingId.MasterVolume, 0f);
				playerProgress.IsSoundEnabled = true;
			}
			if (!playerProgress.IsVibroEnabled)
			{
				playerProgress.Settings.SetValue(SettingId.Rumble, 0f);
				playerProgress.IsVibroEnabled = true;
			}
		}

		// [recovered]
		public void Clear()
		{
			playerProgress = new PlayerProgress();
			DealVaultCode();
		}

		// [recovered] new game: settings, currencies, vault and endings are kept.
		public void ClearGameProgress()
		{
			playerProgress.TicketRooms.Rooms.Clear();
			playerProgress.Upgrades.Levels.Clear();
			playerProgress.Tutorials.CompletedTutorials.Clear();
			playerProgress.StoryNotes.Clear();
			playerProgress.Stats.Clear();
			playerProgress.IsPlayedFirstTime = false;
			DealVaultCode();
		}

		// [recovered]
		private void DealVaultCode()
		{
			List<OwnerId> owners = new List<OwnerId>(configsProvider.GetConfig<OwnersConfig>().Configs.Keys);
			playerProgress.Vault.DealCode(configsProvider.GetConfig<VaultCodeConfig>().DealCode(owners));
		}
	}
}
