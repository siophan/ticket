using System;

namespace GameScripts.Utilities.LevelBasedValues
{
	[Serializable]
	public class RuleFloat : RuleValue<float>
	{
		protected override float EvaluateLinear(int level, int fromLevel)
		{
			return 0f;
		}

		protected override float EvaluateCurve(int level, int fromLevel)
		{
			return 0f;
		}

		protected override float EvaluateEasing(int level, int fromLevel)
		{
			return 0f;
		}

		protected override float EvaluateExponentialFormula(int level)
		{
			return 0f;
		}

		protected override float EvaluateLinearFormula(int level)
		{
			return 0f;
		}

		protected override float EvaluateIncrement(int level)
		{
			return 0f;
		}
	}
}
