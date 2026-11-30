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
			// [recovered]
			Id = id;
			Level = level;
		}

		// [recovered]
		public override string ToString()
		{
			return $"{Id} {Level}";
		}
	}
}
