using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingMonitorRow : SettingStepperRow
	{
		[SerializeField]
		private LocalizedString labelFormat;

		private readonly List<DisplayInfo> displays;

		protected override int ChoiceCount => 0;

		protected override int CurrentChoice => 0;

		protected override void Start()
		{
		}

		protected override string GetChoiceLabel(int choice)
		{
			return null;
		}

		protected override void Select(int choice)
		{
		}
	}
}
