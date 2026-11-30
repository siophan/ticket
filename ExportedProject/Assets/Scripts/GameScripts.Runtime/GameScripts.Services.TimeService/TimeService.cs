using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.TimeService
{
	public class TimeService : ITimeService, IService, IInjectable
	{
		private const string TweenId = "TimeService";

		// [recovered]
		public bool IsPaused => Time.timeScale <= 0f;

		// [recovered] ctor initial value
		public float NormalSpeed { get; private set; } = 1f;

		// [recovered]
		public void PauseTime()
		{
			Time.timeScale = 0f;
		}

		// [recovered] unscaled tween from the current scale down to 0.
		public void PauseTime(float duration)
		{
			float timeScale = Time.timeScale;
			DOTween.Kill(TweenId);
			DOVirtual.Float(timeScale, 0f, duration, value => Time.timeScale = value).SetId(TweenId).SetUpdate(true);
		}

		// [recovered]
		public void PlayNormalTime()
		{
			DOTween.Kill(TweenId);
			Time.timeScale = NormalSpeed;
		}

		// [recovered]
		public void SetTime(float timeScale)
		{
			DOTween.Kill(TweenId);
			Time.timeScale = timeScale;
		}

		// [recovered] half the duration easing in, half easing back to NormalSpeed.
		public void SetTime(float timeScale, float duration)
		{
			DOTween.Kill(TweenId);
			Sequence sequence = DOTween.Sequence().SetId(TweenId).SetUpdate(true);
			sequence.Append(DOVirtual.Float(Time.timeScale, timeScale, duration * 0.5f, value => Time.timeScale = value));
			sequence.Append(DOVirtual.Float(timeScale, NormalSpeed, duration * 0.5f, value => Time.timeScale = value));
		}

		// [recovered] applied immediately only when time is currently running.
		public void SetNormalSpeed(float speed)
		{
			NormalSpeed = speed;
			if (Time.timeScale > 0f)
			{
				DOTween.Kill(TweenId);
				Time.timeScale = speed;
			}
		}
	}
}
