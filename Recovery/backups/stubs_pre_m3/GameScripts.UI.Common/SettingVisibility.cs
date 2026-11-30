using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.UI.Common
{
	[RequireComponent(typeof(CanvasGroup))]
	public class SettingVisibility : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private SettingId setting;

		[SerializeField]
		[Unit(Units.Second)]
		private float fadeDuration;

		private ISettingsService settingsService;

		private CanvasGroup canvasGroup;

		private CanvasGroup CanvasGroup => null;

		private bool IsShownBySetting => false;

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
