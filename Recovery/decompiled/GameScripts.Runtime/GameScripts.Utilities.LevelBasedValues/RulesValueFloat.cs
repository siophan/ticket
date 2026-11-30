using System;
using Cpp2ILInjected;

namespace GameScripts.Utilities.LevelBasedValues;

[Serializable]
public class RulesValueFloat : RulesValue<float, RuleFloat>
{
	public override RuleFloat[] Rules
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

	public RulesValueFloat()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180FA2180");
	}
}
