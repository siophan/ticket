using System;
using GameScripts.Utilities.Common;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider
{
	public class ConfigsContainerDictionary<TConfig, TId> : ScriptableObject, IConfig
	{
		[Serializable]
		public class ConfigsDictionary : UnitySerializedDictionary<TId, TConfig>
		{
		}

		[field: SerializeField]
		public ConfigsDictionary Configs { get; private set; }

		// [recovered]
		public TConfig GetConfig(TId configId)
		{
			return System.Collections.Generic.CollectionExtensions.GetValueOrDefault(Configs, configId);
		}

		// [recovered]
		public bool Contains(TId configId)
		{
			return Configs.ContainsKey(configId);
		}

		// [recovered:inferred] call target unresolved; ContainsValue is the only fitting Dictionary member
		public bool Contains(TConfig config)
		{
			return Configs.ContainsValue(config);
		}
	}
}
