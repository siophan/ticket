using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Upgrades
{
	[Serializable]
	public class UpgradesData
	{
		[Serializable]
		public class UpgradeData
		{
			[field: SerializeField]
			public UpgradeId Id { get; private set; }

			[field: SerializeField]
			public int Level { get; set; }

			public UpgradeData(UpgradeId id, int level)
			{
			}
		}

		[field: SerializeField]
		public List<UpgradeData> Levels { get; private set; }

		public int GetLevel(UpgradeId id)
		{
			return 0;
		}

		public void SetLevel(UpgradeId id, int level)
		{
		}
	}
}
