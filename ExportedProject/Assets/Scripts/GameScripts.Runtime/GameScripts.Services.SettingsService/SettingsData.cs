using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Services.SettingsService
{
	[Serializable]
	public class SettingsData
	{
		[field: SerializeField]
		public List<SettingValue> Values { get; private set; } = new List<SettingValue>();

		[field: SerializeField]
		public string KeyBindings { get; set; }

		// [recovered]
		public bool TryGetValue(SettingId id, out float value)
		{
			for (int i = 0; i < Values.Count; i++)
			{
				if (Values[i].Id == id)
				{
					value = Values[i].Value;
					return true;
				}
			}
			value = 0f;
			return false;
		}

		// [recovered]
		public void SetValue(SettingId id, float value)
		{
			for (int i = 0; i < Values.Count; i++)
			{
				if (Values[i].Id == id)
				{
					Values[i].Value = value;
					return;
				}
			}
			Values.Add(new SettingValue(id, value));
		}
	}
}
