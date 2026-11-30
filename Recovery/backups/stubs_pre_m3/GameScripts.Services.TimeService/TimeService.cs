using GameScripts.Core.Common;
using GameScripts.Core.Services;

namespace GameScripts.Services.TimeService
{
	public class TimeService : ITimeService, IService, IInjectable
	{
		private const string TweenId = "TimeService";

		public bool IsPaused => false;

		public float NormalSpeed { get; private set; }

		public void PauseTime()
		{
		}

		public void PauseTime(float duration)
		{
		}

		public void PlayNormalTime()
		{
		}

		public void SetTime(float timeScale)
		{
		}

		public void SetTime(float timeScale, float duration)
		{
		}

		public void SetNormalSpeed(float speed)
		{
		}
	}
}
