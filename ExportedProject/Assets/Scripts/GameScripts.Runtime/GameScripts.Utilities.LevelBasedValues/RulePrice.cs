using System;
using GameScripts.Currency.Common;
using GameScripts.Utilities.Easing;
using GameScripts.Utilities.Extensions;

namespace GameScripts.Utilities.LevelBasedValues
{
	[Serializable]
	public class RulePrice : RuleValue<Price>
	{
		// [recovered]
		protected override Price EvaluateLinear(int level, int fromLevel)
		{
			return PriceExtensions.Lerp(ValueMin, ValueMax, GetNormalizedLevel(level, fromLevel));
		}

		// [recovered]
		protected override Price EvaluateCurve(int level, int fromLevel)
		{
			float normalizedLevel = GetNormalizedLevel(level, fromLevel);
			return PriceExtensions.Lerp(ValueMin, ValueMax, ValueCurve.Evaluate(normalizedLevel));
		}

		// [recovered]
		protected override Price EvaluateEasing(int level, int fromLevel)
		{
			float t = EasingFunction.Evaluate(ValueEasing, 0f, 1f, GetNormalizedLevel(level, fromLevel));
			return PriceExtensions.Lerp(ValueMin, ValueMax, t);
		}

		// [recovered] ValueMin * Multiplier ^ (level - LevelOffset), in double
		protected override Price EvaluateExponentialFormula(int level)
		{
			return ValueMin * Math.Pow(Multiplier, (double)level - LevelOffset);
		}

		// [recovered]
		protected override Price EvaluateLinearFormula(int level)
		{
			return ValueMin * ((double)level - LevelOffset) * Multiplier;
		}

		// [recovered]
		protected override Price EvaluateIncrement(int level)
		{
			return ValueMin + ValueMin.Normalize() * ((double)level - LevelOffset) * Multiplier;
		}
	}
}
