using System;
using System.Runtime.CompilerServices;
using UnityEngine;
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

		// [recovered]
		public string KeyBindings => playerProgressService.PlayerProgress.Settings.KeyBindings;

		// [recovered]
		private SettingsData PlayerSettings => playerProgressService.PlayerProgress.Settings;

		// [recovered]
		private static bool CanSwitchHdrOutput => (SystemInfo.hdrDisplaySupportFlags & HDRDisplaySupportFlags.RuntimeSwitchable) != 0 && HDROutputSettings.main.available;

		public event Action<SettingId> OnSettingChanged
		{
			add
			{
				m_OnSettingChanged = (Action<SettingId>)Delegate.Combine(m_OnSettingChanged, value);
			}
			remove
			{
				m_OnSettingChanged = (Action<SettingId>)Delegate.Remove(m_OnSettingChanged, value);
			}
		}

		public event Action OnKeyBindingsChanged
		{
			add
			{
				m_OnKeyBindingsChanged = (Action)Delegate.Combine(m_OnKeyBindingsChanged, value);
			}
			remove
			{
				m_OnKeyBindingsChanged = (Action)Delegate.Remove(m_OnKeyBindingsChanged, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, GameScripts.Services.SaveGameService.SaveGameService saveGameService, IConfigsProvider configsProvider)
		{
			this.playerProgressService = playerProgressService;
			this.saveGameService = saveGameService;
			config = configsProvider.GetConfig<SettingsConfig>();
		}

		// [recovered:inferred] Load body is cut off in Cpp2IL after loading the computer settings; the
		// migration call (keep values only when no computer settings file existed yet) is reconstructed.
		public void Load()
		{
			bool hasComputerSettings = saveGameService.FileExists(ComputerSettingsFile);
			computerSettings = saveGameService.Load(ComputerSettingsKey, new SettingsData(), ComputerSettingsFile);
			MoveComputerSettingsOutOfPlayerSettings(!hasComputerSettings);
		}

		// [recovered]
		public void Save()
		{
			SaveComputerSettings();
		}

		// [recovered]
		void ISaveable.Save()
		{
			SaveComputerSettings();
		}

		// [recovered]
		public float GetValue(SettingId id)
		{
			if (GetSettings(id).TryGetValue(id, out float value))
			{
				return value;
			}
			return config.GetConfig(id).DefaultValue;
		}

		// [recovered]
		public bool IsSet(SettingId id)
		{
			return GetSettings(id).TryGetValue(id, out _);
		}

		// [recovered]
		public bool IsOn(SettingId id)
		{
			return GetValue(id) >= 0.5f;
		}

		// [recovered]
		public int GetChoice(SettingId id)
		{
			return Mathf.RoundToInt(GetValue(id));
		}

		// [recovered]
		public float GetChoiceValue(SettingId id)
		{
			SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
			int choice = Mathf.RoundToInt(GetValue(id));
			return settingConfig.GetChoiceValue(choice);
		}

		// [recovered]
		public bool HasChoiceSettingsChanged(SettingId id)
		{
			SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
			SettingValue[] choiceSettings = settingConfig.GetChoiceSettings(Mathf.RoundToInt(GetValue(id)));
			foreach (SettingValue settingValue in choiceSettings)
			{
				float current = GetValue(settingValue.Id);
				float expected = config.GetConfig(settingValue.Id).Constrain(settingValue.Value);
				if (!Mathf.Approximately(expected, current))
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		public bool IsAvailable(SettingId id)
		{
			SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
			if (settingConfig.RequiresHdrDisplay && !CanSwitchHdrOutput)
			{
				return false;
			}
			SettingValue unavailableWhile = settingConfig.UnavailableWhile;
			if (unavailableWhile.Id == SettingId.None)
			{
				return true;
			}
			return !Mathf.Approximately(unavailableWhile.Value, GetValue(unavailableWhile.Id));
		}

		// [recovered]
		public SettingsConfig.SettingConfig GetConfig(SettingId id)
		{
			return config.GetConfig(id);
		}

		// [recovered]
		public void SetValue(SettingId id, float value)
		{
			float constrained = config.GetConfig(id).Constrain(value);
			SettingsData settings = GetSettings(id);
			if (settings.TryGetValue(id, out float current) && Mathf.Approximately(constrained, current))
			{
				return;
			}
			settings.SetValue(id, constrained);
			m_OnSettingChanged?.Invoke(id);
		}

		// [recovered]
		public void SelectChoice(SettingId id, int choice)
		{
			SetValue(id, choice);
			SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
			SettingValue[] choiceSettings = settingConfig.GetChoiceSettings(Mathf.RoundToInt(GetValue(id)));
			foreach (SettingValue settingValue in choiceSettings)
			{
				SetValue(settingValue.Id, settingValue.Value);
			}
		}

		// [recovered]
		public void TurnOn(SettingId id)
		{
			SetValue(id, 1f);
		}

		// [recovered]
		public void TurnOff(SettingId id)
		{
			SetValue(id, 0f);
		}

		// [recovered]
		public void ResetToDefault(SettingId id)
		{
			SetValue(id, config.GetConfig(id).DefaultValue);
		}

		// [recovered]
		public void SetKeyBindings(string keyBindings)
		{
			playerProgressService.PlayerProgress.Settings.KeyBindings = keyBindings;
			m_OnKeyBindingsChanged?.Invoke();
		}

		// [recovered]
		private SettingsData GetSettings(SettingId id)
		{
			if (config.GetConfig(id).IsPerComputer)
			{
				return computerSettings;
			}
			return playerProgressService.PlayerProgress.Settings;
		}

		// [recovered]
		private void SaveComputerSettings()
		{
			saveGameService.Save(ComputerSettingsKey, computerSettings, ComputerSettingsFile);
		}

		// [recovered]
		private void MoveComputerSettingsOutOfPlayerSettings(bool isKeepingValues)
		{
			SettingsData playerSettings = playerProgressService.PlayerProgress.Settings;
			for (int i = playerSettings.Values.Count - 1; i >= 0; i--)
			{
				SettingValue settingValue = playerSettings.Values[i];
				if (config.Contains(settingValue.Id) && GetConfig(settingValue.Id).IsPerComputer)
				{
					if (isKeepingValues)
					{
						computerSettings.SetValue(settingValue.Id, settingValue.Value);
					}
					playerSettings.Values.RemoveAt(i);
				}
			}
		}
	}
}
