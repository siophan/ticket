using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues
{
	public abstract class RulesValue<T, TRule> where TRule : RuleValue<T>
	{
		private const string EditorNameInParent = "@($property.Parent.NiceName)";

		[field: SerializeField]
		public int MaxLevel { get; private set; }

		public abstract TRule[] Rules { get; set; }

		public T Evaluate(int level)
		{
			return default;
		}

		public bool IsLastLevel(int level)
		{
			return false;
		}

		private int GetRuleIndex(int level)
		{
			return 0;
		}
	}
}
