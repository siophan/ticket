using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Cameras
{
	[RequireComponent(typeof(Volume))]
	public class CameraMotionBlur : MonoBehaviour, IInjectable
	{
		private ISettingsService settingsService;

		private Volume volume;

		// [recovered]
		private Volume Volume
		{
			get
			{
				if ((bool)volume)
				{
					return volume;
				}
				return volume = GetComponent<Volume>();
			}
		}

		// [recovered]
		[Inject]
		private void Construct(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
		}

		// [recovered:inferred] the bool query is an unresolved interface call, read as IsOn; the volume is enabled when it returns false (as in the original)
		private void Start()
		{
			Volume.enabled = !settingsService.IsOn(SettingId.MotionBlur);
			settingsService.OnSettingChanged += FollowSetting;
		}

		// [recovered]
		private void OnDestroy()
		{
			if (settingsService != null)
			{
				settingsService.OnSettingChanged -= FollowSetting;
			}
		}

		// [recovered:inferred] see Start
		private void FollowSetting(SettingId id)
		{
			if (id == SettingId.MotionBlur)
			{
				Volume.enabled = !settingsService.IsOn(SettingId.MotionBlur);
			}
		}
	}
}
