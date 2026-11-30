using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingMonitorRow : SettingStepperRow
	{
		// [recovered] ctor initializer
		[SerializeField]
		private LocalizedString labelFormat = new LocalizedString();

		// [recovered] ctor initializer
		private readonly List<DisplayInfo> displays = new List<DisplayInfo>();

		// [recovered]
		protected override int ChoiceCount => displays.Count;

		// [recovered]
		protected override int CurrentChoice
		{
			get
			{
				int choice = (int)SettingsService.GetValue(Id);
				if (choice >= 0 && choice < displays.Count)
				{
					return choice;
				}
				return Mathf.Max(displays.IndexOf(Screen.mainWindowDisplayInfo), 0);
			}
		}

		// [recovered]
		protected override void Start()
		{
			Screen.GetDisplayLayout(displays);
			base.Start();
		}

		// [recovered]
		protected override string GetChoiceLabel(int choice)
		{
			return labelFormat.GetLocalizedString(choice + 1);
		}

		// [recovered]
		protected override void Select(int choice)
		{
			SettingsService.SetValue(Id, choice);
		}
	}
}
