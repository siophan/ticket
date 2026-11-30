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
			public LocalizedString GainLine { get; private set; }

			[field: SerializeField]
			public LocalizedString PocketLine { get; private set; }
		}

		[field: SerializeField]
		public AssetReferenceGameObject HerCoin { get; private set; }

		[field: SerializeField]
		public LocalizedString HerCoinPocketLine { get; private set; }

		[field: SerializeField]
		public List<BoughtToolConfig> BoughtTools { get; private set; }

		[field: SerializeField]
		public float SwapMoveDuration { get; private set; }

		[field: SerializeField]
		public float OldToolShowDuration { get; private set; }

		[field: SerializeField]
		public float NewToolShowDuration { get; private set; }

		public LocalizedString FindPocketLine(AssetReferenceGameObject tool)
		{
			return null;
		}

		public BoughtToolConfig FindBoughtTool(AssetReferenceGameObject tool)
		{
			return null;
		}
	}
}
