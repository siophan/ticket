using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.VibrationsService
{
	public interface IVibrationsService : IService, IInjectable
	{
		bool IsVibroEnabled { get; }

		bool IsContinuousVibrationActive { get; }

		void ToggleVibro();

		void StartContinuousVibration();

		void StopContinuousVibration();

		void TriggerFailure();

		void TriggerHeavyImpact();

		void TriggerLightImpact();

		void TriggerMediumImpact();

		void TriggerSelection();

		void TriggerSuccess();

		void TriggerWarning();

		void TriggerRigidImpact();

		void TriggerSoftImpact();
	}
}
