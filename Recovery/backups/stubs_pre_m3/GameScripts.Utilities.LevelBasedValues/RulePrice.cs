using System;
using GameScripts.Currency.Common;

namespace GameScripts.Utilities.LevelBasedValues
{
	[Serializable]
	public class RulePrice : RuleValue<Price>
	{
		protected override Price EvaluateLinear(int level, int fromLevel)
		{
			return null;
		}

		protected override Price EvaluateCurve(int level, int fromLevel)
		{
			return null;
		}

		protected override Price EvaluateEasing(int level, int fromLevel)
		{
			return null;
		}

		protected override Price EvaluateExponentialFormula(int level)
		{
			return null;
		}

		protected override Price EvaluateLinearFormula(int level)
		{
			return null;
		}

		protected override Price EvaluateIncrement(int level)
		{
			return null;
		}
	}
}
