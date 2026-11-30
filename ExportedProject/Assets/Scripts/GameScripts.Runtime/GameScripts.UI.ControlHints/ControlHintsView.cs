using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.UI.ControlHints
{
	public class ControlHintsView : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private ControlHintView[] hints;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		[Unit(Units.Second)]
		private float settingFadeDuration;

		private ISettingsService settingsService;

		private bool IsShownBySetting => settingsService.IsOn(SettingId.ControlHints); // [recovered]

		[Inject]
		private void Construct(ISettingsService settingsService) // [recovered]
		{
			this.settingsService = settingsService;
		}

		private void Start() // [recovered]
		{
			canvasGroup.alpha = IsShownBySetting ? 1f : 0f;
			settingsService.OnSettingChanged += FollowControlHintsSetting;
		}

		private void OnDestroy() // [recovered]
		{
			if (settingsService != null)
			{
				settingsService.OnSettingChanged -= FollowControlHintsSetting;
			}
		}

		public void ShowHint(ControlHintId id) // [recovered]
		{
			GetHint(id).Show();
		}

		public void HideHint(ControlHintId id) // [recovered]
		{
			GetHint(id).Hide();
		}

		public void HideAllNow() // [recovered]
		{
			for (int i = 0; i < hints.Length; i++)
			{
				hints[i].HideNow();
			}
		}

		private void FollowControlHintsSetting(SettingId id) // [recovered]
		{
			if (id == SettingId.ControlHints)
			{
				canvasGroup.DOKill();
				canvasGroup.DOFade(IsShownBySetting ? 1f : 0f, settingFadeDuration).SetUpdate(true).SetLink(gameObject);
			}
		}

		private ControlHintView GetHint(ControlHintId id) // [recovered]
		{
			for (int i = 0; i < hints.Length; i++)
			{
				if (hints[i].Id == id)
				{
					return hints[i];
				}
			}
			throw new System.ArgumentOutOfRangeException("id", id, name + " has no row for this control.");
		}
	}
}
