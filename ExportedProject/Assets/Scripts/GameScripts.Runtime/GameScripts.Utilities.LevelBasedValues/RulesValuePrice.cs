using System;
using GameScripts.Currency.Common;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues
{
	[Serializable]
	public class RulesValuePrice : RulesValue<Price, RulePrice>
	{
		[field: SerializeField]
		public override RulePrice[] Rules { get; set; }
	}
}
