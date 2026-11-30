using DG.Tweening;
using DG.Tweening.Core.Easing;

namespace GameScripts.Utilities.Easing
{
	public class DoTweenEase
	{
		// [recovered:inferred] overshoot/period constants not visible in Cpp2IL; DOTween defaults used
		public static float Evaluate(Ease ease, float t01)
		{
			return EaseManager.Evaluate(ease, null, t01, 1f, 1.70158f, 0f);
		}
	}
}
