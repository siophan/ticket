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

		public TConfig GetConfig(TId configId)
		{
			return default;
		}

		public bool Contains(TId configId)
		{
			return false;
		}

		public bool Contains(TConfig config)
		{
			return false;
		}
	}
}
