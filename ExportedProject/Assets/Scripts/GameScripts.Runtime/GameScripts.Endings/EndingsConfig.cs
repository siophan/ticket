using System;
using System.Collections.Generic;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Endings
{
	[CreateAssetMenu(fileName = "EndingsConfig", menuName = "Configs/EndingsConfig")]
	public class EndingsConfig : ConfigsContainerDictionary<EndingsConfig.EndingConfig, EndingId>
	{
		[Serializable]
		public class EndingConfig
		{
			[field: SerializeField]
			public AssetReferenceGameObject Prefab { get; private set; }

			[field: SerializeField]
			public bool ReplacesBackWall { get; private set; }
		}

		// [recovered]
		public List<EndingId> Endings => new List<EndingId>(Configs.Keys);
	}
}
