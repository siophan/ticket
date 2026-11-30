using System;
using GameScripts.Currency.Common;
using UnityEngine;

namespace GameScripts.Upgrades
{
	[Serializable]
	public class UpgradeRankConfig : UpgradeCardConfig
	{
		[field: SerializeField]
		public float Value { get; private set; }

		[field: SerializeField]
		public float WalkSpeed { get; private set; }

		[field: SerializeField]
		public float ClimbSlope { get; private set; }

		[field: SerializeField]
		public UpgradeId ShownValueMultipliedBy { get; private set; }

		[field: SerializeField]
		public Price Price { get; private set; } = new Price();

		[field: SerializeField]
		public UpgradeRank[] Requires { get; private set; } = Array.Empty<UpgradeRank>();

		[field: SerializeField]
		public bool IsForSale { get; private set; } = true;

		[field: SerializeField]
		public bool IsInDemo { get; private set; }
	}
}
