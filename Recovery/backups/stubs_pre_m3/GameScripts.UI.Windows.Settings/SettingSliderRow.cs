using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingSliderRow : SettingRow
	{
		[SerializeField]
		private Slider slider;

		[SerializeField]
		private TMP_Text valueLabel;

		[SerializeField]
		private float padStep;

		[SerializeField]
		private LocalizedString percentFormat;

		protected override void Start()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void Write(float sliderPosition)
		{
		}

		public override void StepLeft()
		{
		}

		public override void StepRight()
		{
		}

		private void Nudge(int direction)
		{
		}

		protected override void ShowValueNow()
		{
		}

		protected override void ShowValue()
		{
		}

		private string FormatValue(float value)
		{
			return null;
		}
	}
}
