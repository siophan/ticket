using System;
using GameScripts.Utilities.Easing;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues
{
	[Serializable]
	public class RuleFloat : RuleValue<float>
	{
		// [recovered]
		protected override float EvaluateLinear(int level, int fromLevel)
		{
			float t = Mathf.Clamp01(GetNormalizedLevel(level, fromLevel));
			return (ValueMax - ValueMin) * t + ValueMin;
		}

		// [recovered]
		protected override float EvaluateCurve(int level, int fromLevel)
		{
			float normalizedLevel = GetNormalizedLevel(level, fromLevel);
			float t = Mathf.Clamp01(ValueCurve.Evaluate(normalizedLevel));
			return (ValueMax - ValueMin) * t + ValueMin;
		}

		// [recovered]
		protected override float EvaluateEasing(int level, int fromLevel)
		{
			return EasingFunction.Evaluate(ValueEasing, ValueMin, ValueMax, GetNormalizedLevel(level, fromLevel));
		}

		// [recovered] ValueMin * Multiplier ^ (level - LevelOffset)
		protected override float EvaluateExponentialFormula(int level)
		{
			return Mathf.Pow((float)Multiplier, (float)level - (float)LevelOffset) * ValueMin;
		}

		// [recovered]
		protected override float EvaluateLinearFormula(int level)
		{
			return ((float)level - (float)LevelOffset) * ValueMin * (float)Multiplier;
		}

		// [recovered]
		protected override float EvaluateIncrement(int level)
		{
			return ((float)level - (float)LevelOffset) * (float)Multiplier + ValueMin;
		}
	}
}
