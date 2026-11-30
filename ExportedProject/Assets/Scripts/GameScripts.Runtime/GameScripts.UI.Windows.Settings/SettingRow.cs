using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.UI.Windows.Settings
{
	public abstract class SettingRow : MonoBehaviour, IInjectable, IResettableSetting
	{
		[SerializeField]
		private CanvasGroup[] controls;

		// [recovered] ctor initializer
		[SerializeField]
		private float unavailableAlpha = 0.35f;

		// [recovered] ctor initializer
		[SerializeField]
		[Unit(Units.Second)]
		private float availabilityFadeDuration = 0.15f;

		[SerializeField]
		private bool trackAvailability;

		private bool wasAvailable;

		[field: SerializeField]
		public SettingId Id { get; private set; }

		protected ISettingsService SettingsService { get; private set; }

		// [recovered]
		protected SettingsConfig.SettingConfig Config => SettingsService.GetConfig(Id);

		// [recovered]
		protected bool TracksAvailability => trackAvailability;

		// [recovered]
		protected bool IsAvailable => SettingsService.IsAvailable(Id);

		// [recovered]
		[Inject]
		private void Construct(ISettingsService settingsService)
		{
			SettingsService = settingsService;
		}

		// [recovered]
		protected virtual void Start()
		{
			ShowValueNow();
			ShowAvailabilityNow();
			wasAvailable = IsAvailable;
			SettingsService.OnSettingChanged += FollowSetting;
			LocalizationSettings.SelectedLocaleChanged += ShowValueInLanguage;
		}

		// [recovered]
		private void Update()
		{
			RefreshAvailability();
		}

		// [recovered]
		private void RefreshAvailability()
		{
			if (trackAvailability)
			{
				bool isAvailable = IsAvailable;
				if (wasAvailable != isAvailable)
				{
					wasAvailable = isAvailable;
					ShowAvailability();
					ShowValueNow();
				}
			}
		}

		// [recovered]
		protected virtual void OnDestroy()
		{
			LocalizationSettings.SelectedLocaleChanged -= ShowValueInLanguage;
			if (SettingsService != null)
			{
				SettingsService.OnSettingChanged -= FollowSetting;
			}
		}

		// [recovered]
		private void ShowValueInLanguage(Locale language)
		{
			ShowValueNow();
		}

		// [recovered]
		public virtual void ResetToDefault()
		{
			if (!Config.KeepOnReset)
			{
				SettingsService.ResetToDefault(Id);
			}
		}

		// [recovered] (empty in original)
		public virtual void StepLeft()
		{
		}

		// [recovered] (empty in original)
		public virtual void StepRight()
		{
		}

		// [recovered] (empty in original)
		public virtual void Press()
		{
		}

		// [recovered]
		private void FollowSetting(SettingId id)
		{
			if (Follows(id))
			{
				ShowValue();
			}
			if (id == Config.UnavailableWhile.Id)
			{
				ShowAvailability();
			}
		}

		// [recovered]
		public virtual bool Follows(SettingId id)
		{
			return id == Id;
		}

		protected abstract void ShowValueNow();

		protected abstract void ShowValue();

		// [recovered]
		private void ShowAvailabilityNow()
		{
			float alpha = IsAvailable ? 1f : unavailableAlpha;
			foreach (CanvasGroup control in controls)
			{
				control.DOKill();
				control.alpha = alpha;
			}
			TakeClicksOnlyWhileAvailable();
		}

		// [recovered]
		protected void ShowAvailability()
		{
			TakeClicksOnlyWhileAvailable();
			float endValue = IsAvailable ? 1f : unavailableAlpha;
			foreach (CanvasGroup control in controls)
			{
				control.DOKill();
				control.DOFade(endValue, availabilityFadeDuration).SetUpdate(true).SetLink(gameObject);
			}
		}

		// [recovered]
		private void TakeClicksOnlyWhileAvailable()
		{
			bool isAvailable = IsAvailable;
			foreach (CanvasGroup control in controls)
			{
				control.interactable = isAvailable;
				control.blocksRaycasts = isAvailable;
			}
		}
	}
}
