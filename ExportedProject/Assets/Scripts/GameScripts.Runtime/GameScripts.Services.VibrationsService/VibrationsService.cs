using System;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.SettingsService;
using Lofelt.NiceVibrations;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Services.VibrationsService
{
	public class VibrationsService : MonoBehaviour, IVibrationsService, IService, IInjectable
	{
		[SerializeField]
		[Unit(Units.Second)]
		private float delay = 0.05f;

		private float currentDelay;

		private bool isContinuousVibrationActive;

		private ISettingsService settingsService;

		// [recovered]
		public bool IsVibroEnabled => settingsService.IsOn(SettingId.Rumble);

		// [recovered]
		public bool IsContinuousVibrationActive => isContinuousVibrationActive;

		public event Action<bool> OnVibroToggled;

		// [recovered]
		[Inject]
		private void Construct(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			settingsService.OnSettingChanged += AnswerRumbleSwitchedOn;
		}

		// [recovered]
		private void OnDestroy()
		{
			settingsService.OnSettingChanged -= AnswerRumbleSwitchedOn;
		}

		// [recovered]
		private void AnswerRumbleSwitchedOn(SettingId id)
		{
			if (id == SettingId.Rumble && IsVibroEnabled)
			{
				TriggerMediumImpact();
			}
		}

		// [recovered]
		private void Update()
		{
			CountDownDelay();
			PulseContinuousVibration();
		}

		// [recovered]
		private void CountDownDelay()
		{
			if (currentDelay > 0f)
			{
				currentDelay -= Time.unscaledDeltaTime;
			}
		}

		// [recovered]
		private void PulseContinuousVibration()
		{
			if (isContinuousVibrationActive)
			{
				TriggerLightImpact();
			}
		}

		// [recovered]
		public void StartContinuousVibration()
		{
			isContinuousVibrationActive = true;
		}

		// [recovered]
		public void StopContinuousVibration()
		{
			isContinuousVibrationActive = false;
		}

		// [recovered]
		public void ToggleVibro()
		{
			if (IsVibroEnabled)
			{
				DisableVibro();
			}
			else
			{
				EnableVibro();
			}
			this.OnVibroToggled?.Invoke(IsVibroEnabled);
		}

		// [recovered]
		public void TriggerLightImpact()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
				currentDelay = delay;
			}
		}

		// [recovered]
		public void TriggerMediumImpact()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.MediumImpact);
				currentDelay = delay;
			}
		}

		// [recovered]
		public void TriggerHeavyImpact()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.HeavyImpact);
				currentDelay = delay;
			}
		}

		// [recovered]
		public void TriggerSuccess()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.Success);
				currentDelay = delay;
			}
		}

		// [recovered]
		public void TriggerSelection()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
				currentDelay = delay;
			}
		}

		// [recovered]
		public void TriggerWarning()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.Warning);
				currentDelay = delay;
			}
		}

		// [recovered]
		public void TriggerFailure()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.Failure);
				currentDelay = delay;
			}
		}

		// [recovered]
		public void TriggerRigidImpact()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.RigidImpact);
				currentDelay = delay;
			}
		}

		// [recovered]
		public void TriggerSoftImpact()
		{
			if (IsVibroEnabled && !(currentDelay > 0f))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.SoftImpact);
				currentDelay = delay;
			}
		}

		// [recovered]
		private void EnableVibro()
		{
			settingsService.TurnOn(SettingId.Rumble);
		}

		// [recovered]
		private void DisableVibro()
		{
			settingsService.TurnOff(SettingId.Rumble);
		}
	}
}
