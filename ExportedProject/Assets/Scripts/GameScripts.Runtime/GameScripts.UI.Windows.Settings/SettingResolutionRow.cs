using System.Collections.Generic;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	public class SettingResolutionRow : SettingStepperRow
	{
		// [recovered] ctor initializer
		[SerializeField]
		private string labelFormat = "{0} × {1}";

		// [recovered] ctor initializer
		private readonly List<Vector2Int> resolutions = new List<Vector2Int>();

		// [recovered]
		protected override int ChoiceCount => resolutions.Count;

		// [recovered]
		protected override int CurrentChoice
		{
			get
			{
				int index = resolutions.IndexOf(CurrentResolution);
				if (index < 0)
				{
					index = resolutions.Count - 1;
				}
				return index;
			}
		}

		// [recovered]
		protected override string CurrentLabel => FormatResolution(CurrentResolution);

		// [recovered]
		private Vector2Int CurrentResolution
		{
			get
			{
				int width = (int)SettingsService.GetValue(SettingId.ResolutionWidth);
				int height = (int)SettingsService.GetValue(SettingId.ResolutionHeight);
				if (width > 0 && height > 0)
				{
					return new Vector2Int(width, height);
				}
				return new Vector2Int(Screen.mainWindowDisplayInfo.width, Screen.mainWindowDisplayInfo.height);
			}
		}

		// [recovered]
		protected override void Start()
		{
			FillResolutions();
			base.Start();
		}

		// [recovered]
		public override void ResetToDefault()
		{
			SettingsService.ResetToDefault(SettingId.ResolutionWidth);
			SettingsService.ResetToDefault(SettingId.ResolutionHeight);
		}

		// [recovered]
		protected override string GetChoiceLabel(int choice)
		{
			return FormatResolution(resolutions[choice]);
		}

		// [recovered]
		protected override void Select(int choice)
		{
			SettingsService.SetValue(SettingId.ResolutionWidth, resolutions[choice].x);
			SettingsService.SetValue(SettingId.ResolutionHeight, resolutions[choice].y);
		}

		// [recovered]
		public override bool Follows(SettingId id)
		{
			return id == SettingId.ResolutionWidth || id == SettingId.ResolutionHeight;
		}

		// [recovered]
		private void FillResolutions()
		{
			resolutions.Clear();
			Resolution[] screenResolutions = Screen.resolutions;
			foreach (Resolution resolution in screenResolutions)
			{
				Vector2Int size = new Vector2Int(resolution.width, resolution.height);
				if (!resolutions.Contains(size))
				{
					resolutions.Add(size);
				}
			}
			resolutions.Sort((Vector2Int a, Vector2Int b) => (a.x != b.x) ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
		}

		// [recovered]
		private string FormatResolution(Vector2Int size)
		{
			return string.Format(labelFormat, size.x, size.y);
		}
	}
}
