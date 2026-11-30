using DG.Tweening;
using DG.Tweening.Core.Easing;

namespace GameScripts.Utilities.Easing;

public class DoTweenEase
{
	public static float Evaluate(Ease ease, float t01)
	{
		float overshootOrAmplitude = default;
		float period = default;
		return EaseManager.Evaluate(ease, null, t01, 1f, overshootOrAmplitude, period);
	}
}
