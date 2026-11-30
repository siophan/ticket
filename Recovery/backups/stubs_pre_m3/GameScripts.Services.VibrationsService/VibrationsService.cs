using System;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.SettingsService;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Services.VibrationsService
{
	public class VibrationsService : MonoBehaviour, IVibrationsService, IService, IInjectable
	{
		[SerializeField]
		[Unit(Units.Second)]
		private float delay;

		private float currentDelay;

		private bool isContinuousVibrationActive;

		private ISettingsService settingsService;

		[CompilerGenerated]
		private Action<bool> m_OnVibroToggled;

		public bool IsVibroEnabled => false;

		public bool IsContinuousVibrationActive => false;

		public event Action<bool> OnVibroToggled
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(ISettingsService settingsService)
		{
		}

		private void OnDestroy()
		{
		}

		private void AnswerRumbleSwitchedOn(SettingId id)
		{
		}

		private void Update()
		{
		}

		private void CountDownDelay()
		{
		}

		private void PulseContinuousVibration()
		{
		}

		public void StartContinuousVibration()
		{
		}

		public void StopContinuousVibration()
		{
		}

		public void ToggleVibro()
		{
		}

		public void TriggerLightImpact()
		{
		}

		public void TriggerMediumImpact()
		{
		}

		public void TriggerHeavyImpact()
		{
		}

		public void TriggerSuccess()
		{
		}

		public void TriggerSelection()
		{
		}

		public void TriggerWarning()
		{
		}

		public void TriggerFailure()
		{
		}

		public void TriggerRigidImpact()
		{
		}

		public void TriggerSoftImpact()
		{
		}

		private void EnableVibro()
		{
		}

		private void DisableVibro()
		{
		}
	}
}
