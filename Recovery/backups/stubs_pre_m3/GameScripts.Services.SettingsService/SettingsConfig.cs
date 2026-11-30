using System;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Services.SettingsService
{
	[CreateAssetMenu(fileName = "SettingsConfig", menuName = "Configs/SettingsConfig")]
	public class SettingsConfig : ConfigsContainerDictionary<SettingsConfig.SettingConfig, SettingId>
	{
		[Serializable]
		public class SettingConfig
		{
			public enum Kinds
			{
				Toggle,
				Slider,
				Choice,
				Number
			}

			public enum ValueFormats
			{
				Percent,
				TwoDecimals,
				WholeNumber
			}

			[SerializeField]
			private bool defaultOn;

			[SerializeField]
			private float defaultValue;

			[SerializeField]
			private int defaultChoice;

			[field: SerializeField]
			public Kinds Kind { get; private set; }

			[field: SerializeField]
			public bool IsPerComputer { get; private set; }

			[field: SerializeField]
			public float MinValue { get; private set; }

			[field: SerializeField]
			public float MaxValue { get; private set; }

			[field: SerializeField]
			public float Step { get; private set; }

			[field: SerializeField]
			public bool IsGeometric { get; private set; }

			[field: SerializeField]
			public ValueFormats Format { get; private set; }

			[field: SerializeField]
			public LocalizedString MinValueLabel { get; private set; }

			[field: SerializeField]
			public LocalizedString[] ChoiceLabels { get; private set; }

			[field: SerializeField]
			public float[] ChoiceValues { get; private set; }

			[field: SerializeField]
			public ChoiceSettings[] SettingsPerChoice { get; private set; }

			[field: SerializeField]
			public LocalizedString CustomChoiceLabel { get; private set; }

			[field: SerializeField]
			public SettingValue UnavailableWhile { get; private set; }

			[field: SerializeField]
			public bool RequiresHdrDisplay { get; private set; }

			[field: SerializeField]
			public bool KeepOnReset { get; private set; }

			public float DefaultValue => 0f;

			private bool IsToggle => false;

			private bool IsSlider => false;

			private bool IsChoice => false;

			private bool HasDefaultValue => false;

			private bool HasChoices => false;

			private bool HasSettingsPerChoice => false;

			public float Constrain(float value)
			{
				return 0f;
			}

			public float GetSliderPosition(float value)
			{
				return 0f;
			}

			public float GetValueAtSliderPosition(float position)
			{
				return 0f;
			}

			public float GetChoiceValue(int choice)
			{
				return 0f;
			}

			public SettingValue[] GetChoiceSettings(int choice)
			{
				return null;
			}

			public bool SetsOtherSettings(SettingId id)
			{
				return false;
			}

			private float Snap(float value)
			{
				return 0f;
			}
		}

		[Serializable]
		public class ChoiceSettings
		{
			[field: SerializeField]
			public SettingValue[] Values { get; private set; }
		}
	}
}
