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

		private Volume Volume => null;

		[Inject]
		private void Construct(ISettingsService settingsService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void FollowSetting(SettingId id)
		{
		}
	}
}
