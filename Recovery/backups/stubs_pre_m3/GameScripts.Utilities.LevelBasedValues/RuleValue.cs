using GameScripts.Utilities.Easing;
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

		[field: SerializeField]
		protected double Multiplier { get; private set; }

		[field: SerializeField]
		protected double LevelOffset { get; private set; }

		[field: SerializeField]
		public int ToLevel { get; private set; }

		public T Evaluate(int level, int fromLevel)
		{
			return default;
		}

		protected abstract T EvaluateLinear(int level, int fromLevel);

		protected abstract T EvaluateCurve(int level, int fromLevel);

		protected abstract T EvaluateEasing(int level, int fromLevel);

		protected abstract T EvaluateExponentialFormula(int level);

		protected abstract T EvaluateLinearFormula(int level);

		protected abstract T EvaluateIncrement(int level);

		protected float GetNormalizedLevel(int level, int fromLevel)
		{
			return 0f;
		}
	}
}
