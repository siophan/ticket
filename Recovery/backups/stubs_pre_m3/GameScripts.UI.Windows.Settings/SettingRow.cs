using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Settings
{
	public abstract class SettingRow : MonoBehaviour, IInjectable, IResettableSetting
	{
		[SerializeField]
		private CanvasGroup[] controls;

		[SerializeField]
		private float unavailableAlpha;

		[SerializeField]
		[Unit(Units.Second)]
		private float availabilityFadeDuration;

		[SerializeField]
		private bool trackAvailability;

		private bool wasAvailable;

		[field: SerializeField]
		public SettingId Id { get; private set; }

		protected ISettingsService SettingsService { get; private set; }

		protected SettingsConfig.SettingConfig Config => null;

		protected bool TracksAvailability => false;

		protected bool IsAvailable => false;

		[Inject]
		private void Construct(ISettingsService settingsService)
		{
		}

		protected virtual void Start()
		{
		}

		private void Update()
		{
		}

		private void RefreshAvailability()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		private void ShowValueInLanguage(Locale language)
		{
		}

		public virtual void ResetToDefault()
		{
		}

		public virtual void StepLeft()
		{
		}

		public virtual void StepRight()
		{
		}

		public virtual void Press()
		{
		}

		private void FollowSetting(SettingId id)
		{
		}

		public virtual bool Follows(SettingId id)
		{
			return false;
		}

		protected abstract void ShowValueNow();

		protected abstract void ShowValue();

		private void ShowAvailabilityNow()
		{
		}

		protected void ShowAvailability()
		{
		}

		private void TakeClicksOnlyWhileAvailable()
		{
		}
	}
}
