using System;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues
{
	[Serializable]
	public class RulesValueFloat : RulesValue<float, RuleFloat>
	{
		[field: SerializeField]
		public override RuleFloat[] Rules { get; set; }
	}
}
