using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.TimeService
{
	public interface ITimeService : IService, IInjectable
	{
		bool IsPaused { get; }

		float NormalSpeed { get; }

		void PauseTime();

		void PauseTime(float duration);

		void PlayNormalTime();

		void SetTime(float timeScale);

		void SetTime(float timeScale, float duration);

		void SetNormalSpeed(float speed);
	}
}
