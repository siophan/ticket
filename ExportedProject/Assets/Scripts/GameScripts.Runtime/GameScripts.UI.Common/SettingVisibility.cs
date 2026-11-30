using DG.Tweening;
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
		private float fadeDuration = 0.15f;

		private ISettingsService settingsService;

		private CanvasGroup canvasGroup;

		private CanvasGroup CanvasGroup // [recovered]
		{
			get
			{
				if ((bool)canvasGroup)
				{
					return canvasGroup;
				}
				return canvasGroup = GetComponent<CanvasGroup>();
			}
		}

		private bool IsShownBySetting => settingsService.IsOn(setting); // [recovered] (ISettingsService slot 7 = IsOn)

		[Inject]
		private void Construct(ISettingsService settingsService) // [recovered]
		{
			this.settingsService = settingsService;
		}

		private void Start() // [recovered]
		{
			CanvasGroup.alpha = IsShownBySetting ? 1f : 0f;
			CanvasGroup.blocksRaycasts = IsShownBySetting;
			settingsService.OnSettingChanged += FollowSetting;
		}

		private void OnDestroy() // [recovered]
		{
			if (settingsService != null)
			{
				settingsService.OnSettingChanged -= FollowSetting;
			}
		}

		private void FollowSetting(SettingId id) // [recovered]
		{
			if (id == setting)
			{
				CanvasGroup.blocksRaycasts = IsShownBySetting;
				CanvasGroup.DOKill();
				CanvasGroup.DOFade(IsShownBySetting ? 1f : 0f, fadeDuration).SetUpdate(true).SetLink(gameObject);
			}
		}
	}
}
