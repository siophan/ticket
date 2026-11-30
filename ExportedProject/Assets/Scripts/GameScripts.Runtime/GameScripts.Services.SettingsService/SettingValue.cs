using System;
using UnityEngine;

namespace GameScripts.Services.SettingsService
{
	[Serializable]
	public class SettingValue
	{
		[field: SerializeField]
		public SettingId Id { get; private set; }

		[field: SerializeField]
		public float Value { get; set; }

		// [recovered]
		public SettingValue(SettingId id, float value)
		{
			Id = id;
			Value = value;
		}
	}
}
