using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider
{
	public abstract class ConfigsContainerList<TConfig> : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public List<TConfig> Configs { get; private set; }

		// [recovered]
		public bool Contains(TConfig config)
		{
			return Configs.Contains(config);
		}

		// [recovered]
		public TConfig GetRandomConfig()
		{
			return Configs[Random.Range(0, Configs.Count)];
		}
	}
}
