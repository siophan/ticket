using System;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SaveGameService;

namespace GameScripts.Services.SettingsService
{
	public class SettingsService : ISettingsService, IService, IInjectable, ISaveable
	{
		private const string ComputerSettingsFile = "ComputerSettings.es3";

		private const string ComputerSettingsKey = "settings";

		private IPlayerProgressService playerProgressService;

		private GameScripts.Services.SaveGameService.SaveGameService saveGameService;

		private SettingsConfig config;

		private SettingsData computerSettings;

		[CompilerGenerated]
		private Action<SettingId> m_OnSettingChanged;

		[CompilerGenerated]
		private Action m_OnKeyBindingsChanged;

		public string KeyBindings => null;

		private SettingsData PlayerSettings => null;

		private static bool CanSwitchHdrOutput => false;

		public event Action<SettingId> OnSettingChanged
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

		public event Action OnKeyBindingsChanged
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
		private void Construct(IPlayerProgressService playerProgressService, GameScripts.Services.SaveGameService.SaveGameService saveGameService, IConfigsProvider configsProvider)
		{
		}

		public void Load()
		{
		}

		public void Save()
		{
		}

		void ISaveable.Save()
		{
		}

		public float GetValue(SettingId id)
		{
			return 0f;
		}

		public bool IsSet(SettingId id)
		{
			return false;
		}

		public bool IsOn(SettingId id)
		{
			return false;
		}

		public int GetChoice(SettingId id)
		{
			return 0;
		}

		public float GetChoiceValue(SettingId id)
		{
			return 0f;
		}

		public bool HasChoiceSettingsChanged(SettingId id)
		{
			return false;
		}

		public bool IsAvailable(SettingId id)
		{
			return false;
		}

		public SettingsConfig.SettingConfig GetConfig(SettingId id)
		{
			return null;
		}

		public void SetValue(SettingId id, float value)
		{
		}

		public void SelectChoice(SettingId id, int choice)
		{
		}

		public void TurnOn(SettingId id)
		{
		}

		public void TurnOff(SettingId id)
		{
		}

		public void ResetToDefault(SettingId id)
		{
		}

		public void SetKeyBindings(string keyBindings)
		{
		}

		private SettingsData GetSettings(SettingId id)
		{
			return null;
		}

		private void SaveComputerSettings()
		{
		}

		private void MoveComputerSettingsOutOfPlayerSettings(bool isKeepingValues)
		{
		}
	}
}
