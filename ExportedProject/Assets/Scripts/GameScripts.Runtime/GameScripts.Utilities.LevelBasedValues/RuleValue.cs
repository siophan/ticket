using System;
using GameScripts.Utilities.Easing;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues
{
	public abstract class RuleValue<T>
	{
		private enum CalculationType
		{
			Single,
			Linear,
			Curve,
			Easings,
			ExponentialFormula,
			LinearFormula,
			Increment
		}

		[field: SerializeField]
		private CalculationType Type { get; set; }

		[field: SerializeField]
		protected T ValueMin { get; private set; }

		[field: SerializeField]
		protected T ValueMax { get; private set; }

		[field: SerializeField]
		protected AnimationCurve ValueCurve { get; private set; }

		[field: SerializeField]
		protected EasingFunction.Ease ValueEasing { get; private set; }

		// [recovered] initializers from .ctor
		[field: SerializeField]
		protected double Multiplier { get; private set; } = 1.25;

		[field: SerializeField]
		protected double LevelOffset { get; private set; } = 1.0;

		[field: SerializeField]
		public int ToLevel { get; private set; } = 1;

		// [recovered]
		public T Evaluate(int level, int fromLevel)
		{
			switch (Type)
			{
			case CalculationType.Single:
				return ValueMin;
			case CalculationType.Linear:
				return EvaluateLinear(level, fromLevel);
			case CalculationType.Curve:
				return EvaluateCurve(level, fromLevel);
			case CalculationType.Easings:
				return EvaluateEasing(level, fromLevel);
			case CalculationType.ExponentialFormula:
				return EvaluateExponentialFormula(level);
			case CalculationType.LinearFormula:
				return EvaluateLinearFormula(level);
			case CalculationType.Increment:
				return EvaluateIncrement(level);
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		protected abstract T EvaluateLinear(int level, int fromLevel);

		protected abstract T EvaluateCurve(int level, int fromLevel);

		protected abstract T EvaluateEasing(int level, int fromLevel);

		protected abstract T EvaluateExponentialFormula(int level);

		protected abstract T EvaluateLinearFormula(int level);

		protected abstract T EvaluateIncrement(int level);

		// [recovered] unclamped (level - fromLevel) / (ToLevel - fromLevel); 0 when ToLevel <= fromLevel
		protected float GetNormalizedLevel(int level, int fromLevel)
		{
			if (ToLevel > fromLevel)
			{
				return MathExtensions.Normalize(level, fromLevel, ToLevel);
			}
			return 0f;
		}
	}
}
