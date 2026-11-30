using System;
using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace GameScripts.Tools
{
	[CreateAssetMenu(fileName = "ScratchToolsConfig", menuName = "Configs/ScratchToolsConfig")]
	public class ScratchToolsConfig : ScriptableObject, IConfig
	{
		[Serializable]
		public class BoughtToolConfig
		{
			[field: SerializeField]
			public UpgradeRank Rank { get; private set; }

			[field: SerializeField]
			public AssetReferenceGameObject Prefab { get; private set; }

			[field: SerializeField]
			public LocalizedString GainLine { get; private set; } = new LocalizedString(); // [recovered]

			[field: SerializeField]
			public LocalizedString PocketLine { get; private set; } = new LocalizedString(); // [recovered]
		}

		[field: SerializeField]
		public AssetReferenceGameObject HerCoin { get; private set; }

		[field: SerializeField]
		public LocalizedString HerCoinPocketLine { get; private set; } = new LocalizedString(); // [recovered]

		[field: SerializeField]
		public List<BoughtToolConfig> BoughtTools { get; private set; } = new List<BoughtToolConfig>(); // [recovered]

		[field: SerializeField]
		public float SwapMoveDuration { get; private set; } = 0.36f; // [recovered]

		[field: SerializeField]
		public float OldToolShowDuration { get; private set; } = 0.35f; // [recovered]

		[field: SerializeField]
		public float NewToolShowDuration { get; private set; } = 2f; // [recovered]

		// [recovered]
		public LocalizedString FindPocketLine(AssetReferenceGameObject tool)
		{
			if (tool == HerCoin)
			{
				return HerCoinPocketLine;
			}
			for (int i = 0; i < BoughtTools.Count; i++)
			{
				if (BoughtTools[i].Prefab == tool)
				{
					return BoughtTools[i].PocketLine;
				}
			}
			return null;
		}

		// [recovered]
		public BoughtToolConfig FindBoughtTool(AssetReferenceGameObject tool)
		{
			for (int i = 0; i < BoughtTools.Count; i++)
			{
				if (BoughtTools[i].Prefab == tool)
				{
					return BoughtTools[i];
				}
			}
			return null;
		}
	}
}
