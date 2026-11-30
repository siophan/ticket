using System;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory
{
	[CreateAssetMenu(fileName = "FlyingItemsConfig", menuName = "Configs/FlyingItemsConfig")]
	public class FlyingItemsConfig : ConfigsContainerDictionary<FlyingItemsConfig.FlyingItemConfig, FlyingItemId>
	{
		[Serializable]
		public class FlyingItemConfig
		{
			[field: SerializeField]
			public FlyingItemId Id { get; private set; }

			[field: SerializeField]
			public FlyingItem Prefab { get; private set; }

			[field: SerializeField]
			public bool IsFullGameOnly { get; private set; }
		}

		[field: SerializeField]
		public int MaxFlyingItemsCount { get; private set; } = 1024; // [recovered]
	}
}
