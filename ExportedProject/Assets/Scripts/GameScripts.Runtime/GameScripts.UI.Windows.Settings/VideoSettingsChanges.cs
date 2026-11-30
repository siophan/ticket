using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.SettingsService;
using GameScripts.Services.UIService;
using GameScripts.UI.Buttons;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.UI.Windows.Settings
{
	[RequireComponent(typeof(SettingsPage))]
	public class VideoSettingsChanges : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CubequadButton applyButton;

		// [recovered] ctor initializer
		private readonly Dictionary<SettingId, float> appliedValues = new Dictionary<SettingId, float>();

		private ISettingsService settingsService;

		private IGraphicsSettingsService graphicsSettingsService;

		private IUIService uiService;

		private SettingsPage page;

		private SettingsPopup popup;

		// [recovered]
		private SettingsPage Page
		{
			get
			{
				if ((bool)page)
				{
					return page;
				}
				return page = GetComponent<SettingsPage>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(ISettingsService settingsService, IGraphicsSettingsService graphicsSettingsService, IUIService uiService)
		{
			this.settingsService = settingsService;
			this.graphicsSettingsService = graphicsSettingsService;
			this.uiService = uiService;
		}

		// [recovered]
		private void Start()
		{
			Page.OnShown += BeginChanges;
			Page.OnHidden += EndChanges;
			if (Page.IsVisible)
			{
				BeginChanges();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			Page.OnShown -= BeginChanges;
			Page.OnHidden -= EndChanges;
			StopFollowingChanges();
		}

		// [recovered]
		public void ApplyChanges()
		{
			graphicsSettingsService.ApplyVideoSettings();
			RememberAppliedValues();
			ShowApplyButtonState();
		}

		// [recovered]
		public void DiscardChanges()
		{
			foreach (KeyValuePair<SettingId, float> appliedValue in appliedValues)
			{
				settingsService.SetValue(appliedValue.Key, appliedValue.Value);
			}
			ShowApplyButtonState();
		}

		// [recovered]
		private void BeginChanges()
		{
			RememberAppliedValues();
			settingsService.OnSettingChanged -= FollowChange;
			settingsService.OnSettingChanged += FollowChange;
			popup = uiService.GetUIElementSync<SettingsPopup>(UIElementId.SettingsPopup);
			popup.OnClosed -= DiscardChanges;
			popup.OnClosed += DiscardChanges;
			ShowApplyButtonState();
		}

		// [recovered]
		private void EndChanges()
		{
			DiscardChanges();
			StopFollowingChanges();
		}

		// [recovered]
		private void StopFollowingChanges()
		{
			if (settingsService != null)
			{
				settingsService.OnSettingChanged -= FollowChange;
			}
			if ((bool)popup)
			{
				popup.OnClosed -= DiscardChanges;
			}
		}

		// [recovered]
		private void FollowChange(SettingId id)
		{
			ShowApplyButtonState();
		}

		// [recovered]
		private void RememberAppliedValues()
		{
			appliedValues.Clear();
			SettingRow[] rows = GetComponentsInChildren<SettingRow>(true);
			foreach (SettingId id in Enum.GetValues(typeof(SettingId)))
			{
				if (id != SettingId.None && IsFollowedByAny(rows, id))
				{
					appliedValues[id] = settingsService.GetValue(id);
				}
			}
		}

		// [recovered]
		private static bool IsFollowedByAny(SettingRow[] rows, SettingId id)
		{
			foreach (SettingRow row in rows)
			{
				if (row.Follows(id))
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		private bool HasUnappliedChanges()
		{
			foreach (KeyValuePair<SettingId, float> appliedValue in appliedValues)
			{
				if (!Mathf.Approximately(settingsService.GetValue(appliedValue.Key), appliedValue.Value))
				{
					return true;
				}
			}
			return false;
		}

		// [recovered]
		private void ShowApplyButtonState()
		{
			if (HasUnappliedChanges())
			{
				applyButton.Activate();
			}
			else
			{
				applyButton.Deactivate();
			}
		}
	}
}
