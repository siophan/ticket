using System;

namespace GameScripts.Services.SettingsService;

[Serializable]
public class SettingValue
{
	public SettingId Id
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float Value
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

	public SettingValue(SettingId id, float value)
	{
		Value__BackingField = value;
		Id__BackingField = id;
	}
}
