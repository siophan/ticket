using GameScripts.Services.SettingsService;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingSliderRow : SettingRow
	{
		[SerializeField]
		private Slider slider;

		[SerializeField]
		private TMP_Text valueLabel;

		// [recovered] ctor initializer
		[SerializeField]
		private float padStep = 0.05f;

		// [recovered] ctor initializer
		[SerializeField]
		private LocalizedString percentFormat = new LocalizedString();

		// [recovered]
		protected override void Start()
		{
			slider.minValue = 0f;
			slider.maxValue = 1f;
			base.Start();
			slider.onValueChanged.AddListener(Write);
		}

		// [recovered]
		protected override void OnDestroy()
		{
			base.OnDestroy();
			slider.onValueChanged.RemoveListener(Write);
		}

		// [recovered]
		private void Write(float sliderPosition)
		{
			SettingsService.SetValue(Id, Config.GetValueAtSliderPosition(sliderPosition));
			ShowValue();
		}

		// [recovered]
		public override void StepLeft()
		{
			Nudge(-1);
		}

		// [recovered]
		public override void StepRight()
		{
			Nudge(1);
		}

		// [recovered]
		private void Nudge(int direction)
		{
			if (!IsAvailable)
			{
				return;
			}
			float value = SettingsService.GetValue(Id);
			float newValue = Config.Constrain(Config.GetValueAtSliderPosition((float)direction * padStep + Config.GetSliderPosition(value)));
			if (Mathf.Approximately(value, newValue))
			{
				newValue = Config.Constrain((float)direction * Config.Step + value);
			}
			SettingsService.SetValue(Id, newValue);
		}

		// [recovered]
		protected override void ShowValueNow()
		{
			ShowValue();
		}

		// [recovered]
		protected override void ShowValue()
		{
			float value = SettingsService.GetValue(Id);
			slider.SetValueWithoutNotify(Config.GetSliderPosition(value));
			valueLabel.text = FormatValue(value);
		}

		// [recovered]
		private string FormatValue(float value)
		{
			SettingsConfig.SettingConfig config = Config;
			if (!(config.MinValue < value) && !config.MinValueLabel.IsEmpty)
			{
				return config.MinValueLabel.GetLocalizedString();
			}
			System.IFormatProvider formatter = LocalizationSettings.SelectedLocale.Formatter;
			if (config.Format == SettingsConfig.SettingConfig.ValueFormats.Percent)
			{
				return percentFormat.GetLocalizedString(Mathf.RoundToInt(value * 100f));
			}
			if (config.Format == SettingsConfig.SettingConfig.ValueFormats.TwoDecimals)
			{
				return value.ToString("0.00", formatter);
			}
			return Mathf.RoundToInt(value).ToString(formatter);
		}
	}
}
