using System;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Effects
{
	[CreateAssetMenu(fileName = "EffectsConfig", menuName = "Configs/EffectsConfig")]
	public class EffectsConfig : ConfigsContainerDictionary<EffectsConfig.EffectConfig, EffectId>
	{
		[Serializable]
		public class EffectConfig
		{
			[field: SerializeField]
			public AssetReferenceGameObject Prefab { get; private set; }

			[field: SerializeField]
			public bool Prewarm { get; private set; }

			[field: SerializeField]
			public bool IsFullGameOnly { get; private set; }
		}
	}
}
