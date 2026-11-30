using System;
using UnityEngine;

namespace GameScripts.Upgrades
{
	[Serializable]
	public struct UpgradeRank
	{
		[field: SerializeField]
		public UpgradeId Id { get; private set; }

		[field: SerializeField]
		public int Level { get; private set; }

		public UpgradeRank(UpgradeId id, int level)
		{
			Id = UpgradeId.None;
			Level = 0;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
