using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.UI.Windows
{
	public class HUDScale : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private RectTransform[] pieces;

		private ISettingsService settingsService;

		[Inject]
		private void Construct(ISettingsService settingsService) // [recovered]
		{
			this.settingsService = settingsService;
		}

		private void Start() // [recovered]
		{
			ApplyScale();
			settingsService.OnSettingChanged += FollowHudScaleSetting;
		}

		private void OnDestroy() // [recovered]
		{
			if (settingsService != null)
			{
				settingsService.OnSettingChanged -= FollowHudScaleSetting;
			}
		}

		private void FollowHudScaleSetting(SettingId id) // [recovered]
		{
			if (id == SettingId.HudScale)
			{
				ApplyScale();
			}
		}

		private void ApplyScale() // [recovered] (interface slot 5 = GetValue)
		{
			float scale = settingsService.GetValue(SettingId.HudScale);
			for (int i = 0; i < pieces.Length; i++)
			{
				pieces[i].localScale = new Vector3(scale, scale, 1f);
			}
		}
	}
}
