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
			public float MaxValue { get; private set; } = 1f;

			[field: SerializeField]
			public float Step { get; private set; }

			[field: SerializeField]
			public bool IsGeometric { get; private set; }

			[field: SerializeField]
			public ValueFormats Format { get; private set; }

			[field: SerializeField]
			public LocalizedString MinValueLabel { get; private set; } = new LocalizedString();

			[field: SerializeField]
			public LocalizedString[] ChoiceLabels { get; private set; } = Array.Empty<LocalizedString>();

			[field: SerializeField]
			public float[] ChoiceValues { get; private set; } = Array.Empty<float>();

			[field: SerializeField]
			public ChoiceSettings[] SettingsPerChoice { get; private set; } = Array.Empty<ChoiceSettings>();

			[field: SerializeField]
			public LocalizedString CustomChoiceLabel { get; private set; } = new LocalizedString();

			[field: SerializeField]
			public SettingValue UnavailableWhile { get; private set; } = new SettingValue(SettingId.None, 0f);

			[field: SerializeField]
			public bool RequiresHdrDisplay { get; private set; }

			[field: SerializeField]
			public bool KeepOnReset { get; private set; }

			// [recovered]
			public float DefaultValue
			{
				get
				{
					if (IsToggle)
					{
						return defaultOn ? 1f : 0f;
					}
					if (IsChoice)
					{
						return defaultChoice;
					}
					return defaultValue;
				}
			}

			private bool IsToggle => Kind == Kinds.Toggle;

			private bool IsSlider => Kind == Kinds.Slider;

			private bool IsChoice => Kind == Kinds.Choice;

			private bool HasDefaultValue => Kind == Kinds.Slider || Kind == Kinds.Number;

			private bool HasChoices => Kind == Kinds.Toggle || Kind == Kinds.Choice;

			private bool HasSettingsPerChoice => Kind == Kinds.Choice && SettingsPerChoice.Length > 0;

			// [recovered]
			public float Constrain(float value)
			{
				switch (Kind)
				{
				case Kinds.Toggle:
					return value < 0.5f ? 0f : 1f;
				case Kinds.Choice:
					return Mathf.Clamp(Mathf.RoundToInt(value), 0f, Mathf.Max(ChoiceLabels.Length - 1f, 0f));
				case Kinds.Number:
					return Mathf.Round(value);
				default:
					return Mathf.Clamp(Snap(value), MinValue, MaxValue);
				}
			}

			// [recovered]
			public float GetSliderPosition(float value)
			{
				if (IsGeometric)
				{
					return Mathf.Clamp01(Mathf.Log(value / MinValue) / Mathf.Log(MaxValue / MinValue));
				}
				if (MinValue == MaxValue)
				{
					return 0f;
				}
				return Mathf.Clamp01((value - MinValue) / (MaxValue - MinValue));
			}

			// [recovered]
			public float GetValueAtSliderPosition(float position)
			{
				if (IsGeometric)
				{
					return Mathf.Pow(MaxValue / MinValue, position) * MinValue;
				}
				return (MaxValue - MinValue) * Mathf.Clamp01(position) + MinValue;
			}

			// [recovered]
			public float GetChoiceValue(int choice)
			{
				if (choice < ChoiceValues.Length)
				{
					return ChoiceValues[choice];
				}
				return choice;
			}

			// [recovered]
			public SettingValue[] GetChoiceSettings(int choice)
			{
				if (choice < SettingsPerChoice.Length)
				{
					return SettingsPerChoice[choice].Values;
				}
				return Array.Empty<SettingValue>();
			}

			// [recovered]
			public bool SetsOtherSettings(SettingId id)
			{
				foreach (ChoiceSettings choiceSettings in SettingsPerChoice)
				{
					foreach (SettingValue settingValue in choiceSettings.Values)
					{
						if (settingValue.Id == id)
						{
							return true;
						}
					}
				}
				return false;
			}

			// [recovered]
			private float Snap(float value)
			{
				if (Step > 0f)
				{
					return Mathf.Round((value - MinValue) / Step) * Step + MinValue;
				}
				return value;
			}
		}

		[Serializable]
		public class ChoiceSettings
		{
			[field: SerializeField]
			public SettingValue[] Values { get; private set; } = Array.Empty<SettingValue>();
		}
	}
}
