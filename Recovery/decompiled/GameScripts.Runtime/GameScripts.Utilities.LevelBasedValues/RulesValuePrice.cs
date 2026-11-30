using System;
using Cpp2ILInjected;
using GameScripts.Currency.Common;

namespace GameScripts.Utilities.LevelBasedValues;

[Serializable]
public class RulesValuePrice : RulesValue<Price, RulePrice>
{
	public override RulePrice[] Rules
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public RulesValuePrice()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FA2180");
	}
}
