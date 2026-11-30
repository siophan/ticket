using System;
using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.SettingsService
{
	public interface ISettingsService : IService, IInjectable
	{
		string KeyBindings { get; }

		event Action<SettingId> OnSettingChanged;

		event Action OnKeyBindingsChanged;

		float GetValue(SettingId id);

		bool IsSet(SettingId id);

		bool IsOn(SettingId id);

		int GetChoice(SettingId id);

		float GetChoiceValue(SettingId id);

		bool HasChoiceSettingsChanged(SettingId id);

		bool IsAvailable(SettingId id);

		SettingsConfig.SettingConfig GetConfig(SettingId id);

		void SetValue(SettingId id, float value);

		void SelectChoice(SettingId id, int choice);

		void TurnOn(SettingId id);

		void TurnOff(SettingId id);

		void ResetToDefault(SettingId id);

		void SetKeyBindings(string keyBindings);

		void Save();
	}
}
