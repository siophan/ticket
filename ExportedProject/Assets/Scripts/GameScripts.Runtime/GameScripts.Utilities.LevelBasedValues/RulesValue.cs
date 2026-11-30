using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues
{
	public abstract class RulesValue<T, TRule> where TRule : RuleValue<T>
	{
		private const string EditorNameInParent = "@($property.Parent.NiceName)";

		[field: SerializeField]
		public int MaxLevel { get; private set; } = 1;

		public abstract TRule[] Rules { get; set; }

		// [recovered] the rule's range starts one level after the previous rule's ToLevel (1 for the first)
		public T Evaluate(int level)
		{
			int ruleIndex = GetRuleIndex(level);
			int fromLevel = ruleIndex == 0 ? 1 : Rules[ruleIndex - 1].ToLevel + 1;
			return Rules[ruleIndex].Evaluate(level, fromLevel);
		}

		// [recovered]
		public bool IsLastLevel(int level)
		{
			return level >= MaxLevel;
		}

		// [recovered] first rule with level <= ToLevel, else the last rule
		private int GetRuleIndex(int level)
		{
			for (int i = 0; i < Rules.Length; i++)
			{
				if (level <= Rules[i].ToLevel)
				{
					return i;
				}
			}
			return Rules.Length - 1;
		}
	}
}
