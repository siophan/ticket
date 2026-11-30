using System.Collections.Generic;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingResolutionRow : SettingStepperRow
	{
		[SerializeField]
		private string labelFormat;

		private readonly List<Vector2Int> resolutions;

		protected override int ChoiceCount => 0;

		protected override int CurrentChoice => 0;

		protected override string CurrentLabel => null;

		private Vector2Int CurrentResolution => default;

		protected override void Start()
		{
		}

		public override void ResetToDefault()
		{
		}

		protected override string GetChoiceLabel(int choice)
		{
			return null;
		}

		protected override void Select(int choice)
		{
		}

		public override bool Follows(SettingId id)
		{
			return false;
		}

		private void FillResolutions()
		{
		}

		private string FormatResolution(Vector2Int size)
		{
			return null;
		}
	}
}
