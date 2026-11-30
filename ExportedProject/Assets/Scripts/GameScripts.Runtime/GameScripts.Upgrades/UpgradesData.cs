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

			// [recovered]
			public UpgradeData(UpgradeId id, int level)
			{
				Id = id;
				Level = level;
			}
		}

		[field: SerializeField]
		public List<UpgradeData> Levels { get; private set; } = new List<UpgradeData>();

		// [recovered]
		public int GetLevel(UpgradeId id)
		{
			for (int i = 0; i < Levels.Count; i++)
			{
				if (Levels[i].Id == id)
				{
					return Levels[i].Level;
				}
			}
			return 0;
		}

		// [recovered]
		public void SetLevel(UpgradeId id, int level)
		{
			for (int i = 0; i < Levels.Count; i++)
			{
				if (Levels[i].Id == id)
				{
					Levels[i].Level = level;
					return;
				}
			}
			Levels.Add(new UpgradeData(id, level));
		}
	}
}
