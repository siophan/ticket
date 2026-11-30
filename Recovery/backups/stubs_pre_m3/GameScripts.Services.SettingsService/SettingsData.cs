using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Services.SettingsService
{
	[Serializable]
	public class SettingsData
	{
		[field: SerializeField]
		public List<SettingValue> Values { get; private set; }

		[field: SerializeField]
		public string KeyBindings { get; set; }

		public bool TryGetValue(SettingId id, out float value)
		{
			value = default;
			return false;
		}

		public void SetValue(SettingId id, float value)
		{
		}
	}
}
