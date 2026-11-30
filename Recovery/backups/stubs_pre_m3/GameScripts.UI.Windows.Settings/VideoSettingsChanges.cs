using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.SettingsService;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	[RequireComponent(typeof(SettingsPage))]
	public class VideoSettingsChanges : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton applyButton;

		private readonly Dictionary<SettingId, float> appliedValues;

		private ISettingsService settingsService;

		private IGraphicsSettingsService graphicsSettingsService;

		private IUIService uiService;

		private SettingsPage page;

		private SettingsPopup popup;

		private SettingsPage Page => null;

		[Inject]
		private void Construct(ISettingsService settingsService, IGraphicsSettingsService graphicsSettingsService, IUIService uiService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void ApplyChanges()
		{
		}

		public void DiscardChanges()
		{
		}

		private void BeginChanges()
		{
		}

		private void EndChanges()
		{
		}

		private void StopFollowingChanges()
		{
		}

		private void FollowChange(SettingId id)
		{
		}

		private void RememberAppliedValues()
		{
		}

		private static bool IsFollowedByAny(SettingRow[] rows, SettingId id)
		{
			return false;
		}

		private bool HasUnappliedChanges()
		{
			return false;
		}

		private void ShowApplyButtonState()
		{
		}
	}
}
